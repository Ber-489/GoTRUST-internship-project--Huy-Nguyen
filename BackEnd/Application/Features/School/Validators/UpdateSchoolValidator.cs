namespace EduPay.Application.Features.School.Validators
{
    /// Validator cho UpdateSchoolCommand
    public class UpdateSchoolValidator : AbstractValidator<UpdateSchoolCommand>
    {
        public UpdateSchoolValidator()
        {
            // Tên trường
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .MaximumLength(255)
                .WithMessage("Tên trường không được vượt quá 255 ký tự");

            // Mã trường
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .Matches(@"^[0-9]{6}$")
                .WithMessage("Mã trường phải gồm đúng 6 chữ số");

            // Loại hình
            RuleFor(x => x.SchoolType)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required);

            // Cấp học
            RuleFor(x => x.Level)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required);

            // Địa chỉ
            RuleFor(x => x.Address)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .MaximumLength(500)
                .WithMessage("Địa chỉ không được vượt quá 500 ký tự");

            // Số điện thoại
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .Matches(@"^(0|\+84)[0-9]{9}$")
                .WithMessage("Số điện thoại không hợp lệ");

            // Email
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .EmailAddress()
                .WithMessage("Email không hợp lệ");

            // Mã số thuế (optional)
            RuleFor(x => x.TaxCode)
                .Matches(@"^[0-9]{10}$")
                .WithMessage("Mã số thuế phải gồm đúng 10 chữ số")
                .When(x => !string.IsNullOrEmpty(x.TaxCode));

            // Website (optional)
            RuleFor(x => x.Website)
                .MaximumLength(255)
                .WithMessage("Website không được vượt quá 255 ký tự")
                .When(x => !string.IsNullOrEmpty(x.Website));

            // Hiệu trưởng
            RuleFor(x => x.PrincipalName)
                .MaximumLength(255)
                .WithMessage("Tên hiệu trưởng không được vượt quá 255 ký tự")
                .When(x => !string.IsNullOrEmpty(x.PrincipalName));
        }
    }
}
