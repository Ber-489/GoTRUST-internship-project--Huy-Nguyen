namespace EduPay.Application.Features.Teachers.Validators;

public sealed class UpdateTeacherValidator : AbstractValidator<UpdateTeacherCommand>
{
    private static readonly string[] AllowedStatuses = ["Đang làm việc", "Tạm dừng", "Đã nghỉ"];

    public UpdateTeacherValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id không hợp lệ.");

        RuleFor(x => x.TeacherCode)
            .NotEmpty().WithMessage("Vui lòng nhập mã giáo viên.")
            .MaximumLength(50).WithMessage("Mã giáo viên không được vượt quá 50 ký tự.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Vui lòng nhập họ tên giáo viên.")
            .MaximumLength(255).WithMessage("Họ tên giáo viên không được vượt quá 255 ký tự.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Vui lòng nhập email giáo viên.")
            .EmailAddress().WithMessage("Email giáo viên không hợp lệ.");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(0\d{9}|(\+84)\d{9})$")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
            .WithMessage("Số điện thoại không hợp lệ.");

        RuleFor(x => x.Status)
            .Must(x => AllowedStatuses.Contains(x))
            .WithMessage("Trạng thái không hợp lệ.");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Vui lòng chọn năm học.");
    }
}
