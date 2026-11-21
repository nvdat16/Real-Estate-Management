namespace Bds.Service.RealEstate.UseCases.Exports;

public sealed record ExportFilters(DateOnly From, DateOnly To, string? Status);
