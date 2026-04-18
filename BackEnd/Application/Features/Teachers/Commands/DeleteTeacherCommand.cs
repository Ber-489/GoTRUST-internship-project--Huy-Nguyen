namespace EduPay.Application.Features.Teachers.Commands;

public sealed record DeleteTeacherCommand(Guid Id) : IRequest;
