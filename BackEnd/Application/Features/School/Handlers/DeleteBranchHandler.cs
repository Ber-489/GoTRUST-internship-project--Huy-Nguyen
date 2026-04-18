namespace EduPay.Application.Features.School.Handlers;

/// Handler xử lý xoá cơ sở (Branch)
public class DeleteBranchHandler : IRequestHandler<DeleteBranchCommand, bool>
{
    private readonly ISchoolRepository _schoolRepository;
    private readonly IAppDbContext _db;
    private readonly ICacheService _cacheService;
    private readonly IAppLogger<DeleteBranchHandler> _logger;

    public DeleteBranchHandler(
        ISchoolRepository schoolRepository,
        IAppDbContext db,
        ICacheService cacheService,
        IAppLogger<DeleteBranchHandler> logger)
    {
        _schoolRepository = schoolRepository;
        _db = db;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start deleting branch {BranchId}", request.Id);

        // 1. Check tồn tại
        var branch = await _schoolRepository.GetBranchByIdAsync(request.Id);
        if (branch == null)
        {
            _logger.Warning("Branch not found: {BranchId}", request.Id);
            throw new Exception("Branch not found");
        }

        // 2. Check ràng buộc (nếu có dữ liệu liên quan)
        var isInUse = await _schoolRepository.IsBranchInUseAsync(request.Id);
        if (isInUse)
        {
            _logger.Warning("Cannot delete branch {BranchId} because it is in use", request.Id);
            throw new Exception("Branch is in use and cannot be deleted");
        }

        // 3. Soft delete (khuyến nghị)
        branch.IsDeleted = true;
        branch.UpdatedAtUtc = DateTime.UtcNow;

        await _schoolRepository.UpdateBranchAsync(branch);

        var school = await _db.Schools.FirstOrDefaultAsync(x => x.Id == branch.Id, cancellationToken);
        if (school != null)
        {
            school.IsDeleted = true;
            school.UpdatedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }

        // 4. Clear cache
        await _cacheService.RemoveAsync("school_branches");
        await _cacheService.RemoveAsync("school_info_page");

        _logger.Information("Deleted branch successfully {BranchId}", request.Id);

        return true;
    }
}
