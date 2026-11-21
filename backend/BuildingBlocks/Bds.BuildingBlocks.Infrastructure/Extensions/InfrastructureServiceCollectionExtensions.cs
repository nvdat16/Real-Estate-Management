using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Infrastructure.BackgroundJobs;
using Bds.BuildingBlocks.Infrastructure.Caching;
using Bds.BuildingBlocks.Infrastructure.Email;
using Bds.BuildingBlocks.Infrastructure.Storage;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MimeKit;
using StackExchange.Redis;
using Bds.BuildingBlocks.Infrastructure.Documents;
using Bds.BuildingBlocks.Infrastructure.Security;

namespace Bds.BuildingBlocks.Infrastructure.Extensions;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<StorageOptions>().Bind(configuration.GetSection("Storage"))
            .Validate(o => !string.IsNullOrWhiteSpace(o.RootPath) && !string.IsNullOrWhiteSpace(o.KeyPath), "Storage paths are required.")
            .ValidateOnStart();
        services.AddOptions<SmtpOptions>().Bind(configuration.GetSection("Smtp"))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Host) && o.Port is > 0 and <= 65535 && MailboxAddress.TryParse(o.From, out _), "SMTP configuration is invalid.")
            .ValidateOnStart();
        services.AddDataProtection().SetApplicationName("Bds.Website")
            .PersistKeysToFileSystem(new DirectoryInfo(Path.GetFullPath(configuration["Storage:KeyPath"] ?? "App_Data/keys")));
        services.AddScoped<IPdfRenderer, PdfRenderer>();
        services.AddSingleton<ISpreadsheetWriter, SpreadsheetWriter>();
        services.AddSingleton<ISpreadsheetReader, SpreadsheetReader>();
        var redis = configuration.GetConnectionString("Redis");
        if (string.IsNullOrWhiteSpace(redis))
            services.AddDistributedMemoryCache();
        else
            services.AddStackExchangeRedisCache(options =>
            {
                options.ConfigurationOptions = ConfigurationOptions.Parse(redis);
                // Keep serving requests from the database while Redis is unreachable.
                options.ConfigurationOptions.AbortOnConnectFail = false;
                options.ConfigurationOptions.ConnectTimeout = 2000;
                options.InstanceName = "bds:";
            });
        services.AddSingleton<ICacheService, DistributedCacheService>();
        services.AddScoped<ISecretProtector, SecretProtector>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IEmailQueue, HangfireEmailQueue>();
        services.AddScoped<EmailJob>();
        var connection = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is required.");
        services.AddHangfire(config => config.UseSimpleAssemblyNameTypeSerializer().UseRecommendedSerializerSettings()
            .UseFilter(new AutomaticRetryAttribute { Attempts = 3 })
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connection),
                new PostgreSqlStorageOptions { SchemaName = "hangfire", PrepareSchemaIfNecessary = false }));
        services.AddHangfireServer();
        return services;
    }
}
