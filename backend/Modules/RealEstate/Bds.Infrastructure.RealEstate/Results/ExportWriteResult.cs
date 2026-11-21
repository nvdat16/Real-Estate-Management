namespace Bds.Infrastructure.RealEstate.Results;

// Values must match the p_result codes returned by realestate.sp_export_create.
public enum ExportWriteResult
{
    Success = 0,
    TooManyPending = 1,
}
