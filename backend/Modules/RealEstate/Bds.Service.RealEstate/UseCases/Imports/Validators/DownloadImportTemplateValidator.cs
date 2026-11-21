using Bds.Service.RealEstate.UseCases.Imports.Queries;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Imports.Validators;

public sealed class DownloadImportTemplateValidator : AbstractValidator<DownloadImportTemplateQuery>
{
    public DownloadImportTemplateValidator()
    {
        RuleFor(x => x.Kind).Must(k => ImportRules.Kinds.Contains(k)).WithMessage("Mẫu nhập phải là projects hoặc properties.");
        RuleFor(x => x.Format).Must(f => f is "xlsx" or "csv").WithMessage("Định dạng mẫu phải là xlsx hoặc csv.");
    }
}
