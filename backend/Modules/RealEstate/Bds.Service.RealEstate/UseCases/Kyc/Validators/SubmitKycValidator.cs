using Bds.Service.RealEstate.UseCases.Kyc.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Kyc.Validators;

public sealed class SubmitKycValidator : AbstractValidator<SubmitKycCommand>
{
    public SubmitKycValidator()
    {
        RuleFor(x => x.IdentityNumber).Matches("^[0-9]{9,12}$").WithMessage("Số định danh phải gồm 9 đến 12 chữ số.");
        RuleFor(x => x.Length).InclusiveBetween(1, 5 * 1024 * 1024).WithMessage("Tài liệu KYC phải từ 1 byte đến 5 MB.");
        RuleFor(x => x.ContentType).Must(x => x is "image/jpeg" or "image/png" or "application/pdf").WithMessage("Tài liệu phải là JPEG, PNG hoặc PDF.");
    }
}
