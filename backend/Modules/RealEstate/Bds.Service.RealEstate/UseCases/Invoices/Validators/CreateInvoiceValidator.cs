using Bds.Service.RealEstate.UseCases.Invoices.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Invoices.Validators;

public sealed class CreateInvoiceValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceValidator()
    {
        RuleFor(x => x.Request.Amount).GreaterThan(0).WithMessage("Giá trị phải lớn hơn 0.").LessThanOrEqualTo(100_000_000_000_000m).WithMessage("Giá trị vượt mức tối đa cho phép.").PrecisionScale(18, 0, true).WithMessage("Số tiền phải là số nguyên dương hợp lệ.");
        RuleFor(x => x.Request.Description).NotEmpty().WithMessage("Trường này không được để trống.").MaximumLength(2000).WithMessage("Nội dung hóa đơn bắt buộc, tối đa 2.000 ký tự.");
        RuleFor(x => x.Request.ContractId).NotEmpty().WithMessage("Vui lòng chọn hợp đồng.");
        RuleFor(x => x.Request.Code).Matches("^[A-Za-z0-9_-]{1,50}$").WithMessage("Mã hóa đơn chỉ gồm chữ, số, dấu gạch ngang/gạch dưới, tối đa 50 ký tự.");
    }
}
