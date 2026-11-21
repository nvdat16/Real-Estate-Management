using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Infrastructure.Documents;

namespace Bds.Tests.Integration.Workflows;

public sealed class ReportWorkflowTests
{
    private const string ProjectHeader = "Mã dự án,Tên dự án,Mã tỉnh/thành,Mã quận/huyện,Địa chỉ,Chủ đầu tư\r\n";
    private static readonly string[] PropertyHeaders = ["Mã dự án", "Mã căn", "Diện tích (m2)", "Tầng", "Vị trí", "Số phòng ngủ", "Hướng"];

    [WorkflowFact]
    public async Task Reports_match_source_rows_and_follow_the_viewer_scope()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (agent, agentId) = await host.AgentAsync();
        var (other, otherId) = await host.AgentAsync();
        var (customer, customerId) = await host.CustomerAsync();
        var first = await host.ListingAsync(agentId);
        await host.ListingAsync(agentId, "Rent");
        await host.ListingAsync(otherId);
        await host.ContractAsync(agent, first.ListingId, customerId);

        var mine = await WorkflowTestHost.JsonAsync(await agent.GetAsync("/api/v1/reports/dashboard"));
        Assert.Equal(2, mine.GetProperty("totalListings").GetInt64());
        Assert.Equal(1, mine.GetProperty("totalContracts").GetInt64());
        Assert.Equal(2, mine.GetProperty("inventory").GetArrayLength());
        Assert.Equal(2, Status(mine.GetProperty("listingsByStatus"), "Approved"));
        Assert.Equal(1, Status(mine.GetProperty("contractsByStatus"), "Draft"));

        var theirs = await WorkflowTestHost.JsonAsync(await other.GetAsync("/api/v1/reports/dashboard"));
        Assert.Equal(1, theirs.GetProperty("totalListings").GetInt64());
        Assert.Equal(0, theirs.GetProperty("totalContracts").GetInt64());

        var all = await WorkflowTestHost.JsonAsync(await host.Admin.GetAsync("/api/v1/reports/dashboard"));
        Assert.Equal(await host.ScalarAsync<long>("SELECT count(*) FROM realestate.listings WHERE NOT is_deleted"), all.GetProperty("totalListings").GetInt64());
        Assert.Equal(3, all.GetProperty("inventory").EnumerateArray().Sum(p => p.GetProperty("available").GetInt64()));

        var listings = await WorkflowTestHost.JsonAsync(await agent.GetAsync("/api/v1/reports/listings?groupBy=day"));
        Assert.Equal(1, Status(listings.GetProperty("byType"), "Rent"));
        Assert.Equal(2, listings.GetProperty("timeline").EnumerateArray().Sum(x => x.GetProperty("count").GetInt64()));

        var yesterday = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(-1);
        var empty = await WorkflowTestHost.JsonAsync(await agent.GetAsync($"/api/v1/reports/contracts?from={yesterday:yyyy-MM-dd}&to={yesterday:yyyy-MM-dd}"));
        Assert.Equal(0, empty.GetProperty("total").GetInt64());

        Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/v1/reports/dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await agent.GetAsync("/api/v1/reports/listings?from=2026-11-30&to=2026-11-01")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await agent.GetAsync("/api/v1/reports/listings?groupBy=year")).StatusCode);
    }

    [WorkflowFact]
    public async Task Exports_run_in_the_background_and_files_stay_private()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (agent, agentId) = await host.AgentAsync();
        var (other, _) = await host.AgentAsync();
        await host.ListingAsync(agentId);

        var created = await agent.PostAsJsonAsync("/api/v1/exports", new { type = "listings", format = "csv", status = "Approved" });
        Assert.Equal(HttpStatusCode.Accepted, created.StatusCode);
        var job = await WorkflowTestHost.JsonAsync(created);
        var id = job.GetProperty("id").GetGuid();
        Assert.Equal("Pending", job.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await agent.GetAsync($"/api/v1/exports/{id}/file")).StatusCode);

        await host.DrainAsync();
        var done = await WorkflowTestHost.JsonAsync(await agent.GetAsync($"/api/v1/exports/{id}"));
        Assert.Equal("Completed", done.GetProperty("status").GetString());
        Assert.Equal(1, done.GetProperty("rowCount").GetInt32());
        var csv = Encoding.UTF8.GetString(await agent.GetByteArrayAsync($"/api/v1/exports/{id}/file"));
        Assert.Contains("Tin kiểm thử", csv);
        Assert.StartsWith("﻿Mã tin,Tiêu đề", csv);

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/v1/exports/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/v1/exports/{id}/file")).StatusCode);
        Assert.Equal(0, (await WorkflowTestHost.JsonAsync(await other.GetAsync("/api/v1/exports"))).GetProperty("totalCount").GetInt32());
        Assert.Equal(1, (await WorkflowTestHost.JsonAsync(await agent.GetAsync("/api/v1/exports"))).GetProperty("totalCount").GetInt32());

        var dashboard = await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync("/api/v1/exports", new { type = "dashboard", format = "pdf" }));
        await host.DrainAsync();
        var pdf = await host.Admin.GetByteArrayAsync($"/api/v1/exports/{dashboard.GetProperty("id").GetGuid()}/file");
        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));

        Assert.Equal(HttpStatusCode.BadRequest, (await agent.PostAsJsonAsync("/api/v1/exports", new { type = "dashboard", format = "xlsx" })).StatusCode);
        for (var i = 0; i < 4; i++)
            await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync("/api/v1/exports", new { type = "contracts", format = "xlsx" }));
        Assert.Equal(HttpStatusCode.Accepted, (await agent.PostAsJsonAsync("/api/v1/exports", new { type = "commissions", format = "xlsx" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await agent.PostAsJsonAsync("/api/v1/exports", new { type = "commissions", format = "xlsx" })).StatusCode);
    }

    [WorkflowFact]
    public async Task Imports_insert_all_rows_or_none_and_report_each_error()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (agent, _) = await host.AgentAsync();
        var projects = ProjectHeader + "imp-01,Dự án nhập 1,1,5,Cầu Giấy,CĐT A\r\nIMP-02,Dự án nhập 2,79,760,Quận 1,CĐT B\r\n";

        var template = await host.Admin.GetAsync("/api/v1/imports/templates/projects?format=xlsx");
        Assert.Equal(HttpStatusCode.OK, template.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", template.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.Forbidden, (await agent.PostAsync("/api/v1/imports/projects", File(projects, "du-an.csv"))).StatusCode);

        var imported = await WorkflowTestHost.JsonAsync(await host.Admin.PostAsync("/api/v1/imports/projects", File(projects, "du-an.csv")));
        Assert.Equal(2, imported.GetProperty("imported").GetInt32());
        Assert.Equal(2, await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.projects WHERE code IN ('IMP-01','IMP-02') AND status = 'Active'"));

        var again = await host.Admin.PostAsync("/api/v1/imports/projects", File(projects + "IMP-03,Dự án 3,48,999,Đà Nẵng,CĐT\r\n", "du-an.csv"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var errors = JsonDocument.Parse(await again.Content.ReadAsStringAsync()).RootElement.GetProperty("errors");
        Assert.Equal([2, 3, 4], errors.EnumerateArray().Select(e => e.GetProperty("row").GetInt32()));
        Assert.Equal("Mã quận/huyện", errors[2].GetProperty("field").GetString());
        Assert.Equal(0, await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.projects WHERE code = 'IMP-03'"));

        var writer = new SpreadsheetWriter();
        var invalid = writer.Write(SpreadsheetFormat.Xlsx, "Căn hộ", PropertyHeaders,
            [["IMP-01", "A101", 70.5m, 10, "Góc", 2, "East"], ["KHONG-CO", "B201", 80m, 5, "Giữa", 3, "North"]]);
        var rejected = await host.Admin.PostAsync("/api/v1/imports/properties", File(invalid, "can-ho.xlsx"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal(0, await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.properties pr JOIN realestate.projects p ON p.id = pr.project_id WHERE p.code = 'IMP-01'"));

        var valid = writer.Write(SpreadsheetFormat.Xlsx, "Căn hộ", PropertyHeaders,
            [["IMP-01", "A101", 70.5m, 10, "Góc", 2, "East"], ["imp-02", "a101", 80m, 5, "Giữa", 3, "northwest"]]);
        var properties = await WorkflowTestHost.JsonAsync(await host.Admin.PostAsync("/api/v1/imports/properties", File(valid, "can-ho.xlsx")));
        Assert.Equal(2, properties.GetProperty("imported").GetInt32());
        Assert.Equal("NorthWest", await host.ScalarAsync<string>("SELECT pr.direction FROM realestate.properties pr JOIN realestate.projects p ON p.id = pr.project_id WHERE p.code = 'IMP-02'"));
        Assert.Equal(HttpStatusCode.BadRequest, (await host.Admin.PostAsync("/api/v1/imports/projects", File(projects, "du-an.txt"))).StatusCode);
    }

    private static long Status(JsonElement rows, string status) =>
        rows.EnumerateArray().Single(x => x.GetProperty("status").GetString() == status).GetProperty("count").GetInt64();

    private static MultipartFormDataContent File(string content, string name) => File(Encoding.UTF8.GetBytes(content), name);

    private static MultipartFormDataContent File(byte[] content, string name)
    {
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return new MultipartFormDataContent { { file, "file", name } };
    }
}
