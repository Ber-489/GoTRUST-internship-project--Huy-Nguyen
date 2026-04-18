namespace EduPay.Application.Features.Teachers.Queries;

public sealed class GetTeacherByIdQuery : IRequest<TeacherDto>
{
    public Guid Id { get; set; }

    public GetTeacherByIdQuery(Guid id)
    {
        Id = id;
    }
}
