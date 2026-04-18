namespace EduPay.Application.Features.Classes.Validators;

/// Validator cho UpdateClassCommand
public class UpdateClassValidator : AbstractValidator<UpdateClassCommand>
{
    public UpdateClassValidator()
    {
        // Id bắt buộc
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required)
            .MaximumLength(100)
            .WithMessage(string.Format(ValidationMessages.MaxLength, 100));

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required)
            .MaximumLength(50)
            .WithMessage(string.Format(ValidationMessages.MaxLength, 50));

        RuleFor(x => x.Grade)
            .InclusiveBetween(1, 12)
            .WithMessage("Khối phải từ 1 đến 12");

        RuleFor(x => x.BranchId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.HomeroomTeacherId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .When(x => x.HomeroomTeacherId.HasValue)
            .WithMessage("Giáo viên chủ nhiệm không hợp lệ");
    }
}
