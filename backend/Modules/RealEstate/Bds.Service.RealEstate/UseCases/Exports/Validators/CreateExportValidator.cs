using Bds.Service.RealEstate.UseCases.Exports.Commands;
using Bds.Service.RealEstate.UseCases.Reports;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Exports.Validators;

public sealed class CreateExportValidator : AbstractValidator<CreateExportCommand>
{
    public CreateExportValidator()
    {
        RuleFor(x => x.Request.Type)
            .Must(t => ExportRules.Types.Contains(ExportRules.Normalize(t)))
            .OverridePropertyName("Type")
            .WithMessage("Loại dữ liệu xuất phải là listings, contracts, commissions hoặc dashboard.");

        RuleFor(x => x.Request.Format)
            .Must((x, f) => ExportRules.IsValidFormat(ExportRules.Normalize(x.Request.Type), ExportRules.Normalize(f)))
            .When(x => ExportRules.Types.Contains(ExportRules.Normalize(x.Request.Type)))
            .OverridePropertyName("Format")
            .WithMessage("Danh sách xuất được dạng xlsx hoặc csv; dashboard xuất dạng pdf.");

        RuleFor(x => x.Request.Status)
            .Must((x, s) => ExportRules.IsValidStatus(ExportRules.Normalize(x.Request.Type), string.IsNullOrWhiteSpace(s) ? null : s.Trim()))
            .When(x => ExportRules.Types.Contains(ExportRules.Normalize(x.Request.Type)))
            .OverridePropertyName("Status")
            .WithMessage("Trạng thái lọc không hợp lệ với loại dữ liệu đã chọn.");

        RuleFor(x => x.Request)
            .Must(r => ReportRules.IsValidRange(r.From, r.To))
            .OverridePropertyName("From")
            .WithMessage($"Ngày bắt đầu phải trước hoặc bằng ngày kết thúc và khoảng thời gian tối đa {ReportRules.MaxDays} ngày.");
    }
}
