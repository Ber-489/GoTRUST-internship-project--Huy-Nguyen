namespace EduPay.Application.Features.AcademicYears.Validators;

public sealed class UpdateAcademicYearValidator : AbstractValidator<UpdateAcademicYearCommand>
{
    public UpdateAcademicYearValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x)
            .Must(x => (x.BranchId.HasValue && x.BranchId.Value != Guid.Empty) || x.SchoolId != Guid.Empty)
            .WithMessage("Vui lòng chọn cơ sở.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Name)
            .Must(n => Regex.IsMatch(AcademicYearNameNormalizer.Normalize(n ?? string.Empty), @"^\d{4}-\d{4}$"))
            .WithMessage("Tên năm học cần dạng YYYY-YYYY (ví dụ 2024-2025).");
        RuleFor(x => x.StartDate).LessThan(x => x.EndDate)
            .WithMessage("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
    }
}
