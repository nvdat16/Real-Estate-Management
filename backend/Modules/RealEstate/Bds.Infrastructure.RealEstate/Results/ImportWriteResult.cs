namespace Bds.Infrastructure.RealEstate.Results;

// Values must match the p_result codes returned by realestate.sp_project_import and sp_property_import.
public enum ImportWriteResult
{
    Success = 0,
    InvalidRows = 1,
    Conflict = 2,
}
