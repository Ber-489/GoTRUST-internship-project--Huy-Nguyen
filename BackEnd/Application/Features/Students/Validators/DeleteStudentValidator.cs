namespace EduPay.Application.Features.Students.Validators
{
    /// Validator for DeleteStudentCommand
    public class DeleteStudentValidator : AbstractValidator<DeleteStudentCommand>
    {
        public DeleteStudentValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .NotEqual(Guid.Empty)
                .WithMessage(ValidationMessages.InvalidId);
        }
    }
}