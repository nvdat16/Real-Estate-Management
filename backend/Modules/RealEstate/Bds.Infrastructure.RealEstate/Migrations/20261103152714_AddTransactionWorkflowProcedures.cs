using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bds.Infrastructure.RealEstate.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionWorkflowProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE realestate.contracts ADD CONSTRAINT ck_contract_values CHECK (
                    price > 0 AND price = trunc(price) AND commission_rate BETWEEN 0 AND 100 AND
                    ((type = 'Sale' AND months IS NULL AND start_date IS NULL) OR (type = 'Rent' AND months BETWEEN 1 AND 600 AND start_date IS NOT NULL)));
                ALTER TABLE realestate.commissions ADD CONSTRAINT ck_commission_amount CHECK (amount >= 0 AND rate BETWEEN 0 AND 100);
                ALTER TABLE realestate.invoices ADD CONSTRAINT ck_invoice_amount CHECK (amount > 0 AND amount = trunc(amount));

                CREATE OR REPLACE PROCEDURE realestate.sp_workflow_job_add(p_kind text, p_resource uuid, p_payload text)
                LANGUAGE plpgsql AS $$
                BEGIN
                 INSERT INTO realestate.workflow_jobs(id,kind,resource_id,payload,status,attempts,next_attempt_at,created_at)
                 VALUES(gen_random_uuid(),p_kind,p_resource,p_payload,'Pending',0,now(),now())
                 ON CONFLICT(kind,resource_id) DO NOTHING;
                END; $$;

                CREATE OR REPLACE PROCEDURE realestate.sp_kyc_write(p_action varchar,p_id uuid,p_actor uuid,p_admin boolean,p_data text,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                DECLARE d jsonb := p_data::jsonb; k realestate.kyc_verifications; customer uuid; outcome text;
                BEGIN
                 p_result := 0;
                 IF p_action='submit' THEN
                  SELECT id INTO customer FROM realestate.customers WHERE user_id=p_actor FOR UPDATE;
                  IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                  IF EXISTS(SELECT 1 FROM realestate.kyc_verifications WHERE customer_id=customer AND status='Pending') THEN p_result:=4; RETURN; END IF;
                  IF EXISTS(SELECT 1 FROM realestate.kyc_verifications WHERE customer_id=customer AND created_at>now()-interval '1 minute') THEN p_result:=10; RETURN; END IF;
                  INSERT INTO realestate.kyc_verifications(id,customer_id,status,encrypted_identity,document_key,document_type,document_hash,provider,version,created_at)
                  VALUES(p_id,customer,'Pending',d->>'encryptedIdentity',d->>'documentKey',d->>'documentType',d->>'documentHash','Demo',1,now());
                  CALL realestate.sp_workflow_job_add('Kyc',p_id,d->>'jobPayload');
                  RETURN;
                 END IF;
                 SELECT customer_id INTO customer FROM realestate.kyc_verifications WHERE id=p_id;
                 IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                 PERFORM 1 FROM realestate.customers WHERE id=customer FOR UPDATE;
                 SELECT * INTO k FROM realestate.kyc_verifications WHERE id=p_id FOR UPDATE;
                 IF NOT p_admin THEN p_result:=2; RETURN; END IF;
                 outcome:=d->>'status';
                 IF outcome NOT IN ('Approved','Rejected','Error') OR outcome IS NULL THEN p_result:=11; RETURN; END IF;
                 IF k.status=outcome AND p_action='callback' THEN RETURN; END IF;
                 IF k.status<>'Pending' THEN p_result:=3; RETURN; END IF;
                 IF p_action='review' AND k.version<>(d->>'version')::int THEN p_result:=12; RETURN; END IF;
                 UPDATE realestate.kyc_verifications SET status=outcome,reason=d->>'reason',reviewed_by=p_actor,reviewed_at=now(),updated_at=now(),version=version+1 WHERE id=p_id;
                 CALL realestate.sp_workflow_job_add('KycResult',p_id,'{}');
                END; $$;

                CREATE OR REPLACE PROCEDURE realestate.sp_contract_write(p_action varchar,p_id uuid,p_actor uuid,p_admin boolean,p_data text,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                DECLARE d jsonb:=p_data::jsonb; c realestate.contracts; l realestate.listings; pr realestate.properties;
                 customer realestate.customers; agent realestate.agents; o realestate.contract_otps; snapshot jsonb; v_side text; amount numeric; kyc_status text;
                BEGIN
                 p_result:=0;
                 IF p_action='create' THEN
                  SELECT * INTO l FROM realestate.listings WHERE id=(d->>'listingId')::uuid AND NOT is_deleted FOR UPDATE;
                  IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                  SELECT * INTO agent FROM realestate.agents WHERE id=l.agent_id;
                  IF NOT p_admin AND agent.user_id<>p_actor THEN p_result:=2; RETURN; END IF;
                  SELECT * INTO pr FROM realestate.properties WHERE id=l.property_id AND NOT is_deleted FOR SHARE;
                  IF NOT FOUND OR pr.status<>'Available' OR l.status<>'Approved' THEN p_result:=6; RETURN; END IF;
                  SELECT * INTO customer FROM realestate.customers WHERE id=(d->>'customerId')::uuid;
                  IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                  INSERT INTO realestate.contracts(id,listing_id,customer_id,agent_id,property_id,type,price,months,start_date,terms,commission_rate,commission_amount,transaction_value,status,version,created_at)
                  VALUES(p_id,l.id,customer.id,l.agent_id,l.property_id,l.type,(d->>'price')::numeric,(d->>'months')::int,(d->>'startDate')::timestamptz,
                    d->>'terms',(d->>'commissionRate')::numeric,0,0,'Draft',1,now());
                  RETURN;
                 END IF;
                 SELECT * INTO c FROM realestate.contracts WHERE id=p_id FOR UPDATE;
                 IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                 SELECT * INTO customer FROM realestate.customers WHERE id=c.customer_id FOR SHARE;
                 SELECT * INTO agent FROM realestate.agents WHERE id=c.agent_id;
                 IF p_action IN ('otp','sign') THEN
                  IF NOT p_admin AND customer.user_id<>p_actor THEN p_result:=2; RETURN; END IF;
                 ELSE
                  IF NOT p_admin AND agent.user_id<>p_actor THEN p_result:=2; RETURN; END IF;
                 END IF;
                 IF c.version<>(d->>'version')::int THEN p_result:=12; RETURN; END IF;
                 IF p_action='update' THEN
                  IF c.status<>'Draft' THEN p_result:=3; RETURN; END IF;
                  UPDATE realestate.contracts SET price=(d->>'price')::numeric,months=(d->>'months')::int,start_date=(d->>'startDate')::timestamptz,
                    terms=d->>'terms',commission_rate=(d->>'commissionRate')::numeric,version=version+1,updated_at=now() WHERE id=p_id;
                  RETURN;
                 END IF;
                 IF p_action='send' THEN
                  IF c.status<>'Draft' THEN p_result:=3; RETURN; END IF;
                  SELECT status INTO kyc_status FROM realestate.kyc_verifications WHERE customer_id=c.customer_id ORDER BY created_at DESC,id DESC LIMIT 1;
                  IF kyc_status IS DISTINCT FROM 'Approved' THEN p_result:=5; RETURN; END IF;
                  SELECT * INTO l FROM realestate.listings WHERE id=c.listing_id AND NOT is_deleted FOR UPDATE;
                  IF NOT FOUND OR l.status<>'Approved' THEN p_result:=3; RETURN; END IF;
                  SELECT * INTO pr FROM realestate.properties WHERE id=c.property_id AND NOT is_deleted FOR UPDATE;
                  IF NOT FOUND OR pr.status<>'Available' THEN p_result:=6; RETURN; END IF;
                  amount:=c.price * CASE WHEN c.type='Rent' THEN c.months ELSE 1 END;
                  snapshot:=jsonb_build_object('contractId',c.id,'listingId',c.listing_id,'customerId',c.customer_id,
                    'customerName',customer.full_name,'customerEmail',customer.email,'agentName',agent.full_name,
                    'propertyCode',pr.code,'type',c.type,'price',c.price,'months',c.months,'startDate',c.start_date,
                    'terms',c.terms,'commissionRate',c.commission_rate,'transactionValue',amount,
                    'commissionAmount',round(amount*c.commission_rate/100),'version',c.version+1);
                  UPDATE realestate.properties SET status='Reserved',updated_at=now() WHERE id=c.property_id;
                  UPDATE realestate.contracts SET status='PendingSigning',transaction_value=amount,commission_amount=round(amount*c.commission_rate/100),
                    content_snapshot=snapshot::text,content_hash=encode(sha256(convert_to(snapshot::text,'UTF8')),'hex'),version=version+1,updated_at=now() WHERE id=p_id;
                  CALL realestate.sp_workflow_job_add('Invitation',p_id,'{}');
                  RETURN;
                 END IF;
                 IF p_action='cancel' THEN
                  IF c.status NOT IN ('Draft','PendingSigning') THEN p_result:=3; RETURN; END IF;
                  IF c.status='PendingSigning' THEN
                   PERFORM 1 FROM realestate.listings WHERE id=c.listing_id FOR UPDATE;
                   UPDATE realestate.properties SET status='Available',updated_at=now() WHERE id=c.property_id AND status='Reserved';
                  END IF;
                  UPDATE realestate.contracts SET status='Cancelled',cancellation_reason=d->>'reason',version=version+1,updated_at=now() WHERE id=p_id;
                  UPDATE realestate.contract_otps SET used_at=now() WHERE contract_id=p_id AND used_at IS NULL;
                  RETURN;
                 END IF;
                 IF p_action IN ('otp','sign') THEN
                  IF c.status<>'PendingSigning' THEN p_result:=3; RETURN; END IF;
                  SELECT status INTO kyc_status FROM realestate.kyc_verifications WHERE customer_id=c.customer_id ORDER BY created_at DESC,id DESC LIMIT 1;
                  IF kyc_status IS DISTINCT FROM 'Approved' THEN p_result:=5; RETURN; END IF;
                  v_side:=CASE WHEN p_admin THEN 'Admin' ELSE 'Customer' END;
                  IF EXISTS(SELECT 1 FROM realestate.contract_signatures WHERE contract_id=p_id AND contract_signatures.side=v_side) THEN p_result:=3; RETURN; END IF;
                  SELECT * INTO o FROM realestate.contract_otps WHERE contract_id=p_id AND user_id=p_actor FOR UPDATE;
                  IF p_action='otp' THEN
                   IF o.id IS NOT NULL AND o.created_at>now()-interval '1 minute' THEN p_result:=10; RETURN; END IF;
                   IF o.id IS NOT NULL AND o.attempts>=5 AND o.expires_at>now() THEN p_result:=9; RETURN; END IF;
                   INSERT INTO realestate.contract_otps(id,contract_id,user_id,version,content_hash,hash,expires_at,attempts,created_at)
                   VALUES(gen_random_uuid(),p_id,p_actor,c.version,c.content_hash,d->>'hash',now()+interval '5 minutes',0,now())
                   ON CONFLICT(contract_id,user_id) DO UPDATE SET version=c.version,content_hash=c.content_hash,hash=d->>'hash',expires_at=now()+interval '5 minutes',
                    attempts=0,used_at=NULL,created_at=now();
                   CALL realestate.sp_workflow_job_add('Otp',gen_random_uuid(),d->>'jobPayload');
                   RETURN;
                  END IF;
                  IF o.id IS NULL OR o.used_at IS NOT NULL THEN p_result:=7; RETURN; END IF;
                  IF o.expires_at<=now() THEN p_result:=8; RETURN; END IF;
                  IF o.attempts>=5 THEN p_result:=9; RETURN; END IF;
                  IF o.version<>c.version OR o.content_hash<>c.content_hash THEN p_result:=12; RETURN; END IF;
                  IF o.hash IS DISTINCT FROM d->>'hash' THEN
                   UPDATE realestate.contract_otps SET attempts=attempts+1 WHERE id=o.id;
                   p_result:=7; RETURN;
                  END IF;
                  UPDATE realestate.contract_otps SET used_at=now() WHERE id=o.id;
                  INSERT INTO realestate.contract_signatures(id,contract_id,user_id,side,version,content_hash,signed_at,created_at)
                  VALUES(gen_random_uuid(),p_id,p_actor,v_side,c.version,c.content_hash,now(),now());
                  IF v_side='Admin' THEN UPDATE realestate.contracts SET admin_signed_at=now(),updated_at=now() WHERE id=p_id;
                  ELSE UPDATE realestate.contracts SET customer_signed_at=now(),updated_at=now() WHERE id=p_id; END IF;
                  IF (SELECT count(*) FROM realestate.contract_signatures WHERE contract_id=p_id)=2 THEN
                   PERFORM 1 FROM realestate.listings WHERE id=c.listing_id FOR UPDATE;
                   SELECT * INTO pr FROM realestate.properties WHERE id=c.property_id FOR UPDATE;
                   IF pr.status<>'Reserved' THEN RAISE EXCEPTION 'Invalid reserved property state'; END IF;
                   UPDATE realestate.contracts SET status='Signed',updated_at=now() WHERE id=p_id;
                   UPDATE realestate.properties SET status=CASE WHEN c.type='Sale' THEN 'Sold' ELSE 'Rented' END,updated_at=now() WHERE id=c.property_id;
                   UPDATE realestate.listings SET status='Closed',updated_at=now() WHERE id=c.listing_id;
                   INSERT INTO realestate.commissions(id,contract_id,agent_id,amount,rate,transaction_value,status,version,created_at)
                   VALUES(gen_random_uuid(),p_id,c.agent_id,c.commission_amount,c.commission_rate,c.transaction_value,'Pending',1,now());
                   CALL realestate.sp_workflow_job_add('ContractPdf',p_id,'{}');
                   CALL realestate.sp_workflow_job_add('Completed',p_id,'{}');
                  END IF;
                  RETURN;
                 END IF;
                 p_result:=11;
                EXCEPTION WHEN unique_violation THEN p_result:=4;
                 WHEN check_violation OR not_null_violation OR invalid_text_representation OR numeric_value_out_of_range THEN p_result:=11;
                END; $$;

                CREATE OR REPLACE PROCEDURE realestate.sp_commission_write(p_action varchar,p_id uuid,p_actor uuid,p_admin boolean,p_data text,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                DECLARE d jsonb:=p_data::jsonb; c realestate.commissions;
                BEGIN
                 p_result:=0;
                 IF NOT p_admin THEN p_result:=2; RETURN; END IF;
                 SELECT * INTO c FROM realestate.commissions WHERE id=p_id FOR UPDATE;
                 IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                 IF c.version<>(d->>'version')::int THEN p_result:=12; RETURN; END IF;
                 IF p_action='approve' AND c.status='Pending' THEN
                  UPDATE realestate.commissions SET status='Approved',approved_at=now(),approved_by=p_actor,version=version+1,updated_at=now() WHERE id=p_id;
                 ELSIF p_action='pay' AND c.status='Approved' THEN
                  UPDATE realestate.commissions SET status='Paid',paid_at=now(),paid_by=p_actor,payment_reference=d->>'reference',version=version+1,updated_at=now() WHERE id=p_id;
                 ELSIF p_action='cancel' AND c.status IN ('Pending','Approved') THEN
                  UPDATE realestate.commissions SET status='Cancelled',cancellation_reason=d->>'reason',version=version+1,updated_at=now() WHERE id=p_id;
                 ELSE p_result:=3; END IF;
                END; $$;

                CREATE OR REPLACE PROCEDURE realestate.sp_invoice_write(p_action varchar,p_id uuid,p_actor uuid,p_admin boolean,p_data text,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                DECLARE d jsonb:=p_data::jsonb; i realestate.invoices; c realestate.contracts;
                BEGIN
                 p_result:=0;
                 IF NOT p_admin THEN p_result:=2; RETURN; END IF;
                 IF p_action='create' THEN
                  SELECT * INTO c FROM realestate.contracts WHERE id=(d->>'contractId')::uuid FOR UPDATE;
                  IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                  IF c.status<>'Signed' THEN p_result:=3; RETURN; END IF;
                  INSERT INTO realestate.invoices(id,contract_id,code,amount,description,status,version,created_at)
                  VALUES(p_id,c.id,d->>'code',(d->>'amount')::numeric,d->>'description','Draft',1,now());
                  RETURN;
                 END IF;
                 SELECT * INTO i FROM realestate.invoices WHERE id=p_id FOR UPDATE;
                 IF NOT FOUND THEN p_result:=1; RETURN; END IF;
                 IF i.version<>(d->>'version')::int THEN p_result:=12; RETURN; END IF;
                 IF p_action='update' AND i.status='Draft' THEN
                  UPDATE realestate.invoices SET amount=(d->>'amount')::numeric,description=d->>'description',version=version+1,updated_at=now() WHERE id=p_id;
                 ELSIF p_action='issue' AND i.status='Draft' THEN
                  UPDATE realestate.invoices SET status='Issued',issued_at=now(),version=version+1,updated_at=now() WHERE id=p_id;
                  CALL realestate.sp_workflow_job_add('InvoicePdf',p_id,'{}');
                 ELSIF p_action='pay' AND i.status='Issued' THEN
                  UPDATE realestate.invoices SET status='Paid',paid_at=now(),payment_reference=d->>'reference',version=version+1,updated_at=now() WHERE id=p_id;
                 ELSIF p_action='cancel' AND i.status IN ('Draft','Issued') THEN
                  UPDATE realestate.invoices SET status='Cancelled',cancellation_reason=d->>'reason',version=version+1,updated_at=now() WHERE id=p_id;
                 ELSE p_result:=3; END IF;
                EXCEPTION WHEN unique_violation THEN p_result:=4;
                 WHEN check_violation OR not_null_violation OR invalid_text_representation OR numeric_value_out_of_range THEN p_result:=11;
                END; $$;

                CREATE OR REPLACE FUNCTION realestate.fn_workflow_document(p_kind varchar,p_id uuid,p_actor uuid,p_admin boolean)
                RETURNS TABLE(file_key varchar,file_hash varchar,content_type varchar) LANGUAGE sql STABLE AS $$
                 SELECT k.document_key,k.document_hash,k.document_type FROM realestate.kyc_verifications k JOIN realestate.customers cu ON cu.id=k.customer_id
                 WHERE p_kind='kyc' AND k.id=p_id AND (p_admin OR cu.user_id=p_actor)
                 UNION ALL
                 SELECT c.pdf_key,c.pdf_hash,'application/pdf'::varchar FROM realestate.contracts c JOIN realestate.customers cu ON cu.id=c.customer_id JOIN realestate.agents a ON a.id=c.agent_id
                 WHERE p_kind='contract' AND c.id=p_id AND (p_admin OR cu.user_id=p_actor OR a.user_id=p_actor)
                 UNION ALL
                 SELECT i.pdf_key,i.pdf_hash,'application/pdf'::varchar FROM realestate.invoices i JOIN realestate.contracts c ON c.id=i.contract_id JOIN realestate.customers cu ON cu.id=c.customer_id JOIN realestate.agents a ON a.id=c.agent_id
                 WHERE p_kind='invoice' AND i.id=p_id AND (p_admin OR cu.user_id=p_actor OR a.user_id=p_actor);
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_workflow_jobs()
                RETURNS SETOF realestate.workflow_jobs LANGUAGE sql STABLE AS $$
                 SELECT * FROM realestate.workflow_jobs WHERE status='Pending' AND next_attempt_at<=now() AND (locked_until IS NULL OR locked_until<now())
                 ORDER BY created_at LIMIT 30;
                $$;
                CREATE OR REPLACE PROCEDURE realestate.sp_workflow_job_claim(p_id uuid,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                BEGIN
                 UPDATE realestate.workflow_jobs SET locked_until=now()+interval '5 minutes',updated_at=now() WHERE id=p_id AND status='Pending' AND (locked_until IS NULL OR locked_until<now()) AND next_attempt_at<=now();
                 p_result:=CASE WHEN FOUND THEN 0 ELSE 4 END;
                END; $$;
                CREATE OR REPLACE PROCEDURE realestate.sp_workflow_job_complete(p_id uuid,p_success boolean,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                BEGIN
                 UPDATE realestate.workflow_jobs SET status=CASE WHEN p_success THEN 'Completed' WHEN attempts>=3 THEN 'Failed' ELSE 'Pending' END,
                  attempts=attempts+CASE WHEN p_success THEN 0 ELSE 1 END,locked_until=NULL,next_attempt_at=now()+interval '1 minute',
                  completed_at=CASE WHEN p_success THEN now() ELSE NULL END,updated_at=now() WHERE id=p_id;
                 p_result:=0;
                END; $$;
                CREATE OR REPLACE PROCEDURE realestate.sp_workflow_pdf_attach(p_kind varchar,p_id uuid,p_key varchar,p_hash varchar,INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                BEGIN
                 p_result:=4;
                 IF p_kind='contract' THEN
                  UPDATE realestate.contracts SET pdf_key=p_key,pdf_hash=p_hash WHERE id=p_id AND pdf_key IS NULL AND status='Signed';
                 ELSIF p_kind='invoice' THEN
                  UPDATE realestate.invoices SET pdf_key=p_key,pdf_hash=p_hash WHERE id=p_id AND pdf_key IS NULL AND status IN ('Issued','Paid','Cancelled');
                 END IF;
                 IF FOUND THEN p_result:=0; END IF;
                END; $$;

                CREATE OR REPLACE FUNCTION realestate.fn_kyc_agent_status(p_customer uuid,p_actor uuid)
                RETURNS TABLE(status varchar,reviewed_at timestamptz) LANGUAGE sql STABLE AS $$
                 SELECT k.status,k.reviewed_at FROM realestate.kyc_verifications k
                 WHERE k.customer_id=p_customer AND EXISTS(SELECT 1 FROM realestate.contracts c JOIN realestate.agents a ON a.id=c.agent_id WHERE c.customer_id=p_customer AND a.user_id=p_actor)
                 ORDER BY k.created_at DESC,k.id DESC LIMIT 1;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_guard_contract_listing()
                RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                 IF EXISTS(SELECT 1 FROM realestate.contracts WHERE listing_id=OLD.id AND status='PendingSigning')
                 AND (NEW.status<>'Closed' OR NOT EXISTS(SELECT 1 FROM realestate.contracts WHERE listing_id=OLD.id AND status='Signed'))
                 THEN RAISE EXCEPTION USING ERRCODE='P2001',MESSAGE='Không thể sửa tin đang có hợp đồng chờ ký.'; END IF;
                 RETURN NEW;
                END; $$;
                CREATE TRIGGER tr_listing_contract_guard BEFORE UPDATE ON realestate.listings FOR EACH ROW EXECUTE FUNCTION realestate.fn_guard_contract_listing();

                CREATE OR REPLACE FUNCTION realestate.fn_guard_property_delete()
                RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                 IF NEW.is_deleted AND NOT OLD.is_deleted AND EXISTS(SELECT 1 FROM realestate.contracts WHERE property_id=OLD.id AND status IN ('Draft','PendingSigning','Signed'))
                 THEN RAISE EXCEPTION USING ERRCODE='P2001',MESSAGE='Không thể xóa căn hộ đang có hợp đồng.'; END IF;
                 RETURN NEW;
                END; $$;
                CREATE TRIGGER tr_property_contract_guard BEFORE UPDATE ON realestate.properties FOR EACH ROW EXECUTE FUNCTION realestate.fn_guard_property_delete();

                CREATE OR REPLACE FUNCTION realestate.fn_kyc_get_by_id(p_id uuid,p_actor uuid,p_admin boolean)
                RETURNS TABLE(id uuid,customer_id uuid,status varchar,provider varchar,reason varchar,reviewed_by uuid,reviewed_at timestamptz,version integer,created_at timestamptz,updated_at timestamptz,customer_user_id uuid,customer_name varchar,is_demo boolean,customer_email varchar) LANGUAGE sql STABLE AS $$
                 SELECT t.id,t.customer_id,t.status::varchar,t.provider::varchar,t.reason::varchar,t.reviewed_by,t.reviewed_at,t.version,t.created_at,t.updated_at,cu.user_id,cu.full_name::varchar,true,cu.email::varchar FROM realestate.kyc_verifications t JOIN realestate.customers cu ON cu.id=t.customer_id WHERE t.id=p_id AND (p_admin OR cu.user_id=p_actor);
                $$;
                CREATE OR REPLACE FUNCTION realestate.fn_kyc_search(p_actor uuid,p_admin boolean,p_status varchar,p_keyword varchar,p_sort varchar,p_desc boolean,p_limit integer,p_offset integer)
                RETURNS TABLE(id uuid,customer_id uuid,status varchar,provider varchar,reason varchar,reviewed_by uuid,reviewed_at timestamptz,version integer,created_at timestamptz,updated_at timestamptz,customer_user_id uuid,customer_name varchar,is_demo boolean,customer_email varchar,total_count bigint) LANGUAGE sql STABLE AS $$
                 SELECT v.*,count(*) OVER() FROM realestate.kyc_verifications t
                 CROSS JOIN LATERAL realestate.fn_kyc_get_by_id(t.id,p_actor,p_admin) v
                 WHERE (p_status IS NULL OR v.status=p_status) AND (p_keyword IS NULL OR v::text ILIKE '%'||p_keyword||'%')
                 ORDER BY CASE WHEN lower(p_sort)='status' AND NOT p_desc THEN v.status END ASC,
                 CASE WHEN lower(p_sort)='status' AND p_desc THEN v.status END DESC,
                 CASE WHEN NOT p_desc THEN v.created_at END ASC, CASE WHEN p_desc THEN v.created_at END DESC,v.id
                 LIMIT p_limit OFFSET p_offset;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_contract_get_by_id(p_id uuid,p_actor uuid,p_admin boolean)
                RETURNS TABLE(id uuid,listing_id uuid,customer_id uuid,agent_id uuid,property_id uuid,type varchar,price numeric,months integer,start_date timestamptz,terms varchar,commission_rate numeric,commission_amount numeric,transaction_value numeric,status varchar,version integer,content_snapshot varchar,content_hash varchar,customer_signed_at timestamptz,admin_signed_at timestamptz,pdf_hash varchar,cancellation_reason varchar,created_at timestamptz,updated_at timestamptz,customer_user_id uuid,customer_name varchar,customer_email varchar,agent_user_id uuid,agent_name varchar,agent_email varchar) LANGUAGE sql STABLE AS $$
                 SELECT t.id,t.listing_id,t.customer_id,t.agent_id,t.property_id,t.type::varchar,t.price,t.months,t.start_date,t.terms::varchar,t.commission_rate,t.commission_amount,t.transaction_value,t.status::varchar,t.version,t.content_snapshot::varchar,t.content_hash::varchar,t.customer_signed_at,t.admin_signed_at,t.pdf_hash::varchar,t.cancellation_reason::varchar,t.created_at,t.updated_at,cu.user_id,cu.full_name::varchar,cu.email::varchar,a.user_id,a.full_name::varchar,a.email::varchar FROM realestate.contracts t JOIN realestate.customers cu ON cu.id=t.customer_id JOIN realestate.agents a ON a.id=t.agent_id WHERE t.id=p_id AND (p_admin OR cu.user_id=p_actor OR a.user_id=p_actor);
                $$;
                CREATE OR REPLACE FUNCTION realestate.fn_contract_search(p_actor uuid,p_admin boolean,p_status varchar,p_keyword varchar,p_sort varchar,p_desc boolean,p_limit integer,p_offset integer)
                RETURNS TABLE(id uuid,listing_id uuid,customer_id uuid,agent_id uuid,property_id uuid,type varchar,price numeric,months integer,start_date timestamptz,terms varchar,commission_rate numeric,commission_amount numeric,transaction_value numeric,status varchar,version integer,content_snapshot varchar,content_hash varchar,customer_signed_at timestamptz,admin_signed_at timestamptz,pdf_hash varchar,cancellation_reason varchar,created_at timestamptz,updated_at timestamptz,customer_user_id uuid,customer_name varchar,customer_email varchar,agent_user_id uuid,agent_name varchar,agent_email varchar,total_count bigint) LANGUAGE sql STABLE AS $$
                 SELECT v.*,count(*) OVER() FROM realestate.contracts t
                 CROSS JOIN LATERAL realestate.fn_contract_get_by_id(t.id,p_actor,p_admin) v
                 WHERE (p_status IS NULL OR v.status=p_status) AND (p_keyword IS NULL OR v::text ILIKE '%'||p_keyword||'%')
                 ORDER BY CASE WHEN lower(p_sort)='status' AND NOT p_desc THEN v.status END ASC,
                 CASE WHEN lower(p_sort)='status' AND p_desc THEN v.status END DESC,
                 CASE WHEN NOT p_desc THEN v.created_at END ASC, CASE WHEN p_desc THEN v.created_at END DESC,v.id
                 LIMIT p_limit OFFSET p_offset;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_commission_get_by_id(p_id uuid,p_actor uuid,p_admin boolean)
                RETURNS TABLE(id uuid,contract_id uuid,agent_id uuid,amount numeric,rate numeric,transaction_value numeric,status varchar,version integer,approved_at timestamptz,approved_by uuid,paid_at timestamptz,paid_by uuid,payment_reference varchar,cancellation_reason varchar,created_at timestamptz,updated_at timestamptz,agent_user_id uuid,customer_user_id uuid) LANGUAGE sql STABLE AS $$
                 SELECT t.id,t.contract_id,t.agent_id,t.amount,t.rate,t.transaction_value,t.status::varchar,t.version,t.approved_at,t.approved_by,t.paid_at,t.paid_by,t.payment_reference::varchar,t.cancellation_reason::varchar,t.created_at,t.updated_at,a.user_id,cu.user_id FROM realestate.commissions t JOIN realestate.contracts c ON c.id=t.contract_id JOIN realestate.customers cu ON cu.id=c.customer_id JOIN realestate.agents a ON a.id=c.agent_id WHERE t.id=p_id AND (p_admin OR a.user_id=p_actor);
                $$;
                CREATE OR REPLACE FUNCTION realestate.fn_commission_search(p_actor uuid,p_admin boolean,p_status varchar,p_keyword varchar,p_sort varchar,p_desc boolean,p_limit integer,p_offset integer)
                RETURNS TABLE(id uuid,contract_id uuid,agent_id uuid,amount numeric,rate numeric,transaction_value numeric,status varchar,version integer,approved_at timestamptz,approved_by uuid,paid_at timestamptz,paid_by uuid,payment_reference varchar,cancellation_reason varchar,created_at timestamptz,updated_at timestamptz,agent_user_id uuid,customer_user_id uuid,total_count bigint) LANGUAGE sql STABLE AS $$
                 SELECT v.*,count(*) OVER() FROM realestate.commissions t
                 CROSS JOIN LATERAL realestate.fn_commission_get_by_id(t.id,p_actor,p_admin) v
                 WHERE (p_status IS NULL OR v.status=p_status) AND (p_keyword IS NULL OR v::text ILIKE '%'||p_keyword||'%')
                 ORDER BY CASE WHEN lower(p_sort)='status' AND NOT p_desc THEN v.status END ASC,
                 CASE WHEN lower(p_sort)='status' AND p_desc THEN v.status END DESC,
                 CASE WHEN NOT p_desc THEN v.created_at END ASC, CASE WHEN p_desc THEN v.created_at END DESC,v.id
                 LIMIT p_limit OFFSET p_offset;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_invoice_get_by_id(p_id uuid,p_actor uuid,p_admin boolean)
                RETURNS TABLE(id uuid,contract_id uuid,code varchar,amount numeric,description varchar,status varchar,version integer,issued_at timestamptz,paid_at timestamptz,payment_reference varchar,cancellation_reason varchar,pdf_hash varchar,created_at timestamptz,updated_at timestamptz,agent_user_id uuid,customer_user_id uuid) LANGUAGE sql STABLE AS $$
                 SELECT t.id,t.contract_id,t.code::varchar,t.amount,t.description::varchar,t.status::varchar,t.version,t.issued_at,t.paid_at,t.payment_reference::varchar,t.cancellation_reason::varchar,t.pdf_hash::varchar,t.created_at,t.updated_at,a.user_id,cu.user_id FROM realestate.invoices t JOIN realestate.contracts c ON c.id=t.contract_id JOIN realestate.customers cu ON cu.id=c.customer_id JOIN realestate.agents a ON a.id=c.agent_id WHERE t.id=p_id AND (p_admin OR a.user_id=p_actor OR cu.user_id=p_actor);
                $$;
                CREATE OR REPLACE FUNCTION realestate.fn_invoice_search(p_actor uuid,p_admin boolean,p_status varchar,p_keyword varchar,p_sort varchar,p_desc boolean,p_limit integer,p_offset integer)
                RETURNS TABLE(id uuid,contract_id uuid,code varchar,amount numeric,description varchar,status varchar,version integer,issued_at timestamptz,paid_at timestamptz,payment_reference varchar,cancellation_reason varchar,pdf_hash varchar,created_at timestamptz,updated_at timestamptz,agent_user_id uuid,customer_user_id uuid,total_count bigint) LANGUAGE sql STABLE AS $$
                 SELECT v.*,count(*) OVER() FROM realestate.invoices t
                 CROSS JOIN LATERAL realestate.fn_invoice_get_by_id(t.id,p_actor,p_admin) v
                 WHERE (p_status IS NULL OR v.status=p_status) AND (p_keyword IS NULL OR v::text ILIKE '%'||p_keyword||'%')
                 ORDER BY CASE WHEN lower(p_sort)='status' AND NOT p_desc THEN v.status END ASC,
                 CASE WHEN lower(p_sort)='status' AND p_desc THEN v.status END DESC,
                 CASE WHEN NOT p_desc THEN v.created_at END ASC, CASE WHEN p_desc THEN v.created_at END DESC,v.id
                 LIMIT p_limit OFFSET p_offset;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_workflow_job_get(p_id uuid)
                RETURNS SETOF realestate.workflow_jobs LANGUAGE sql STABLE AS $$
                 SELECT * FROM realestate.workflow_jobs WHERE id=p_id AND status='Pending';
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS tr_listing_contract_guard ON realestate.listings;
                DROP TRIGGER IF EXISTS tr_property_contract_guard ON realestate.properties;
                ALTER TABLE realestate.contracts DROP CONSTRAINT IF EXISTS ck_contract_values;
                ALTER TABLE realestate.commissions DROP CONSTRAINT IF EXISTS ck_commission_amount;
                ALTER TABLE realestate.invoices DROP CONSTRAINT IF EXISTS ck_invoice_amount;
                DO $drop$
                DECLARE r record;
                BEGIN
                 FOR r IN SELECT p.oid::regprocedure AS signature,p.prokind FROM pg_proc p JOIN pg_namespace n ON n.oid=p.pronamespace
                 WHERE n.nspname='realestate' AND p.proname IN ('sp_workflow_job_add','sp_kyc_write','sp_contract_write','sp_commission_write','sp_invoice_write','fn_workflow_document','fn_workflow_jobs','sp_workflow_job_claim','sp_workflow_job_complete','sp_workflow_pdf_attach','fn_kyc_agent_status','fn_guard_contract_listing','fn_guard_property_delete','fn_kyc_get_by_id','fn_kyc_search','fn_contract_get_by_id','fn_contract_search','fn_commission_get_by_id','fn_commission_search','fn_invoice_get_by_id','fn_invoice_search','fn_workflow_job_get')
                 LOOP
                 EXECUTE 'DROP ' || CASE WHEN r.prokind='p' THEN 'PROCEDURE ' ELSE 'FUNCTION ' END || r.signature || ' CASCADE';
                 END LOOP;
                END $drop$;
                """);
        }
    }
}
