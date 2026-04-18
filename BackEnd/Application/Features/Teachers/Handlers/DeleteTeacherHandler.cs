namespace EduPay.Application.Features.Teachers.Handlers;

public sealed class DeleteTeacherHandler : IRequestHandler<DeleteTeacherCommand>
{
    private readonly IAppDbContext _db;

    public DeleteTeacherHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteTeacherCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.Teachers.FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Không tìm thấy giáo viên.");
        }

        _db.Teachers.Remove(entity);

        await _db.SaveChangesAsync(cancellationToken);
    }
}
