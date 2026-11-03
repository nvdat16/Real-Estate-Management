using Bds.Service.RealEstate.UseCases.Kyc.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Kyc.Validators;

public sealed class ReviewKycValidator : AbstractValidator<ReviewKycCommand>
{
    public ReviewKycValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
        RuleFor(x => x.Request.Status).Must(s => s is "Approved" or "Rejected" or "Error").WithMessage("Kết quả KYC phải là Approved, Rejected hoặc Error.");
        RuleFor(x => x.Request.Reason).NotEmpty().WithMessage("Trường này không được để trống.").MaximumLength(2000).WithMessage("Vui lòng nhập ghi chú kết quả, tối đa 2.000 ký tự.");
    }
}
