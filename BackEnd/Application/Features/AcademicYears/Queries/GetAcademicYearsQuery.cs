namespace EduPay.Application.Features.AcademicYears.Queries;

public sealed record GetAcademicYearsQuery(string? Query, Guid? SchoolId = null) : IRequest<List<AcademicYearDto>>;
