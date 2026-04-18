namespace EduPay.Application.Features.School.Handlers;

/// Handler xử lý cập nhật cơ sở (Branch)
public class UpdateBranchHandler : IRequestHandler<UpdateBranchCommand, BranchDto>
{
    private readonly ISchoolRepository _schoolRepository;
    private readonly IAppDbContext _db;
    private readonly ICacheService _cacheService;
    private readonly IAppLogger<UpdateBranchHandler> _logger;

    public UpdateBranchHandler(
        ISchoolRepository schoolRepository,
        IAppDbContext db,
        ICacheService cacheService,
        IAppLogger<UpdateBranchHandler> logger)
    {
        _schoolRepository = schoolRepository;
        _db = db;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<BranchDto> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start updating branch {BranchId}", request.Id);

        // 1. Check tồn tại
        var branch = await _schoolRepository.GetBranchByIdAsync(request.Id);
        if (branch == null)
        {
            _logger.Warning("Branch not found: {BranchId}", request.Id);
            throw new Exception("Branch not found");
        }

        // 2. Check duplicate code (trừ chính nó)
        var isDuplicate = await _schoolRepository.IsBranchCodeExistsAsync(request.Code, excludeId: request.Id);
        if (isDuplicate)
        {
            _logger.Warning("Duplicate branch code: {Code}", request.Code);
            throw new Exception("Branch code already exists");
        }

        // 3. Update entity
        branch.Name = request.Name;
        branch.Code = request.Code;
        branch.Type = request.BranchType;
        branch.Level = request.Level;
        branch.Address = request.Address;
        branch.PhoneNumber = request.PhoneNumber;
        branch.Email = request.Email;
        branch.TaxCode = request.TaxCode ?? "";
        branch.UpdatedAtUtc = DateTime.UtcNow;

        // 4. Save DB
        await _schoolRepository.UpdateBranchAsync(branch);

        var school = await _db.Schools.FirstOrDefaultAsync(x => x.Id == branch.Id, cancellationToken);
        if (school != null)
        {
            school.SetHierarchy(false, branch.SchoolId);
            school.Update(
                request.Name.Trim(),
                request.Code.Trim(),
                request.BranchType.Trim(),
                request.Level.Trim(),
                request.Address.Trim(),
                request.PhoneNumber?.Trim() ?? string.Empty,
                request.Email?.Trim().ToLower() ?? string.Empty,
                request.TaxCode?.Trim() ?? string.Empty,
                school.Website,
                school.PrincipalName);
            school.UpdatedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }

        // 5. Clear cache
        await _cacheService.RemoveAsync("school_branches", cancellationToken);
        await _cacheService.RemoveAsync("school_info_page", cancellationToken);

        _logger.Information("Updated branch successfully {BranchId}", request.Id);

        return new BranchDto
        {
            Id = branch.Id,
            SchoolId = branch.SchoolId,
            Name = branch.Name,
            Code = branch.Code,
            BranchType = branch.Type,
            Level = branch.Level,
            Address = branch.Address,
            PhoneNumber = branch.PhoneNumber,
            Email = branch.Email,
            TaxCode = branch.TaxCode,
            StudentCount = 0,
            TeacherCount = 0,
            ClassCount = 0
        };
    }
}
