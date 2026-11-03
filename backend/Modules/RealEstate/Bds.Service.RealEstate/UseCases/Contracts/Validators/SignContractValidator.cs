using Bds.Service.RealEstate.UseCases.Contracts.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Contracts.Validators;

public sealed class SignContractValidator : AbstractValidator<SignContractCommand>
{
    public SignContractValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
        RuleFor(x => x.Request.Otp).Matches("^[0-9]{6}$").WithMessage("OTP phải gồm 6 chữ số.");
    }
}
