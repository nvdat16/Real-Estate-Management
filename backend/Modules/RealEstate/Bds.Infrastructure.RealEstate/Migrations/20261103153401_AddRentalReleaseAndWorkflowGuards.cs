using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bds.Infrastructure.RealEstate.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalReleaseAndWorkflowGuards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_contract_active_property",
                schema: "realestate",
                table: "contracts");

            migrationBuilder.AddColumn<DateTime>(
                name: "rental_released_at",
                schema: "realestate",
                table: "contracts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_contract_active_property",
                schema: "realestate",
                table: "contracts",
                column: "property_id",
                unique: true,
                filter: "status IN ('PendingSigning', 'Signed') AND rental_released_at IS NULL");
            migrationBuilder.Sql("""
                DROP FUNCTION realestate.fn_contract_search(uuid,boolean,varchar,varchar,varchar,boolean,integer,integer);
                DROP FUNCTION realestate.fn_contract_get_by_id(uuid,uuid,boolean);
                CREATE OR REPLACE FUNCTION realestate.fn_contract_get_by_id(p_id uuid,p_actor uuid,p_admin boolean)
                RETURNS TABLE(id uuid,listing_id uuid,customer_id uuid,agent_id uuid,property_id uuid,type varchar,price numeric,months integer,start_date timestamptz,terms varchar,commission_rate numeric,commission_amount numeric,transaction_value numeric,status varchar,version integer,content_snapshot varchar,content_hash varchar,customer_signed_at timestamptz,admin_signed_at timestamptz,pdf_hash varchar,rental_released_at timestamptz,cancellation_reason varchar,created_at timestamptz,updated_at timestamptz,customer_user_id uuid,customer_name varchar,customer_email varchar,agent_user_id uuid,agent_name varchar,agent_email varchar) LANGUAGE sql STABLE AS $$
                 SELECT t.id,t.listing_id,t.customer_id,t.agent_id,t.property_id,t.type::varchar,t.price,t.months,t.start_date,t.terms::varchar,t.commission_rate,t.commission_amount,t.transaction_value,t.status::varchar,t.version,t.content_snapshot::varchar,t.content_hash::varchar,t.customer_signed_at,t.admin_signed_at,t.pdf_hash::varchar,t.rental_released_at,t.cancellation_reason::varchar,t.created_at,t.updated_at,cu.user_id,cu.full_name::varchar,cu.email::varchar,a.user_id,a.full_name::varchar,a.email::varchar FROM realestate.contracts t JOIN realestate.customers cu ON cu.id=t.customer_id JOIN realestate.agents a ON a.id=t.agent_id WHERE t.id=p_id AND (p_admin OR cu.user_id=p_actor OR a.user_id=p_actor);
                $$;
                CREATE OR REPLACE FUNCTION realestate.fn_contract_search(p_actor uuid,p_admin boolean,p_status varchar,p_keyword varchar,p_sort varchar,p_desc boolean,p_limit integer,p_offset integer)
                RETURNS TABLE(id uuid,listing_id uuid,customer_id uuid,agent_id uuid,property_id uuid,type varchar,price numeric,months integer,start_date timestamptz,terms varchar,commission_rate numeric,commission_amount numeric,transaction_value numeric,status varchar,version integer,content_snapshot varchar,content_hash varchar,customer_signed_at timestamptz,admin_signed_at timestamptz,pdf_hash varchar,rental_released_at timestamptz,cancellation_reason varchar,created_at timestamptz,updated_at timestamptz,customer_user_id uuid,customer_name varchar,customer_email varchar,agent_user_id uuid,agent_name varchar,agent_email varchar,total_count bigint) LANGUAGE sql STABLE AS $$
                 SELECT v.*,count(*) OVER() FROM realestate.contracts t
                 CROSS JOIN LATERAL realestate.fn_contract_get_by_id(t.id,p_actor,p_admin) v
                 WHERE (p_status IS NULL OR v.status=p_status) AND (p_keyword IS NULL OR v::text ILIKE '%'||p_keyword||'%')
                 ORDER BY CASE WHEN lower(p_sort)='status' AND NOT p_desc THEN v.status END ASC,
                 CASE WHEN lower(p_sort)='status' AND p_desc THEN v.status END DESC,
                 CASE WHEN NOT p_desc THEN v.created_at END ASC, CASE WHEN p_desc THEN v.created_at END DESC,v.id
                 LIMIT p_limit OFFSET p_offset;
                $$;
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
                  IF NOT FOUND OR l.status<>'Approved' OR l.type<>c.type THEN p_result:=3; RETURN; END IF;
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
                 IF p_action='release-rental' THEN
                  IF NOT p_admin THEN p_result:=2; RETURN; END IF;
                  IF c.status<>'Signed' OR c.type<>'Rent' OR c.rental_released_at IS NOT NULL OR
                     (c.start_date + make_interval(months=>c.months))>now() THEN p_result:=3; RETURN; END IF;
                  PERFORM 1 FROM realestate.listings WHERE id=c.listing_id FOR UPDATE;
                  SELECT * INTO pr FROM realestate.properties WHERE id=c.property_id FOR UPDATE;
                  IF pr.status<>'Rented' THEN p_result:=6; RETURN; END IF;
                  UPDATE realestate.contracts SET rental_released_at=now(),version=version+1,updated_at=now() WHERE id=p_id;
                  UPDATE realestate.properties SET status='Available',updated_at=now() WHERE id=c.property_id;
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
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION realestate.fn_contract_search(uuid,boolean,varchar,varchar,varchar,boolean,integer,integer);
                DROP FUNCTION realestate.fn_contract_get_by_id(uuid,uuid,boolean);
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
                """);
            migrationBuilder.DropIndex(
                name: "ix_contract_active_property",
                schema: "realestate",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "rental_released_at",
                schema: "realestate",
                table: "contracts");

            migrationBuilder.CreateIndex(
                name: "ix_contract_active_property",
                schema: "realestate",
                table: "contracts",
                column: "property_id",
                unique: true,
                filter: "status IN ('PendingSigning', 'Signed')");
        }
    }
}
