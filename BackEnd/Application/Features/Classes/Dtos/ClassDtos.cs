namespace EduPay.Application.Features.Classes.Dtos;

/// DTO hiển thị thông tin lớp học
public record ClassDto(
    Guid Id,
    string Name,
    string Code,
    int Grade,
    Guid BranchId,
    string? BranchName,
    Guid? HomeroomTeacherId,
    string? HomeroomTeacherName,
    int StudentCount
);

/// DTO tạo mới lớp học
public record CreateClassDto(
    string Name,
    string Code,
    int Grade,
    Guid BranchId
);

/// DTO cập nhật lớp học
public record UpdateClassDto(
    string Name,
    string Code,
    int Grade,
    Guid BranchId
);

public record BulkCreateClassesResult(
    int CreatedCount,
    IReadOnlyCollection<string> ClassNames
);
