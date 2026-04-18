namespace EduPay.Application.Features.AcademicYears.Commands;

public sealed record DeleteAcademicYearCommand(Guid Id) : IRequest;
