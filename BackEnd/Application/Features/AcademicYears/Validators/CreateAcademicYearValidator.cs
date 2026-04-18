namespace EduPay.Application.Features.AcademicYears.Validators;

public sealed class CreateAcademicYearValidator : AbstractValidator<CreateAcademicYearCommand>
{
    public CreateAcademicYearValidator()
    {
        RuleFor(x => x.SchoolId).NotEmpty().WithMessage("Vui lòng chọn trường.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.StartDate).LessThan(x => x.EndDate)
            .WithMessage("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
    }
}
