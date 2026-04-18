namespace EduPay.Application.Features.Students.Validators;

/// Validator cho CreateStudentCommand
/// Dùng FluentValidation để validate dữ liệu đầu vào khi tạo học sinh
public class CreateStudentValidator : AbstractValidator<CreateStudentCommand>
{
    public CreateStudentValidator()
    {
        RuleFor(x => x.StudentCode)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .MaximumLength(50)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 50));

        RuleFor(x => x.FullName)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .MaximumLength(255)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 255));

        RuleFor(x => x.Email)
            .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage(ValidationMessages.InvalidEmail)
            .MaximumLength(255)
                .When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage(string.Format(ValidationMessages.MaxLength, 255));

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(0|\+84)[0-9]{9}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage(ValidationMessages.InvalidPhone);

        RuleFor(x => x.ParentPhone)
            .Matches(@"^(0|\+84)[0-9]{9}$")
                .When(x => !string.IsNullOrEmpty(x.ParentPhone))
                .WithMessage("Số điện thoại phụ huynh không hợp lệ");

        RuleFor(x => x.Gender)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
                .WithMessage(ValidationMessages.StudentDobRequired)
            .LessThan(DateTime.Now)
                .WithMessage("Ngày sinh phải nhỏ hơn ngày hiện tại");

        RuleFor(x => x.ClassId)
            .NotEmpty()
                .WithMessage(ValidationMessages.StudentClassRequired);

        RuleFor(x => x.StudentType)
            .Must(t =>
                string.IsNullOrWhiteSpace(t) ||
                t is "Bán trú" or "Nội trú" or "Ngoại trú")
            .WithMessage("Loại học sinh phải là Bán trú, Nội trú hoặc Ngoại trú");
    }
}
