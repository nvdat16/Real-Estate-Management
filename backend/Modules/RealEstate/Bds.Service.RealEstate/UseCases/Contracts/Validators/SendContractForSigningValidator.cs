using Bds.Service.RealEstate.UseCases.Contracts.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Contracts.Validators;

public sealed class SendContractForSigningValidator : AbstractValidator<SendContractForSigningCommand>
{
    public SendContractForSigningValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
    }
}
