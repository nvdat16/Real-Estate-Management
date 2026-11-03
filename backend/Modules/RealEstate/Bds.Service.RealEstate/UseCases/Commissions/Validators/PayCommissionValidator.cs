using Bds.Service.RealEstate.UseCases.Commissions.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Commissions.Validators;

public sealed class PayCommissionValidator : AbstractValidator<PayCommissionCommand>
{
    public PayCommissionValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
        RuleFor(x => x.Request.Reference).NotEmpty().WithMessage("Trường này không được để trống.").MaximumLength(200).WithMessage("Vui lòng nhập tham chiếu thanh toán, tối đa 200 ký tự.");
    }
}
