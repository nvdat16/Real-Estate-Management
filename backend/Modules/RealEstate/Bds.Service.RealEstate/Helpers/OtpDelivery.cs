using Bds.BuildingBlocks.Application.Models;

namespace Bds.Service.RealEstate.Helpers;

public sealed record OtpDelivery(EmailMessage Message, DateTime ExpiresAt);
