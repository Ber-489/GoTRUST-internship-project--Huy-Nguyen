namespace EduPay.Application.Features.AcademicYears.Handlers;

public sealed class DeleteAcademicYearHandler : IRequestHandler<DeleteAcademicYearCommand>
{
    private readonly IAppDbContext _db;

    public DeleteAcademicYearHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteAcademicYearCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.AcademicYears.FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Không tìm thấy năm học.");
        }

        _db.AcademicYears.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
