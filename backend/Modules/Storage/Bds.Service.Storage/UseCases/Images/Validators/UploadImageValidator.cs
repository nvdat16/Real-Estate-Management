using Bds.Service.Storage.UseCases.Images.Commands;
using FluentValidation;

namespace Bds.Service.Storage.UseCases.Images.Validators;

public sealed class UploadImageValidator : AbstractValidator<UploadImageCommand>
{
    public UploadImageValidator()
    {
        RuleFor(x => x.Length).InclusiveBetween(1, 5 * 1024 * 1024).WithMessage("Ảnh phải có dung lượng từ 1 byte đến 5 MB.");
        RuleFor(x => x.ContentType).Must(x => x is "image/jpeg" or "image/png" or "image/webp")
            .WithMessage("Chỉ hỗ trợ ảnh JPEG, PNG và WebP.");
        RuleFor(x => x.Content).NotNull().WithMessage("Vui lòng chọn ảnh.");
    }
}
