using Bds.Service.RealEstate.UseCases.Invoices.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Invoices.Validators;

public sealed class UpdateInvoiceValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
        RuleFor(x => x.Request.Amount).GreaterThan(0).WithMessage("Giá trị phải lớn hơn 0.").LessThanOrEqualTo(100_000_000_000_000m).WithMessage("Giá trị vượt mức tối đa cho phép.").PrecisionScale(18, 0, true).WithMessage("Số tiền phải là số nguyên dương hợp lệ.");
        RuleFor(x => x.Request.Description).NotEmpty().WithMessage("Trường này không được để trống.").MaximumLength(2000).WithMessage("Nội dung hóa đơn bắt buộc, tối đa 2.000 ký tự.");
    }
}
