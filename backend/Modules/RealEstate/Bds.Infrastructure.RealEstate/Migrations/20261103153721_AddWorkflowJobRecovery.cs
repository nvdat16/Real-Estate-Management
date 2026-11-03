using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bds.Infrastructure.RealEstate.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkflowJobRecovery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION realestate.fn_workflow_job_get(p_id uuid)
                RETURNS SETOF realestate.workflow_jobs LANGUAGE sql STABLE AS $$
                 SELECT * FROM realestate.workflow_jobs WHERE id=p_id AND status IN ('Pending','Failed');
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION realestate.fn_workflow_job_get(p_id uuid)
                RETURNS SETOF realestate.workflow_jobs LANGUAGE sql STABLE AS $$
                 SELECT * FROM realestate.workflow_jobs WHERE id=p_id AND status='Pending';
                $$;
                """);
        }
    }
}
