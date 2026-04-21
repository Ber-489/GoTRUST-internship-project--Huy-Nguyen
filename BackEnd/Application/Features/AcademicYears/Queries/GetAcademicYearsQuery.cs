namespace EduPay.Application.Features.AcademicYears.Queries;

public sealed record GetAcademicYearsQuery(string? Query, Guid? SchoolId = null, Guid? BranchId = null) : IRequest<List<AcademicYearDto>>;
