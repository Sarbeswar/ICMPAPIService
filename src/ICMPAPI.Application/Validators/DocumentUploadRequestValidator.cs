using FluentValidation;
using ICMPAPI.Application.DTOs;

namespace ICMPAPI.Application.Validators;

public sealed class DocumentUploadRequestValidator : AbstractValidator<DocumentUploadRequest>
{
    private const long MaxFileSizeBytes = 20 * 1024 * 1024;

    public DocumentUploadRequestValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required.");

        RuleFor(x => x.File.Length)
            .GreaterThan(0)
            .WithMessage("File cannot be empty.")
            .LessThanOrEqualTo(MaxFileSizeBytes)
            .WithMessage("File size must be <= 20MB.");

        RuleFor(x => x.File.FileName)
            .NotEmpty()
            .WithMessage("File name is required.");
    }
}
