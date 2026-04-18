namespace EduPay.Application.Features.Grades.Handlers;

public sealed class DeleteGradeHandler : IRequestHandler<DeleteGradeCommand>
{
    private readonly IAppDbContext _db;

    public DeleteGradeHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.GradeLevels.FirstOrDefaultAsync(
            x => x.Id == request.Id && !x.IsDeleted,
            cancellationToken);

        if (entity is null)
        {
            throw new KeyNotFoundException("Không tìm thấy khối học.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
    }
}
