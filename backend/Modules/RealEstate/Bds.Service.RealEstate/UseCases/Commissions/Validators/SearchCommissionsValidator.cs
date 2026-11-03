using Bds.Service.RealEstate.UseCases.Commissions.Queries;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Commissions.Validators;

public sealed class SearchCommissionsValidator : AbstractValidator<SearchCommissionsQuery>
{
    public SearchCommissionsValidator()
    {
        RuleFor(x => x.Request.Page).GreaterThan(0).WithMessage("Trang phải lớn hơn 0.");
        RuleFor(x => x.Request.PageSize).InclusiveBetween(1,100).WithMessage("Kích thước trang phải từ 1 đến 100.");
        RuleFor(x => x.Request.Keyword).MaximumLength(200).WithMessage("Từ khóa tối đa 200 ký tự.");
        RuleFor(x => x.Request.Status).MaximumLength(30).WithMessage("Trạng thái không hợp lệ.");
        RuleFor(x => x.Request.SortBy).Must(x => x == null || x is "createdAt" or "status").WithMessage("Chỉ sắp xếp theo createdAt hoặc status.");
    }
}
