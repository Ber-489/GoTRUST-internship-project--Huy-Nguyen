namespace EduPay.Application.Features.Students.Validators
{
    /// Validator for DeleteBulkStudentCommand
    public class DeleteBulkStudentValidator : AbstractValidator<DeleteBulkStudentCommand>
    {
        public DeleteBulkStudentValidator()
        {
            // Validate danh sách ID không được null hoặc rỗng
            RuleFor(x => x.StudentIds)
                .NotNull()
                .WithMessage(ValidationMessages.Required)
                .NotEmpty()
                .WithMessage("Danh sách học sinh cần xóa không được để trống");

            // Validate từng ID trong danh sách phải hợp lệ
            RuleForEach(x => x.StudentIds)
                .Must(id => id != Guid.Empty)
                .WithMessage(ValidationMessages.InvalidId);
        }
    }
}