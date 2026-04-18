namespace EduPay.Application.Features.Students.Validators
{
    /// Validator cho Update Student
    public class UpdateStudentValidator : AbstractValidator<UpdateStudentCommand>
    {
        public UpdateStudentValidator()
        {
            // Id bắt buộc
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required);

            // Mã học sinh bắt buộc
            RuleFor(x => x.StudentCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .MaximumLength(50)
                .WithMessage("Mã học sinh không được vượt quá 50 ký tự");

            // Họ tên bắt buộc
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .MaximumLength(150)
                .WithMessage("Họ và tên không được vượt quá 150 ký tự");

            // Email (optional nhưng nếu có phải đúng format)
            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage("Email không hợp lệ");

            // Số điện thoại (optional nhưng nếu có phải hợp lệ)
            RuleFor(x => x.PhoneNumber)
                .Matches(@"^(0|\+84)[0-9]{9}$")
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
                .WithMessage("Số điện thoại không hợp lệ");

            RuleFor(x => x.ParentPhone)
                .Matches(@"^(0|\+84)[0-9]{9}$")
                .When(x => !string.IsNullOrWhiteSpace(x.ParentPhone))
                .WithMessage("Số điện thoại phụ huynh không hợp lệ");

            // Giới tính bắt buộc
            RuleFor(x => x.Gender)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required);

            // Ngày sinh bắt buộc và phải hợp lệ
            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .LessThan(DateTime.UtcNow)
                .WithMessage("Ngày sinh phải nhỏ hơn ngày hiện tại");

            // ClassId bắt buộc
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
}
