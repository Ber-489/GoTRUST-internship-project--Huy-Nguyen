namespace EduPay.Application.Features.Classes.Validators
{
    /// Validator cho CreateClassCommand
    public class CreateClassValidator : AbstractValidator<CreateClassCommand>
    {
        public CreateClassValidator()
        {
            // Tên lớp
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Tên lớp không được để trống")
                .MaximumLength(100)
                .WithMessage("Tên lớp không vượt quá 100 ký tự");

            // Mã lớp
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Mã lớp không được để trống")
                .MaximumLength(50)
                .WithMessage("Mã lớp không vượt quá 50 ký tự");

            // Khối (Grade)
            RuleFor(x => x.Grade)
                .InclusiveBetween(1, 12)
                .WithMessage("Khối học phải từ 1 đến 12");

            // Cơ sở (BranchId)
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Cơ sở không được để trống");

            RuleFor(x => x.AcademicYearId)
                .NotEmpty()
                .WithMessage("Năm học không được để trống");

            // Giáo viên chủ nhiệm (optional)
            RuleFor(x => x.HomeroomTeacherId)
                .Must(id => !id.HasValue || id.Value != Guid.Empty)
                .When(x => x.HomeroomTeacherId.HasValue)
                .WithMessage("Giáo viên chủ nhiệm không hợp lệ");

            // Mô tả (optional)
            RuleFor(x => x.Description)
                .MaximumLength(500)
                .When(x => !string.IsNullOrEmpty(x.Description))
                .WithMessage("Mô tả không vượt quá 500 ký tự");
        }
    }
}
