namespace EduPay.Application.Features.Grades.Commands;

public sealed record DeleteGradeCommand(Guid Id) : IRequest;
