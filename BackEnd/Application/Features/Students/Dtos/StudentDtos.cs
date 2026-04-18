namespace EduPay.Application.Features.Students.Dtos;

/// DTO hiển thị thông tin học sinh trong bảng
public record StudentDto(
    Guid Id,
    string StudentCode,
    string FullName,
    string? Email,
    string? PhoneNumber,
    DateOnly DateOfBirth,
    string Gender,
    Guid? ClassRoomId,
    string? ClassName,
    string Status,
    string? StudentType,
    string? Address,
    string? ParentName,
    string? ParentPhone
);

/// DTO tạo mới học sinh
public record CreateStudentDto(
    string StudentCode,
    string FullName,
    DateOnly DateOfBirth,
    string Gender,
    string? Email,
    string? PhoneNumber,
    Guid? ClassRoomId
);

/// DTO cập nhật học sinh
public record UpdateStudentDto(
    string FullName,
    DateOnly? DateOfBirth,
    string? Gender,
    string? Email,
    string? PhoneNumber,
    Guid? ClassRoomId
);
