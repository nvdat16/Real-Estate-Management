using Bds.Service.RealEstate.UseCases.Commissions.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Commissions.Validators;

public sealed class ApproveCommissionValidator : AbstractValidator<ApproveCommissionCommand>
{
    public ApproveCommissionValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
    }
}
