using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Reports.Validators;

public static class ReportValidationExtensions
{
    public static void AddReportRules<T>(this AbstractValidator<T> validator)
        where T : IReportQuery
    {
        validator.RuleFor(x => x.Request)
            .Must(r => ReportRules.IsValidRange(r.From, r.To))
            .OverridePropertyName("From")
            .WithMessage($"Ngày bắt đầu phải trước hoặc bằng ngày kết thúc và khoảng thời gian tối đa {ReportRules.MaxDays} ngày.");

        validator.RuleFor(x => x.Request.GroupBy)
            .Must(g => ReportRules.GroupByUnits.Contains(ReportRules.ResolveGroupBy(g)))
            .When(x => x.Request.GroupBy is not null)
            .OverridePropertyName("GroupBy")
            .WithMessage("Chỉ nhóm theo day, week hoặc month.");
    }
}
