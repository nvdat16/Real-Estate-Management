using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bds.Infrastructure.RealEstate.Migrations
{
    /// <inheritdoc />
    public partial class AddReportProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION realestate.fn_report_listing_status(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz)
                RETURNS TABLE(status varchar, type varchar, total bigint, amount numeric) LANGUAGE sql STABLE AS $$
                 SELECT l.status::varchar, l.type::varchar, count(*), coalesce(sum(l.price), 0)
                 FROM realestate.listings l JOIN realestate.agents a ON a.id = l.agent_id
                 WHERE NOT l.is_deleted AND (p_admin OR a.user_id = p_actor) AND l.created_at >= p_from AND l.created_at < p_to
                 GROUP BY l.status, l.type;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_report_contract_status(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz)
                RETURNS TABLE(status varchar, type varchar, total bigint, amount numeric) LANGUAGE sql STABLE AS $$
                 SELECT c.status::varchar, c.type::varchar, count(*), coalesce(sum(c.transaction_value), 0)
                 FROM realestate.contracts c JOIN realestate.agents a ON a.id = c.agent_id
                 WHERE (p_admin OR a.user_id = p_actor) AND c.created_at >= p_from AND c.created_at < p_to
                 GROUP BY c.status, c.type;
                $$;

                -- A contract counts as signed in the period when its last signature falls inside it.
                CREATE OR REPLACE FUNCTION realestate.fn_report_signed_contracts(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz)
                RETURNS TABLE(status varchar, type varchar, total bigint, amount numeric) LANGUAGE sql STABLE AS $$
                 SELECT 'Signed'::varchar, c.type::varchar, count(*), coalesce(sum(c.transaction_value), 0)
                 FROM realestate.contracts c JOIN realestate.agents a ON a.id = c.agent_id
                 WHERE c.status = 'Signed' AND (p_admin OR a.user_id = p_actor)
                   AND greatest(c.customer_signed_at, c.admin_signed_at) >= p_from AND greatest(c.customer_signed_at, c.admin_signed_at) < p_to
                 GROUP BY c.type;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_report_commission_status(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz)
                RETURNS TABLE(status varchar, type varchar, total bigint, amount numeric) LANGUAGE sql STABLE AS $$
                 SELECT m.status::varchar, NULL::varchar, count(*), coalesce(sum(m.amount), 0)
                 FROM realestate.commissions m JOIN realestate.agents a ON a.id = m.agent_id
                 WHERE (p_admin OR a.user_id = p_actor) AND m.created_at >= p_from AND m.created_at < p_to
                 GROUP BY m.status;
                $$;

                -- Agents only see properties they have listed.
                CREATE OR REPLACE FUNCTION realestate.fn_report_project_inventory(p_actor uuid, p_admin boolean)
                RETURNS TABLE(project_id uuid, code varchar, name varchar, total bigint, available bigint, reserved bigint, sold bigint, rented bigint)
                LANGUAGE sql STABLE AS $$
                 SELECT p.id, p.code::varchar, p.name::varchar, count(*),
                  count(*) FILTER (WHERE pr.status = 'Available'), count(*) FILTER (WHERE pr.status = 'Reserved'),
                  count(*) FILTER (WHERE pr.status = 'Sold'), count(*) FILTER (WHERE pr.status = 'Rented')
                 FROM realestate.projects p JOIN realestate.properties pr ON pr.project_id = p.id AND NOT pr.is_deleted
                 WHERE NOT p.is_deleted AND (p_admin OR EXISTS (
                  SELECT 1 FROM realestate.listings l JOIN realestate.agents a ON a.id = l.agent_id
                  WHERE l.property_id = pr.id AND NOT l.is_deleted AND a.user_id = p_actor))
                 GROUP BY p.id, p.code, p.name
                 ORDER BY p.code
                 LIMIT 200;
                $$;

                -- Periods are cut in Vietnam local time so a month matches what users see on screen.
                CREATE OR REPLACE FUNCTION realestate.fn_report_period(p_kind varchar, p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz, p_unit varchar)
                RETURNS TABLE(period date, status varchar, total bigint) LANGUAGE sql STABLE AS $$
                 SELECT date_trunc(CASE WHEN p_unit IN ('day', 'week', 'month') THEN p_unit ELSE 'month' END,
                         x.created_at AT TIME ZONE 'Asia/Ho_Chi_Minh')::date,
                        x.status, count(*)
                 FROM (
                  SELECT l.created_at, l.status::varchar AS status
                  FROM realestate.listings l JOIN realestate.agents a ON a.id = l.agent_id
                  WHERE p_kind = 'listings' AND NOT l.is_deleted AND (p_admin OR a.user_id = p_actor)
                  UNION ALL
                  SELECT c.created_at, c.status::varchar
                  FROM realestate.contracts c JOIN realestate.agents a ON a.id = c.agent_id
                  WHERE p_kind = 'contracts' AND (p_admin OR a.user_id = p_actor)
                 ) x
                 WHERE x.created_at >= p_from AND x.created_at < p_to
                 GROUP BY 1, 2
                 ORDER BY 1, 2;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_export_listings(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz, p_status varchar, p_limit integer)
                RETURNS TABLE(id uuid, title varchar, type varchar, status varchar, price numeric, project_code varchar, project_name varchar,
                 property_code varchar, province_name varchar, district_name varchar, agent_name varchar, agent_email varchar,
                 created_at timestamptz, submitted_at timestamptz, reviewed_at timestamptz)
                LANGUAGE sql STABLE AS $$
                 SELECT l.id, l.title::varchar, l.type::varchar, l.status::varchar, l.price, p.code::varchar, p.name::varchar,
                  pr.code::varchar, pv.name::varchar, d.name::varchar, a.full_name::varchar, a.email::varchar,
                  l.created_at, l.submitted_at, l.reviewed_at
                 FROM realestate.listings l
                 JOIN realestate.agents a ON a.id = l.agent_id
                 JOIN realestate.properties pr ON pr.id = l.property_id
                 JOIN realestate.projects p ON p.id = pr.project_id
                 JOIN realestate.provinces pv ON pv.id = p.province_id
                 JOIN realestate.districts d ON d.id = p.district_id
                 WHERE NOT l.is_deleted AND (p_admin OR a.user_id = p_actor)
                   AND l.created_at >= p_from AND l.created_at < p_to AND (p_status IS NULL OR l.status = p_status)
                 ORDER BY l.created_at DESC, l.id
                 LIMIT p_limit;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_export_contracts(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz, p_status varchar, p_limit integer)
                RETURNS TABLE(id uuid, type varchar, status varchar, price numeric, months integer, transaction_value numeric,
                 commission_rate numeric, commission_amount numeric, project_code varchar, property_code varchar,
                 customer_name varchar, customer_email varchar, agent_name varchar, created_at timestamptz, signed_at timestamptz)
                LANGUAGE sql STABLE AS $$
                 SELECT c.id, c.type::varchar, c.status::varchar, c.price, c.months, c.transaction_value,
                  c.commission_rate, c.commission_amount, p.code::varchar, pr.code::varchar,
                  cu.full_name::varchar, cu.email::varchar, a.full_name::varchar, c.created_at,
                  CASE WHEN c.status = 'Signed' THEN greatest(c.customer_signed_at, c.admin_signed_at) END
                 FROM realestate.contracts c
                 JOIN realestate.customers cu ON cu.id = c.customer_id
                 JOIN realestate.agents a ON a.id = c.agent_id
                 JOIN realestate.properties pr ON pr.id = c.property_id
                 JOIN realestate.projects p ON p.id = pr.project_id
                 WHERE (p_admin OR a.user_id = p_actor)
                   AND c.created_at >= p_from AND c.created_at < p_to AND (p_status IS NULL OR c.status = p_status)
                 ORDER BY c.created_at DESC, c.id
                 LIMIT p_limit;
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_export_commissions(p_actor uuid, p_admin boolean, p_from timestamptz, p_to timestamptz, p_status varchar, p_limit integer)
                RETURNS TABLE(id uuid, contract_id uuid, agent_name varchar, agent_email varchar, rate numeric, transaction_value numeric,
                 amount numeric, status varchar, created_at timestamptz, approved_at timestamptz, paid_at timestamptz, payment_reference varchar)
                LANGUAGE sql STABLE AS $$
                 SELECT m.id, m.contract_id, a.full_name::varchar, a.email::varchar, m.rate, m.transaction_value,
                  m.amount, m.status::varchar, m.created_at, m.approved_at, m.paid_at, m.payment_reference::varchar
                 FROM realestate.commissions m JOIN realestate.agents a ON a.id = m.agent_id
                 WHERE (p_admin OR a.user_id = p_actor)
                   AND m.created_at >= p_from AND m.created_at < p_to AND (p_status IS NULL OR m.status = p_status)
                 ORDER BY m.created_at DESC, m.id
                 LIMIT p_limit;
                $$;

                -- The export status is derived from its file and its workflow job, so it cannot drift.
                CREATE OR REPLACE FUNCTION realestate.fn_export_job_get(p_id uuid, p_actor uuid, p_admin boolean)
                RETURNS TABLE(id uuid, requested_by uuid, is_admin boolean, type varchar, format varchar, filters varchar, status varchar,
                 file_key varchar, file_hash varchar, file_name varchar, row_count integer, truncated boolean,
                 created_at timestamptz, completed_at timestamptz)
                LANGUAGE sql STABLE AS $$
                 SELECT e.id, e.requested_by, e.is_admin, e.type::varchar, e.format::varchar, e.filters::varchar,
                  (CASE WHEN e.file_key IS NOT NULL THEN 'Completed' WHEN w.status = 'Failed' THEN 'Failed' ELSE 'Pending' END)::varchar,
                  e.file_key::varchar, e.file_hash::varchar, e.file_name::varchar, e.row_count, e.truncated, e.created_at, e.completed_at
                 FROM realestate.export_jobs e
                 LEFT JOIN realestate.workflow_jobs w ON w.kind = 'Export' AND w.resource_id = e.id
                 WHERE e.id = p_id AND (p_admin OR e.requested_by = p_actor);
                $$;

                CREATE OR REPLACE FUNCTION realestate.fn_export_job_search(p_actor uuid, p_type varchar, p_limit integer, p_offset integer)
                RETURNS TABLE(id uuid, requested_by uuid, is_admin boolean, type varchar, format varchar, filters varchar, status varchar,
                 file_key varchar, file_hash varchar, file_name varchar, row_count integer, truncated boolean,
                 created_at timestamptz, completed_at timestamptz, total_count bigint)
                LANGUAGE sql STABLE AS $$
                 SELECT v.*, count(*) OVER()
                 FROM realestate.export_jobs e
                 CROSS JOIN LATERAL realestate.fn_export_job_get(e.id, p_actor, false) v
                 WHERE e.requested_by = p_actor AND (p_type IS NULL OR e.type = p_type)
                 ORDER BY e.created_at DESC, e.id
                 LIMIT p_limit OFFSET p_offset;
                $$;

                -- p_result: 0 success, 1 too many pending exports for this user.
                CREATE OR REPLACE PROCEDURE realestate.sp_export_create(p_id uuid, p_actor uuid, p_admin boolean, p_type varchar,
                 p_format varchar, p_filters text, INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                BEGIN
                 -- Serializes concurrent requests of one user so the pending limit cannot be bypassed.
                 PERFORM pg_advisory_xact_lock(hashtext('export:' || p_actor::text));
                 IF (SELECT count(*) FROM realestate.export_jobs e
                     JOIN realestate.workflow_jobs w ON w.kind = 'Export' AND w.resource_id = e.id
                     WHERE e.requested_by = p_actor AND w.status = 'Pending') >= 5 THEN
                  p_result := 1;
                  RETURN;
                 END IF;
                 INSERT INTO realestate.export_jobs(id, requested_by, is_admin, type, format, filters, truncated, created_at)
                 VALUES (p_id, p_actor, p_admin, p_type, p_format, p_filters, false, now());
                 CALL realestate.sp_workflow_job_add('Export', p_id, '{}');
                 p_result := 0;
                END; $$;

                -- p_result: 0 attached, 1 already attached (a retried job must discard its file).
                CREATE OR REPLACE PROCEDURE realestate.sp_export_complete(p_id uuid, p_key varchar, p_hash varchar, p_name varchar,
                 p_rows integer, p_truncated boolean, INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                BEGIN
                 UPDATE realestate.export_jobs
                 SET file_key = p_key, file_hash = p_hash, file_name = p_name, row_count = p_rows, truncated = p_truncated,
                     completed_at = now(), updated_at = now()
                 WHERE id = p_id AND file_key IS NULL;
                 p_result := CASE WHEN FOUND THEN 0 ELSE 1 END;
                END; $$;

                -- All rows are inserted or none. p_errors returns [{row, field, code}] when p_result = 1.
                -- p_result: 0 success, 1 invalid rows, 2 duplicate code created concurrently.
                CREATE OR REPLACE PROCEDURE realestate.sp_project_import(p_rows text, INOUT p_errors text DEFAULT NULL, INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                DECLARE
                 v_errors jsonb;
                BEGIN
                 WITH r AS (
                  SELECT * FROM jsonb_to_recordset(p_rows::jsonb) AS x(id uuid, "row" integer, code varchar, name varchar,
                   province_code varchar, district_code varchar, address_line varchar, developer varchar)
                 ), resolved AS (
                  SELECT r.*, pv.id AS province_id, d.id AS district_id
                  FROM r
                  LEFT JOIN realestate.provinces pv ON pv.code = r.province_code
                  LEFT JOIN realestate.districts d ON d.code = r.district_code AND d.province_id = pv.id
                 )
                 SELECT coalesce(jsonb_agg(to_jsonb(e) ORDER BY e."row", e.field), '[]'::jsonb) INTO v_errors FROM (
                  SELECT "row", 'provinceCode' AS field, 'province_not_found' AS code FROM resolved WHERE province_id IS NULL
                  UNION ALL
                  SELECT "row", 'districtCode', 'district_not_found' FROM resolved WHERE province_id IS NOT NULL AND district_id IS NULL
                  UNION ALL
                  SELECT "row", 'code', 'code_exists' FROM r
                  WHERE EXISTS (SELECT 1 FROM realestate.projects p WHERE p.code = r.code AND NOT p.is_deleted)
                 ) e;

                 IF jsonb_array_length(v_errors) > 0 THEN
                  p_errors := v_errors::text;
                  p_result := 1;
                  RETURN;
                 END IF;

                 INSERT INTO realestate.projects(id, code, name, province_id, district_id, address_line, developer, status, is_deleted, created_at)
                 SELECT r.id, r.code, r.name, pv.id, d.id, r.address_line, r.developer, 'Active', false, now()
                 FROM jsonb_to_recordset(p_rows::jsonb) AS r(id uuid, code varchar, name varchar, province_code varchar,
                  district_code varchar, address_line varchar, developer varchar)
                 JOIN realestate.provinces pv ON pv.code = r.province_code
                 JOIN realestate.districts d ON d.code = r.district_code AND d.province_id = pv.id;
                 p_errors := '[]';
                 p_result := 0;
                EXCEPTION
                 WHEN unique_violation THEN
                  p_errors := '[]';
                  p_result := 2;
                END; $$;

                -- Same contract as sp_project_import; properties are attached to an active project by its code.
                CREATE OR REPLACE PROCEDURE realestate.sp_property_import(p_rows text, INOUT p_errors text DEFAULT NULL, INOUT p_result integer DEFAULT NULL)
                LANGUAGE plpgsql AS $$
                DECLARE
                 v_errors jsonb;
                BEGIN
                 -- Same lock as sp_property_create so a project cannot be deactivated or deleted mid-import.
                 PERFORM 1 FROM realestate.projects p
                 WHERE NOT p.is_deleted AND p.code IN (SELECT x.project_code FROM jsonb_to_recordset(p_rows::jsonb) AS x(project_code varchar))
                 FOR SHARE;

                 WITH r AS (
                  SELECT * FROM jsonb_to_recordset(p_rows::jsonb) AS x(id uuid, "row" integer, project_code varchar, code varchar)
                 ), resolved AS (
                  SELECT r.*, p.id AS project_id, p.status AS project_status
                  FROM r LEFT JOIN realestate.projects p ON p.code = r.project_code AND NOT p.is_deleted
                 )
                 SELECT coalesce(jsonb_agg(to_jsonb(e) ORDER BY e."row", e.field), '[]'::jsonb) INTO v_errors FROM (
                  SELECT "row", 'projectCode' AS field, 'project_not_found' AS code FROM resolved WHERE project_id IS NULL
                  UNION ALL
                  SELECT "row", 'projectCode', 'project_inactive' FROM resolved WHERE project_id IS NOT NULL AND project_status <> 'Active'
                  UNION ALL
                  SELECT "row", 'code', 'code_exists' FROM resolved
                  WHERE EXISTS (SELECT 1 FROM realestate.properties pr WHERE pr.project_id = resolved.project_id AND pr.code = resolved.code AND NOT pr.is_deleted)
                 ) e;

                 IF jsonb_array_length(v_errors) > 0 THEN
                  p_errors := v_errors::text;
                  p_result := 1;
                  RETURN;
                 END IF;

                 INSERT INTO realestate.properties(id, project_id, code, area, floor, position, bedrooms, direction, status, is_deleted, created_at)
                 SELECT r.id, p.id, r.code, r.area, r.floor, r.position, r.bedrooms, r.direction, 'Available', false, now()
                 FROM jsonb_to_recordset(p_rows::jsonb) AS r(id uuid, project_code varchar, code varchar, area numeric, floor integer,
                  position varchar, bedrooms integer, direction varchar)
                 JOIN realestate.projects p ON p.code = r.project_code AND NOT p.is_deleted;
                 p_errors := '[]';
                 p_result := 0;
                EXCEPTION
                 WHEN unique_violation THEN
                  p_errors := '[]';
                  p_result := 2;
                END; $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP PROCEDURE IF EXISTS realestate.sp_property_import(text, text, integer);
                DROP PROCEDURE IF EXISTS realestate.sp_project_import(text, text, integer);
                DROP PROCEDURE IF EXISTS realestate.sp_export_complete(uuid, varchar, varchar, varchar, integer, boolean, integer);
                DROP PROCEDURE IF EXISTS realestate.sp_export_create(uuid, uuid, boolean, varchar, varchar, text, integer);
                DROP FUNCTION IF EXISTS realestate.fn_export_job_search(uuid, varchar, integer, integer);
                DROP FUNCTION IF EXISTS realestate.fn_export_job_get(uuid, uuid, boolean);
                DROP FUNCTION IF EXISTS realestate.fn_export_commissions(uuid, boolean, timestamptz, timestamptz, varchar, integer);
                DROP FUNCTION IF EXISTS realestate.fn_export_contracts(uuid, boolean, timestamptz, timestamptz, varchar, integer);
                DROP FUNCTION IF EXISTS realestate.fn_export_listings(uuid, boolean, timestamptz, timestamptz, varchar, integer);
                DROP FUNCTION IF EXISTS realestate.fn_report_period(varchar, uuid, boolean, timestamptz, timestamptz, varchar);
                DROP FUNCTION IF EXISTS realestate.fn_report_project_inventory(uuid, boolean);
                DROP FUNCTION IF EXISTS realestate.fn_report_commission_status(uuid, boolean, timestamptz, timestamptz);
                DROP FUNCTION IF EXISTS realestate.fn_report_signed_contracts(uuid, boolean, timestamptz, timestamptz);
                DROP FUNCTION IF EXISTS realestate.fn_report_contract_status(uuid, boolean, timestamptz, timestamptz);
                DROP FUNCTION IF EXISTS realestate.fn_report_listing_status(uuid, boolean, timestamptz, timestamptz);
                """);
        }
    }
}
