namespace Bds.Infrastructure.RealEstate.Results;

public enum WorkflowWriteResult
{
    Success, NotFound, Forbidden, InvalidStatus, Conflict, KycRequired, PropertyUnavailable,
    InvalidOtp, ExpiredOtp, TooManyAttempts, RateLimited, InvalidInput, VersionConflict,
}
