using Bds.Service.RealEstate.UseCases.Invoices.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Invoices.Validators;

public sealed class IssueInvoiceValidator : AbstractValidator<IssueInvoiceCommand>
{
    public IssueInvoiceValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Mã bản ghi không hợp lệ.");
        RuleFor(x => x.Request.Version).GreaterThan(0).WithMessage("Phiên bản phải lớn hơn 0.");
    }
}
