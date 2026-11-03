using Bds.Service.RealEstate.UseCases.Contracts.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Contracts.Validators;

public sealed class CreateContractValidator : AbstractValidator<CreateContractCommand>
{
    public CreateContractValidator()
    {
        RuleFor(x => x.Request.Price).GreaterThan(0).WithMessage("Giá trị phải lớn hơn 0.").LessThanOrEqualTo(100_000_000_000_000m).WithMessage("Giá trị vượt mức tối đa cho phép.").PrecisionScale(18, 0, true).WithMessage("Giá phải là số nguyên dương, tối đa 100.000 tỷ đồng.");
        RuleFor(x => x.Request.CommissionRate).InclusiveBetween(0, 100).WithMessage("Tỷ lệ phải từ 0 đến 100.").PrecisionScale(5, 2, true).WithMessage("Tỷ lệ hoa hồng phải từ 0 đến 100, tối đa 2 chữ số thập phân.");
        RuleFor(x => x.Request.Terms).NotEmpty().WithMessage("Trường này không được để trống.").MaximumLength(20000).WithMessage("Điều khoản phải có nội dung, tối đa 20.000 ký tự.");
        RuleFor(x => x.Request.Months).InclusiveBetween(1, 600).When(x => x.Request.Months.HasValue).WithMessage("Số tháng thuê phải từ 1 đến 600.");
        RuleFor(x => x.Request.StartDate).Must(x => x is null || x.Value.Kind == DateTimeKind.Utc).WithMessage("Ngày bắt đầu phải theo múi giờ UTC.");
        RuleFor(x => x.Request.ListingId).NotEmpty().WithMessage("Vui lòng chọn tin đăng.");
        RuleFor(x => x.Request.CustomerId).NotEmpty().WithMessage("Vui lòng chọn khách hàng.");
    }
}
