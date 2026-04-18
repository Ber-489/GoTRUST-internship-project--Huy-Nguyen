namespace EduPay.Application.Features.Students.Handlers;

public class ImportStudentHandler : IRequestHandler<ImportStudentCommand, int>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IClassRepository _classRepository;
    private readonly IAppDbContext _dbContext;
    private readonly IExcelImportService _excelImportService;
    private readonly IAppLogger<ImportStudentHandler> _logger;

    public ImportStudentHandler(
        IStudentRepository studentRepository,
        IClassRepository classRepository,
        IAppDbContext dbContext,
        IExcelImportService excelImportService,
        IAppLogger<ImportStudentHandler> logger)
    {
        _studentRepository = studentRepository;
        _classRepository = classRepository;
        _dbContext = dbContext;
        _excelImportService = excelImportService;
        _logger = logger;
    }

    public async Task<int> Handle(ImportStudentCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start importing students from file");

        List<StudentExcelModel> studentModels;

        if (request.Students != null && request.Students.Any())
        {
            studentModels = request.Students;
        }
        else if (request.File != null)
        {
            await using var stream = request.File.OpenReadStream();
            studentModels = await _excelImportService.ImportStudentsAsync(stream);
        }
        else
        {
            _logger.Warning("Import failed: No file or students data provided");
            return 0;
        }

        if (studentModels == null || !studentModels.Any())
        {
            _logger.Warning("Import failed: File is empty or invalid format");
            return 0;
        }

        var branchSchoolMap = await _dbContext.Branches
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Id, x => x.SchoolId, cancellationToken);

        Guid? targetSchoolId = null;
        var hasBranchScope = request.BranchId.HasValue && request.BranchId.Value != Guid.Empty;
        var allowedBranchIds = new HashSet<Guid>();
        if (hasBranchScope)
        {
            if (branchSchoolMap.TryGetValue(request.BranchId!.Value, out var schoolIdFromBranch))
            {
                targetSchoolId = schoolIdFromBranch;
                allowedBranchIds.Add(request.BranchId.Value);
            }
            else
            {
                var schoolExists = await _dbContext.Schools
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == request.BranchId.Value, cancellationToken);
                if (!schoolExists)
                {
                    throw new InvalidOperationException("Chi nhánh/trường được chọn không tồn tại.");
                }

                // Trường hợp topbar gửi id của School (không phải Branch)
                targetSchoolId = request.BranchId.Value;
                foreach (var entry in branchSchoolMap.Where(x => x.Value == targetSchoolId.Value))
                {
                    allowedBranchIds.Add(entry.Key);
                }

                // Nhiều cơ sở dưới cùng trường: bắt buộc chọn đúng chi nhánh để map lớp/mã HS đúng phạm vi.
                if (allowedBranchIds.Count > 1)
                {
                    throw new InvalidOperationException(
                        "Trường này có nhiều cơ sở. Vui lòng chọn một chi nhánh cụ thể trên thanh tiêu đề (không chọn mục trường tổng) trước khi nhập học sinh.");
                }
            }
        }

        var classes = (await _classRepository.GetAllAsync(cancellationToken)).ToList();
        if (request.AcademicYearId.HasValue)
        {
            classes = classes.Where(c => c.AcademicYearId == request.AcademicYearId.Value).ToList();
        }
        if (hasBranchScope)
        {
            classes = classes.Where(c => allowedBranchIds.Contains(c.BranchId)).ToList();
        }
        var students = new List<Student>();
        var errors = new List<ValidationFailure>();
        var seenStudentCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var index = 0; index < studentModels.Count; index++)
        {
            var model = studentModels[index];
            var row = index + 2;

            try
            {
                if (IsBlankStudentRow(model))
                {
                    continue;
                }

                var studentCode = model.StudentCode?.Trim();
                var fullName = model.FullName?.Trim();
                var classCode = model.ClassCode?.Trim();
                var className = model.ClassName?.Trim();
                var studentType = model.StudentType?.Trim();
                var genderText = model.Gender?.Trim();

                if (string.IsNullOrWhiteSpace(studentCode))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].StudentCode", "Mã học sinh không được để trống."));
                    continue;
                }

                if (!seenStudentCodes.Add(studentCode))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].StudentCode", $"Mã học sinh '{studentCode}' bị trùng trong file import."));
                    continue;
                }

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].FullName", "Họ và tên không được để trống."));
                    continue;
                }

                // Các cột có dấu * trong template phải bắt buộc:
                // Mã học sinh*, Họ tên*, Ngày sinh*, Giới tính*, Mã lớp*, Lớp*, Loại học sinh*
                if (model.DateOfBirth == default)
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].DateOfBirth", "Ngày sinh không được để trống."));
                    continue;
                }
                if (string.IsNullOrWhiteSpace(genderText))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].Gender", "Giới tính không được để trống."));
                    continue;
                }
                if (string.IsNullOrWhiteSpace(classCode))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].ClassCode", "Mã lớp không được để trống."));
                    continue;
                }
                if (string.IsNullOrWhiteSpace(className))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].ClassName", "Tên lớp không được để trống."));
                    continue;
                }
                if (string.IsNullOrWhiteSpace(studentType))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].StudentType", "Loại học sinh không được để trống."));
                    continue;
                }

                if (!TryParseGender(genderText, out var gender))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].Gender", $"Giới tính không hợp lệ: '{model.Gender}'."));
                    continue;
                }

                var dob = DateOnly.FromDateTime(model.DateOfBirth);
                var student = new Student(studentCode, fullName, dob);

                student.UpdateContact(model.Email, model.PhoneNumber);
                student.UpdateFamilyContact(model.Address, model.ParentName, model.ParentPhone);
                student.UpdateProfile(fullName, gender, dob);

                if (request.ClassId.HasValue && request.ClassId.Value != Guid.Empty)
                {
                    var classEntity = classes.FirstOrDefault(c => c.Id == request.ClassId.Value);
                    if (classEntity == null)
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].ClassId", $"Lớp được chọn không tồn tại: {request.ClassId.Value}."));
                        continue;
                    }

                    if (request.AcademicYearId.HasValue && classEntity.AcademicYearId != request.AcademicYearId.Value)
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].ClassId", $"Lớp '{classEntity.Name}' không thuộc năm học đã chọn."));
                        continue;
                    }

                    if (!allowedBranchIds.Contains(classEntity.BranchId) && hasBranchScope)
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].ClassId", $"Lớp '{classEntity.Name}' không thuộc chi nhánh/trường đã chọn."));
                        continue;
                    }

                    if (await _studentRepository.ExistsByStudentCodeAsync(studentCode, classEntity.BranchId, cancellationToken: cancellationToken))
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].StudentCode", $"Mã học sinh '{studentCode}' đã tồn tại trong chi nhánh/trường này."));
                        continue;
                    }

                    student.AssignClass(classEntity.Id);
                }
                else
                {
                    // Cột Mã lớp* và Lớp* đều bắt buộc nên phải cùng trỏ tới 1 lớp để tránh map sai dữ liệu.
                    var cls = classes.FirstOrDefault(c =>
                        string.Equals(c.Code, classCode, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(c.Name, className, StringComparison.OrdinalIgnoreCase) &&
                        (!request.AcademicYearId.HasValue || c.AcademicYearId == request.AcademicYearId.Value));

                    if (cls == null)
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].ClassCode", $"Không tìm thấy lớp khớp mã '{classCode}' và tên '{className}' trong năm học đã chọn."));
                        continue;
                    }

                    if (!allowedBranchIds.Contains(cls.BranchId) && hasBranchScope)
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].ClassCode", $"Lớp '{cls.Name}' không thuộc chi nhánh/trường đã chọn."));
                        continue;
                    }

                    if (await _studentRepository.ExistsByStudentCodeAsync(studentCode, cls.BranchId, cancellationToken: cancellationToken))
                    {
                        errors.Add(new ValidationFailure($"Rows[{row}].StudentCode", $"Mã học sinh '{studentCode}' đã tồn tại trong chi nhánh/trường này."));
                        continue;
                    }

                    student.AssignClass(cls.Id);
                }

                if (!TryParseStudentStatus(model.Status, out var status))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}].Status", $"Trạng thái không hợp lệ: '{model.Status}'."));
                    continue;
                }

                student.ChangeStatus(status);

                student.UpdateStudentType(studentType);

                students.Add(student);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error mapping student: {Code}", model.StudentCode);
                errors.Add(new ValidationFailure($"Rows[{row}]", $"Lỗi xử lý dòng {row}: {ex.Message}"));
            }
        }

        if (errors.Count > 0)
        {
            throw new FluentValidation.ValidationException(errors);
        }

        if (!students.Any())
        {
            _logger.Warning("Import failed: No valid students to insert");
            return 0;
        }

        try
        {
            await _studentRepository.AddRangeAsync(students, cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            _logger.Error(ex, "Import failed due to database update error");

            // Trả về lỗi nghiệp vụ (400) thay vì 500 khi DB còn unique index cũ hoặc vi phạm ràng buộc.
            throw new InvalidOperationException(
                "Không thể nhập dữ liệu do ràng buộc trong cơ sở dữ liệu. Vui lòng kiểm tra mã học sinh bị trùng theo phạm vi chi nhánh hoặc cập nhật migration/index hiện tại.",
                ex);
        }

        _logger.Information("Import success: {Count} students inserted", students.Count);
        return students.Count;
    }

    private static bool TryParseGender(string? value, out Gender gender)
    {
        gender = Gender.Other;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        switch (value.Trim().ToLowerInvariant())
        {
            case "nam":
            case "male":
                gender = Gender.Male;
                return true;
            case "nữ":
            case "nu":
            case "female":
                gender = Gender.Female;
                return true;
            default:
                return Enum.TryParse(value, true, out gender);
        }
    }

    private static bool TryParseStudentStatus(string? value, out StudentStatus status)
    {
        status = StudentStatus.Active;

        if (string.IsNullOrWhiteSpace(value))
            return true;

        switch (value.Trim().ToLowerInvariant())
        {
            case "hoạt động":
            case "active":
            case "đang học":
                status = StudentStatus.Active;
                return true;
            case "inactive":
            case "đã nghỉ":
                status = StudentStatus.Inactive;
                return true;
            case "suspended":
            case "tạm dừng":
                status = StudentStatus.Suspended;
                return true;
            case "graduated":
            case "đã tốt nghiệp":
                status = StudentStatus.Graduated;
                return true;
            default:
                return Enum.TryParse(value, true, out status);
        }
    }

    private static bool IsBlankStudentRow(StudentExcelModel model) =>
        string.IsNullOrWhiteSpace(model.StudentCode)
        && string.IsNullOrWhiteSpace(model.FullName)
        && model.DateOfBirth == default
        && string.IsNullOrWhiteSpace(model.Gender)
        && string.IsNullOrWhiteSpace(model.ClassCode)
        && string.IsNullOrWhiteSpace(model.ClassName)
        && string.IsNullOrWhiteSpace(model.StudentType)
        && string.IsNullOrWhiteSpace(model.Status)
        && string.IsNullOrWhiteSpace(model.Email)
        && string.IsNullOrWhiteSpace(model.PhoneNumber)
        && string.IsNullOrWhiteSpace(model.Address)
        && string.IsNullOrWhiteSpace(model.ParentName)
        && string.IsNullOrWhiteSpace(model.ParentPhone);
}
