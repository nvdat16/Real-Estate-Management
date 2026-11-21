using Bds.Service.RealEstate.UseCases.Imports.Commands;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Imports.Validators;

public sealed class ImportPropertiesValidator : AbstractValidator<ImportPropertiesCommand>
{
    public ImportPropertiesValidator()
    {
        RuleFor(x => x.Length).InclusiveBetween(1, ImportRules.MaxFileBytes).OverridePropertyName("File")
            .WithMessage("Tệp nhập phải từ 1 byte đến 5 MB.");
        RuleFor(x => x.FileName).Must(f => ImportRules.FormatOf(Path.GetExtension(f)) is not null).OverridePropertyName("File")
            .WithMessage("Chỉ hỗ trợ tệp .xlsx hoặc .csv.");
    }
}
