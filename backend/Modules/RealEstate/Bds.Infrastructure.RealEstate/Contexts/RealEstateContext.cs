using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bds.Infrastructure.RealEstate.Contexts;

public sealed class RealEstateContext(DbContextOptions<RealEstateContext> options) : DbContext(options)
{
    public const string Schema = "realestate";

    public DbSet<Province> Provinces => Set<Province>();

    public DbSet<District> Districts => Set<District>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Property> Properties => Set<Property>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Agent> Agents => Set<Agent>();

    public DbSet<Listing> Listings => Set<Listing>();

    public DbSet<KycVerification> KycVerifications => Set<KycVerification>();

    public DbSet<Contract> Contracts => Set<Contract>();

    public DbSet<ContractSignature> ContractSignatures => Set<ContractSignature>();

    public DbSet<ContractOtp> ContractOtps => Set<ContractOtp>();

    public DbSet<Commission> Commissions => Set<Commission>();

    public DbSet<Invoice> Invoices => Set<Invoice>();

    public DbSet<WorkflowJob> WorkflowJobs => Set<WorkflowJob>();

    public DbSet<ExportJob> ExportJobs => Set<ExportJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RealEstateContext).Assembly);
    }
}
