using Bds.BuildingBlocks.Application.Models;
using Bds.Service.RealEstate.UseCases.Exports.Queries;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Exports.Validators;

public sealed class SearchExportsValidator : AbstractValidator<SearchExportsQuery>
{
    public SearchExportsValidator()
    {
        RuleFor(x => x.Request.Page).GreaterThan(0).OverridePropertyName("Page").WithMessage("Trang phải lớn hơn 0.");
        RuleFor(x => x.Request.PageSize).InclusiveBetween(1, PageOptions.MaxPageSize).OverridePropertyName("PageSize")
            .WithMessage($"Số dòng mỗi trang phải từ 1 đến {PageOptions.MaxPageSize}.");
        RuleFor(x => x.Request.SortBy).Null().OverridePropertyName("SortBy")
            .WithMessage("Danh sách yêu cầu xuất luôn sắp xếp theo thời gian tạo, mới nhất trước.");
        RuleFor(x => x.Request.Type).Must(t => ExportRules.Types.Contains(ExportRules.Normalize(t)))
            .When(x => !string.IsNullOrWhiteSpace(x.Request.Type)).OverridePropertyName("Type")
            .WithMessage("Loại dữ liệu xuất phải là listings, contracts, commissions hoặc dashboard.");
    }
}
