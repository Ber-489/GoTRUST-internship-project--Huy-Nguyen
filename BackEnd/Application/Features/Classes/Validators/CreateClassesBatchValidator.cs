namespace EduPay.Application.Features.Classes.Validators;

public sealed class CreateClassesBatchValidator : AbstractValidator<CreateClassesBatchCommand>
{
    public CreateClassesBatchValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty()
            .WithMessage("Năm học không được để trống");

        RuleFor(x => x.GradeId)
            .NotEmpty()
            .WithMessage("Khối lớp không được để trống");

        RuleFor(x => x.BranchId)
            .NotEmpty()
            .WithMessage("Cơ sở không được để trống");

        RuleFor(x => x.StartLetter)
            .Must(char.IsLetter)
            .WithMessage("Chữ cái bắt đầu không hợp lệ");

        RuleFor(x => x.EndLetter)
            .Must(char.IsLetter)
            .WithMessage("Chữ cái kết thúc không hợp lệ");

        RuleFor(x => x)
            .Must(x => char.ToUpperInvariant(x.StartLetter) <= char.ToUpperInvariant(x.EndLetter))
            .WithMessage("Khoảng chữ cái không hợp lệ");

        RuleFor(x => x.StartNumber)
            .InclusiveBetween(1, 50)
            .WithMessage("Số bắt đầu phải từ 1 đến 50");

        RuleFor(x => x.EndNumber)
            .InclusiveBetween(1, 50)
            .WithMessage("Số kết thúc phải từ 1 đến 50");

        RuleFor(x => x)
            .Must(x => x.StartNumber <= x.EndNumber)
            .WithMessage("Khoảng số thứ tự không hợp lệ");
    }
}
