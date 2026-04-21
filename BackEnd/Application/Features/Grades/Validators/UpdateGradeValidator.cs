namespace EduPay.Application.Features.Grades.Validators;

public sealed class UpdateGradeValidator : AbstractValidator<UpdateGradeCommand>
{
    private static readonly string[] AllowedStatuses = ["Hoạt động", "Không hoạt động"];

    public UpdateGradeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id không hợp lệ.");

        RuleFor(x => x)
            .Must(x => (x.BranchId.HasValue && x.BranchId.Value != Guid.Empty) || x.SchoolId != Guid.Empty)
            .WithMessage("Vui lòng chọn cơ sở.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên khối là bắt buộc.")
            .MaximumLength(100).WithMessage("Tên khối không được vượt quá 100 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Mô tả không được vượt quá 500 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Status)
            .Must(x => AllowedStatuses.Contains(x))
            .WithMessage("Trạng thái không hợp lệ.");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Vui lòng chọn năm học.");
    }
}
