namespace EduPay.Application.Features.School.Handlers;

/// Handler xử lý cập nhật thông tin trường chính
public class UpdateSchoolHandler : IRequestHandler<UpdateSchoolCommand, SchoolDto>
{
    private readonly ISchoolRepository _schoolRepository;
    private readonly ICacheService _cacheService;
    private readonly IAppLogger<UpdateSchoolHandler> _logger;

    private const string CACHE_KEY = "school_info";
    private const string PAGE_CACHE_KEY = "school_info_page";

    public UpdateSchoolHandler(
        ISchoolRepository schoolRepository,
        ICacheService cacheService,
        IAppLogger<UpdateSchoolHandler> logger)
    {
        _schoolRepository = schoolRepository;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<SchoolDto> Handle(UpdateSchoolCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start updating school {SchoolId}", request.Id);

        // 1. Lấy thông tin trường hiện tại
        var school = await _schoolRepository.GetSchoolAsync(cancellationToken);
        if (school == null)
        {
            _logger.Warning("School not found");
            throw new Exception("School not found");
        }

        // 2. (Optional) Check duplicate code nếu hệ thống có nhiều trường
        var normalizedName = request.Name.Trim();
        var normalizedCode = request.Code.Trim().ToUpper();
        var normalizedSchoolType = request.SchoolType.Trim();
        var normalizedLevel = request.Level.Trim();
        var normalizedAddress = request.Address.Trim();
        var normalizedPhoneNumber = request.PhoneNumber.Trim();
        var normalizedEmail = request.Email.Trim().ToLower();
        var normalizedTaxCode = request.TaxCode?.Trim() ?? string.Empty;
        var normalizedWebsite = request.Website?.Trim() ?? string.Empty;
        var normalizedPrincipalName = request.PrincipalName?.Trim() ?? string.Empty;

        var isDuplicate = await _schoolRepository.IsSchoolCodeExistsAsync(normalizedCode, excludeId: school.Id, cancellationToken: cancellationToken);
        if (isDuplicate)
        {
            _logger.Warning("Duplicate school code: {Code}", normalizedCode);
            throw new Exception("School code already exists");
        }

        school.Update(
            normalizedName,
            normalizedCode,
            normalizedSchoolType,
            normalizedLevel,
            normalizedAddress,
            normalizedPhoneNumber,
            normalizedEmail,
            normalizedTaxCode,
            normalizedWebsite,
            normalizedPrincipalName);
        school.UpdatedAtUtc = DateTime.UtcNow;

        // Save the school entity first to avoid saving the whole graph in one batch.
        await _schoolRepository.SaveChangesAsync(cancellationToken);

        school = await _schoolRepository.GetSchoolAsync(cancellationToken)
                 ?? throw new Exception("School not found");

        var orderedBranches = school.Branches
            .OrderBy(x => x.Code)
            .ThenBy(x => x.Name)
            .ToList();

        var mainBranch = school.PrimaryBranchId.HasValue
            ? orderedBranches.FirstOrDefault(x => x.Id == school.PrimaryBranchId.Value)
            : null;
        mainBranch ??= orderedBranches.FirstOrDefault(x => x.Code == school.Code);
        mainBranch ??= orderedBranches.FirstOrDefault();

        if (mainBranch == null)
        {
            var mainBranchId = Guid.NewGuid();
            mainBranch = new Branch
            {
                Id = mainBranchId,
                SchoolId = school.Id,
                Name = school.Name,
                Code = school.Code,
                Type = school.SchoolType,
                Level = school.Level,
                Address = school.Address,
                PhoneNumber = school.PhoneNumber,
                Email = school.Email,
                TaxCode = school.TaxCode,
            };
            school.PrimaryBranchId = mainBranchId;
            await _schoolRepository.AddBranchAsync(mainBranch, cancellationToken);
            await _schoolRepository.UpdateSchoolAsync(school, cancellationToken);
        }
        else
        {
            mainBranch.Name = school.Name;
            mainBranch.Code = school.Code;
            mainBranch.Type = school.SchoolType;
            mainBranch.Level = school.Level;
            mainBranch.Address = school.Address;
            mainBranch.PhoneNumber = school.PhoneNumber;
            mainBranch.Email = school.Email;
            mainBranch.TaxCode = school.TaxCode;
            mainBranch.IsDeleted = false;
            mainBranch.UpdatedAtUtc = DateTime.UtcNow;

            await _schoolRepository.UpdateBranchAsync(mainBranch, cancellationToken);
            if (!school.PrimaryBranchId.HasValue || school.PrimaryBranchId.Value != mainBranch.Id)
            {
                school.PrimaryBranchId = mainBranch.Id;
                await _schoolRepository.UpdateSchoolAsync(school, cancellationToken);
            }
        }

        // 5. Clear cache
        await _cacheService.RemoveAsync(CACHE_KEY, cancellationToken);
        await _cacheService.RemoveAsync(PAGE_CACHE_KEY, cancellationToken);

        _logger.Information("Updated school successfully {SchoolId}", school.Id);

        return new SchoolDto
        {
            Id = school.Id,
            PrimaryBranchId = school.PrimaryBranchId,
            Name = school.Name,
            Code = school.Code,
            SchoolType = school.SchoolType,
            Level = school.Level,
            Address = school.Address,
            PhoneNumber = school.PhoneNumber,
            Email = school.Email,
            TaxCode = school.TaxCode,
            Website = school.Website,
            PrincipalName = school.PrincipalName,
            StudentCount = 0,
            TeacherCount = 0,
            ClassCount = 0
        };
    }
}
