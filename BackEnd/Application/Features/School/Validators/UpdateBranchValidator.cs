namespace EduPay.Application.Features.School.Validators
{
    public class UpdateBranchValidator : AbstractValidator<UpdateBranchCommand>
    {
        public UpdateBranchValidator()
        {
            // Id bắt buộc
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required);

            // Tên cơ sở
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .MaximumLength(200)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 200));

            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .Matches(@"^[0-9]{6}$")
                .WithMessage("Mã cơ sở phải gồm đúng 6 chữ số");

            // Loại hình
            RuleFor(x => x.BranchType)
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
                .MaximumLength(300)
                .WithMessage(string.Format(ValidationMessages.MaxLength, 300));

            // Số điện thoại
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .Matches(@"^(0|\+84)[0-9]{9,10}$")
                .WithMessage(ValidationMessages.InvalidPhone);

            // Email
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .EmailAddress()
                .WithMessage(ValidationMessages.InvalidEmail);

            // Mã số thuế (optional nhưng nếu có thì validate)
            RuleFor(x => x.TaxCode)
                .Matches(@"^[0-9]{10}$")
                .WithMessage("Mã số thuế phải gồm đúng 10 chữ số")
                .When(x => !string.IsNullOrEmpty(x.TaxCode));
        }
    }
}
