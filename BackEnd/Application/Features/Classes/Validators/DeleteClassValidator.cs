namespace EduPay.Application.Features.Classes.Validators;

/// Validator cho DeleteClassCommand
public class DeleteClassValidator : AbstractValidator<DeleteClassCommand>
{
    public DeleteClassValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required);
    }
}