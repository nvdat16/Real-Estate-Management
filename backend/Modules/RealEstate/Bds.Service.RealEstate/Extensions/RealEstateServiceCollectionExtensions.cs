using Bds.BuildingBlocks.Infrastructure.Extensions;
using Bds.Infrastructure.RealEstate.Contexts;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.Repositories;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.Services;
using FluentValidation;
using Bds.Service.RealEstate.BackgroundJobs;
using Bds.Service.RealEstate.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bds.Service.RealEstate.Extensions;

public static class RealEstateServiceCollectionExtensions
{
    public static IServiceCollection AddRealEstateService(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DbContextServiceCollectionExtensions.ConnectionStringName)
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        services.AddSingleton<IRealEstateConnectionFactory>(_ => new RealEstateConnectionFactory(connectionString));
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAgentService, AgentService>();
        services.AddScoped<IListingService, ListingService>();

        services.AddScoped<IKycRepository, KycRepository>();
        services.AddScoped<IKycService, KycService>();
        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<IContractService, ContractService>();
        services.AddScoped<ICommissionRepository, CommissionRepository>();
        services.AddScoped<ICommissionService, CommissionService>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IWorkflowDocumentRepository, WorkflowDocumentRepository>();
        services.AddScoped<WorkflowDocuments>();
        services.AddScoped<IKycProvider, DemoKycProvider>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IExportRepository, ExportRepository>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IImportRepository, ImportRepository>();
        services.AddScoped<IImportService, ImportService>();
        services.AddScoped<DispatchPendingJobsJob>();
        services.AddScoped<ProcessWorkflowJob>();
        var assembly = typeof(RealEstateServiceCollectionExtensions).Assembly;
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
