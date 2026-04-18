namespace EduPay.Domain.Entities;

/// Student profile.
public sealed class Student : BaseEntity
{
    public string StudentCode { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;

    public DateOnly DateOfBirth { get; private set; }

    public Gender Gender { get; private set; } = Gender.Other;

    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public string? ParentName { get; private set; }
    public string? ParentPhone { get; private set; }

    public Guid? ClassRoomId { get; private set; }
    public Class? ClassRoom { get; private set; }

    /// <summary>
    /// Bán trú / Nội trú / Ngoại trú (theo UI).
    /// </summary>
    public string? StudentType { get; private set; }

    public StudentStatus Status { get; private set; } = StudentStatus.Active;

    // Constructor
    public Student(string studentCode, string fullName, DateOnly dateOfBirth)
    {
        StudentCode = studentCode;
        FullName = fullName;
        DateOfBirth = dateOfBirth;
    }

    // Domain methods (quan trọng)
    public void UpdateContact(string? email, string? phone)
    {
        Email = email;
        PhoneNumber = phone;
    }

    public void UpdateFamilyContact(string? address, string? parentName, string? parentPhone)
    {
        Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
        ParentName = string.IsNullOrWhiteSpace(parentName) ? null : parentName.Trim();
        ParentPhone = string.IsNullOrWhiteSpace(parentPhone) ? null : parentPhone.Trim();
    }

    public void AssignClass(Guid classId)
    {
        ClassRoomId = classId;
    }

    public void ChangeStatus(StudentStatus status)
    {
        Status = status;
    }

    public void ChangeStudentCode(string studentCode)
    {
        if (string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Mã học sinh không được để trống.", nameof(studentCode));
        StudentCode = studentCode.Trim();
    }

    public void UpdateStudentType(string? studentType)
    {
        StudentType = string.IsNullOrWhiteSpace(studentType) ? null : studentType.Trim();
    }

    /// <summary>
    /// Cập nhật thông tin cá nhân (họ tên, giới tính, ngày sinh).
    /// </summary>
    public void UpdateProfile(string fullName, Gender gender, DateOnly dateOfBirth)
    {
        FullName = fullName;
        Gender = gender;
        DateOfBirth = dateOfBirth;
    }
}
