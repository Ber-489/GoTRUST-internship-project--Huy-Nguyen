namespace EduPay.Application.Features.AcademicYears.Validators;

public sealed class UpdateAcademicYearValidator : AbstractValidator<UpdateAcademicYearCommand>
{
    public UpdateAcademicYearValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.SchoolId).NotEmpty().WithMessage("Vui lòng chọn trường.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.StartDate).LessThan(x => x.EndDate)
            .WithMessage("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
    }
}
