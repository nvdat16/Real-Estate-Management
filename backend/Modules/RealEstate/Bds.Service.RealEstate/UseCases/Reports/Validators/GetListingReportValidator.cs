using Bds.Service.RealEstate.UseCases.Reports.Queries;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Reports.Validators;

public sealed class GetListingReportValidator : AbstractValidator<GetListingReportQuery>
{
    public GetListingReportValidator()
    {
        this.AddReportRules();
    }
}
