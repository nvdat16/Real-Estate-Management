using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Service.RealEstate.BackgroundJobs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Hangfire;
using Microsoft.Extensions.Logging;
using Dapper;

[module: Dapper.DapperAot(false)]

namespace Bds.Tests.Integration.Workflows;

public sealed class WorkflowTestHost : WebApplicationFactory<Program>
{
    private readonly string _database = "bds_test_" + Guid.NewGuid().ToString("N");
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "bds-workflow-" + Guid.NewGuid().ToString("N"));
    private readonly string _baseConnection = Environment.GetEnvironmentVariable("BDS_TEST_CONNECTION")!;
    private string _connection = "";
    private readonly RecordingEmailSender _email = new();
    public HttpClient Admin { get; private set; } = null!;
    public string Connection => _connection;
    public bool FailEmail { get => _email.Fail; set => _email.Fail = value; }
    public static readonly byte[] Png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", _connection);
        // Each test owns its database, so it must not read report cache entries written by another test.
        builder.UseSetting("ConnectionStrings:Redis", "");
        builder.UseSetting("Storage:RootPath", Path.Combine(_directory, "files"));
        builder.UseSetting("Storage:KeyPath", Path.Combine(_directory, "keys"));
        builder.UseSetting("Kyc:CallbackKey", "test-only-kyc-callback-key-0123456789");
        builder.UseSetting("Smtp:Host", "localhost");
        builder.UseSetting("Smtp:Port", "1025");
        builder.UseSetting("Smtp:From", "test@bds.local");
        builder.UseSetting("Jwt:SecretKey", "test-only-workflow-jwt-key-01234567890123456789");
        builder.ConfigureLogging(logging => logging.SetMinimumLevel(LogLevel.Error));
        builder.ConfigureServices(services =>
        {
            services.Configure<BackgroundJobServerOptions>(options => { options.Queues = ["workflow-test-unused"]; options.WorkerCount = 1; });
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(_email);
            foreach (var descriptor in services.Where(x => x.ServiceType == typeof(IHostedService) &&
                         x.ImplementationType?.Name.Contains("BackgroundJobServer", StringComparison.Ordinal) == true).ToList())
                services.Remove(descriptor);
        });
    }

    public static async Task<WorkflowTestHost> StartAsync()
    {
        var host = new WorkflowTestHost();
        try
        {
            await using var admin = new NpgsqlConnection(host._baseConnection);
            await admin.OpenAsync();
            await admin.ExecuteAsync($"CREATE DATABASE {host._database}");
            host._connection = new NpgsqlConnectionStringBuilder(host._baseConnection) { Database = host._database, Pooling = false }.ConnectionString;
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root is not null && !File.Exists(Path.Combine(root.FullName, "Bds.Website.sln"))) root = root.Parent;
            if (root is null) throw new InvalidOperationException("Cannot locate solution.");
            var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
            var migration = Path.Combine(root.FullName, "Migrations", "Bds.Migration", "bin", configuration, "net10.0", "Bds.Migration.dll");
            var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Path.GetDirectoryName(migration)! };
            start.ArgumentList.Add(migration);
            start.Environment["ConnectionStrings__Default"] = host._connection;
            start.Environment["Seed__AdminEmail"] = "admin@workflow.local";
            start.Environment["Seed__AdminPassword"] = "Admin@123456";
            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            var logs = await output + await error;
            if (process.ExitCode != 0) throw new InvalidOperationException("Migration failed: " + logs);
            host.Admin = await host.LoginAsync("admin@workflow.local", "Admin@123456");
            return host;
        }
        catch { await host.DisposeAsync(); throw; }
    }

    public async Task<HttpClient> LoginAsync(string email, string password)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        var data = await JsonAsync(response);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", data.GetProperty("accessToken").GetString());
        return client;
    }

    public async Task<(HttpClient Client, Guid Id)> CustomerAsync()
    {
        var email = Guid.NewGuid().ToString("N") + "@customer.local";
        var response = await Admin.PostAsJsonAsync("/api/v1/users", new { email, password = "Customer@123456", fullName = "Khách hàng kiểm thử", phoneNumber = "0912345678", role = "Customer" });
        await JsonAsync(response);
        var client = await LoginAsync(email, "Customer@123456");
        var profile = await JsonAsync(await client.PutAsJsonAsync("/api/v1/customers/me", new { fullName = "Khách hàng kiểm thử", phoneNumber = "0912345678", address = "Hà Nội" }));
        return (client, profile.GetProperty("id").GetGuid());
    }

    public async Task<(HttpClient Client, Guid Id)> AgentAsync()
    {
        var email = Guid.NewGuid().ToString("N") + "@agent.local";
        await JsonAsync(await Admin.PostAsJsonAsync("/api/v1/users", new { email, password = "Agent@123456", fullName = "Môi giới kiểm thử", phoneNumber = "0912345678", role = "Agent" }));
        var client = await LoginAsync(email, "Agent@123456");
        var profile = await JsonAsync(await client.PutAsJsonAsync("/api/v1/agents/me", new { fullName = "Môi giới kiểm thử", phoneNumber = "0912345678", licenseNumber = "DEMO-" + Guid.NewGuid().ToString("N")[..12] }));
        return (client, profile.GetProperty("id").GetGuid());
    }

    public async Task<(Guid ListingId, Guid PropertyId)> ListingAsync(Guid agentId, string type = "Sale")
    {
        await using var connection = new NpgsqlConnection(_connection);
        var location = await connection.QuerySingleAsync<(Guid Id, Guid ProvinceId)>("SELECT id,province_id FROM realestate.districts LIMIT 1");
        var project = Guid.NewGuid(); var property = Guid.NewGuid(); var listing = Guid.NewGuid();
        await connection.ExecuteAsync("""
            INSERT INTO realestate.projects(id,code,name,province_id,district_id,address_line,developer,status,is_deleted,created_at)
            VALUES(@project,@code,'Dự án kiểm thử',@province,@district,'Hà Nội','Đơn vị demo','Active',false,now());
            INSERT INTO realestate.properties(id,project_id,code,area,floor,position,bedrooms,direction,status,is_deleted,created_at)
            VALUES(@property,@project,'A101',75,1,'A',2,'East','Available',false,now());
            INSERT INTO realestate.listings(id,property_id,agent_id,type,price,title,description,image_urls,status,is_deleted,created_at)
            VALUES(@listing,@property,@agentId,@type,1000000000,'Tin kiểm thử','Mô tả',ARRAY[]::text[],'Approved',false,now());
            """, new { project, property, listing, agentId, type, code = project.ToString("N"), province = location.ProvinceId, district = location.Id });
        return (listing,property);
    }

    public async Task<JsonElement> SubmitKycAsync(HttpClient customer, string number = "012345678123")
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(number), "identityNumber");
        var file = new ByteArrayContent(Png);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(file,"document","identity.png");
        return await JsonAsync(await customer.PostAsync("/api/v1/kyc", content));
    }

    public async Task DrainAsync()
    {
        for (var loop = 0; loop < 5; loop++)
        {
            using var scope = Services.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IWorkflowDocumentRepository>();
            foreach (var job in await repository.PendingAsync(default))
                if (await repository.ClaimAsync(job.Id,default))
                    await scope.ServiceProvider.GetRequiredService<ProcessWorkflowJob>().ExecuteAsync(job.Id,default);
        }
    }

    public async Task<string> OtpAsync(HttpClient signer, Guid id, int version)
    {
        await JsonAsync(await signer.PostAsJsonAsync($"/api/v1/contracts/{id}/otp", new { version }));
        await DrainAsync();
        return Regex.Match(_email.Messages.Last(x => x.Subject.Contains("OTP", StringComparison.Ordinal)).HtmlBody, @"<strong>([0-9]{6})</strong>").Groups[1].Value;
    }

    public async Task<JsonElement> ContractAsync(HttpClient creator, Guid listingId, Guid customerId, bool rent = false)
    {
        return await JsonAsync(await creator.PostAsJsonAsync("/api/v1/contracts", new
        {
            listingId,customerId,price = rent ? 10000000 : 1000000000, terms = "Bàn giao theo thỏa thuận. Các bên xác nhận nội dung trước khi ký.",
            commissionRate = 2.5m, months = rent ? (int?)12 : null, startDate = rent ? (DateTime?)DateTime.UtcNow.Date.AddDays(1) : null,
        }));
    }

    public static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"HTTP {(int)response.StatusCode}: {body}");
        return JsonDocument.Parse(body).RootElement.Clone();
    }

    public async Task ExecuteAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(_connection);
        await connection.ExecuteAsync(sql);
    }

    public async Task<T> ScalarAsync<T>(string sql)
    {
        await using var connection = new NpgsqlConnection(_connection);
        return (await connection.ExecuteScalarAsync<T>(sql))!;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        NpgsqlConnection.ClearAllPools();
        await using var connection = new NpgsqlConnection(_baseConnection);
        await connection.OpenAsync();
        await connection.ExecuteAsync($"DROP DATABASE IF EXISTS {_database} WITH (FORCE)");
        if (Directory.Exists(_directory)) Directory.Delete(_directory,true);
    }

    private sealed class RecordingEmailSender : IEmailSender
    {
        public ConcurrentQueue<EmailMessage> Messages { get; } = new();
        public bool Fail { get; set; }
        public Task SendAsync(EmailMessage message, CancellationToken ct)
        {
            if (Fail) throw new InvalidOperationException("Simulated SMTP failure");
            Messages.Enqueue(message);
            return Task.CompletedTask;
        }
    }
}
