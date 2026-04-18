namespace EduPay.Application.Features.School.Handlers;

/// Handler xử lý tạo mới cơ sở (Branch)
public class CreateBranchHandler : IRequestHandler<CreateBranchCommand, BranchDto>
{
    private readonly ISchoolRepository _schoolRepository;
    private readonly IAppDbContext _db;
    private readonly ICacheService _cacheService;
    private readonly IAppLogger<CreateBranchHandler> _logger;

    public CreateBranchHandler(
        ISchoolRepository schoolRepository,
        IAppDbContext db,
        ICacheService cacheService,
        IAppLogger<CreateBranchHandler> logger)
    {
        _schoolRepository = schoolRepository;
        _db = db;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<BranchDto> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        var normalizedCode = request.Code.Trim();
        var normalizedName = request.Name.Trim();
        var normalizedBranchType = request.BranchType.Trim();
        var normalizedLevel = request.Level.Trim();
        var normalizedAddress = request.Address.Trim();
        var normalizedPhoneNumber = request.PhoneNumber?.Trim() ?? string.Empty;
        var normalizedEmail = request.Email?.Trim().ToLower() ?? string.Empty;
        var normalizedTaxCode = request.TaxCode?.Trim() ?? string.Empty;

        // Log bắt đầu xử lý
        _logger.Information("Start creating branch with code {Code}", normalizedCode);

        // 1. Check duplicate code
        var isExists = await _schoolRepository.IsBranchCodeExistsAsync(normalizedCode, cancellationToken: cancellationToken);
        if (isExists)
        {
            _logger.Warning("Branch code already exists: {Code}", normalizedCode);
            throw new Exception("Branch code already exists");
        }

        // 2. Tạo entity
        var school = await _schoolRepository.GetSchoolAsync(cancellationToken);
        if (school == null) throw new Exception("School not found");

        var branch = new Branch
        {
            Id = Guid.NewGuid(),
            Name = normalizedName,
            Code = normalizedCode,
            Type = normalizedBranchType,
            Level = normalizedLevel,
            Address = normalizedAddress,
            PhoneNumber = normalizedPhoneNumber,
            Email = normalizedEmail,
            TaxCode = normalizedTaxCode,
            SchoolId = school.Id
        };

        await _schoolRepository.AddBranchAsync(branch);

        await _db.Schools.AddAsync(new SchoolEntity(
            normalizedName,
            normalizedCode,
            normalizedBranchType,
            normalizedLevel,
            normalizedAddress,
            normalizedPhoneNumber,
            normalizedEmail,
            normalizedTaxCode,
            string.Empty,
            string.Empty,
            isPrimary: false,
            parentSchoolId: school.Id)
        {
            Id = branch.Id
        }, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        // 4. Clear cache
        await _cacheService.RemoveAsync("school_branches", cancellationToken);
        await _cacheService.RemoveAsync("school_info_page", cancellationToken);

        // Log thành công
        _logger.Information("Branch created successfully with Id {BranchId}", branch.Id);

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
