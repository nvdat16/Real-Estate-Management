namespace Bds.BuildingBlocks.Application.Models;

public sealed record WorkflowActor(Guid UserId, string Email, bool IsAdmin);
