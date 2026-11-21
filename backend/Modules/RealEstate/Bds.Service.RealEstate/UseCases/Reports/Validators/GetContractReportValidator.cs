using Bds.Service.RealEstate.UseCases.Reports.Queries;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Reports.Validators;

public sealed class GetContractReportValidator : AbstractValidator<GetContractReportQuery>
{
    public GetContractReportValidator()
    {
        this.AddReportRules();
    }
}
