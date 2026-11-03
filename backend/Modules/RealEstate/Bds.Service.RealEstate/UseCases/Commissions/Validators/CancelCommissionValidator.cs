using Bds.Service.RealEstate.UseCases.Commissions.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Commissions.Validators;

public sealed class CancelCommissionValidator : AbstractValidator<CancelCommissionCommand>
{
    public CancelCommissionValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
        RuleFor(x => x.Request.Reason).NotEmpty().WithMessage("Trường này không được để trống.").MaximumLength(2000).WithMessage("Vui lòng nhập lý do, tối đa 2.000 ký tự.");
    }
}
