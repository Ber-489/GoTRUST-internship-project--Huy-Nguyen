namespace EduPay.Application.Features.School.Validators
{
    /// Validator cho command xoá cơ sở (Branch)
    public class DeleteBranchValidator : AbstractValidator<DeleteBranchCommand>
    {
        public DeleteBranchValidator()
        {
            // Validate Id
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(ValidationMessages.Required)
                .NotEqual(Guid.Empty)
                .WithMessage(ValidationMessages.InvalidId);
        }
    }
}