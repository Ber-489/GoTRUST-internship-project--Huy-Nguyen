namespace EduPay.Application.Features.School.Validators;

public class CreateBranchValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchValidator()
    {
        // Tên cơ sở (bắt buộc, max length)
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .MaximumLength(255)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 255));

        RuleFor(x => x.Code)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .Matches(@"^[0-9]{6}$")
                .WithMessage("Mã cơ sở phải gồm đúng 6 chữ số");

        RuleFor(x => x.BranchType)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .MaximumLength(100)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 100));

        RuleFor(x => x.Level)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .MaximumLength(100)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 100));

        RuleFor(x => x.Address)
            .NotEmpty()
                .WithMessage(ValidationMessages.Required)
            .MaximumLength(500)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 500));

        // Số điện thoại (optional nhưng nếu có thì phải đúng format)
        RuleFor(x => x.PhoneNumber)
            .Matches(@"^(0|\+84)[0-9]{9,10}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage(ValidationMessages.InvalidPhone);

        // Email (optional nhưng nếu có thì phải hợp lệ)
        RuleFor(x => x.Email)
            .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage(ValidationMessages.InvalidEmail);

        // Mã số thuế (optional)
        RuleFor(x => x.TaxCode)
            .Matches(@"^[0-9]{10}$")
                .When(x => !string.IsNullOrEmpty(x.TaxCode))
                .WithMessage("Mã số thuế phải gồm đúng 10 chữ số");
    }
}
