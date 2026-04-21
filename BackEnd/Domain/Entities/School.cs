namespace EduPay.Domain.Entities;

/// Represents a school (main) and its profile info.
public sealed class School : BaseEntity
{
    public Guid? ParentSchoolId { get; private set; }
    public bool IsPrimary { get; private set; }
    public string Name { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public string SchoolType { get; private set; } = default!;
    public string Level { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string TaxCode { get; private set; } = default!;
    public string Website { get; private set; } = default!;
    public string PrincipalName { get; private set; } = default!;

    /// Cơ sở chính (trụ sở) của hệ thống trường — khác <see cref="BaseEntity.Id"/> (tenant)
    public Guid? PrimaryBranchId { get; set; }

    // Navigation
    public ICollection<Branch> Branches { get; private set; } = new List<Branch>();

    // Constructor for EF
    private School() { }

    public School(
        string name,
        string code,
        string schoolType,
        string level,
        string address,
        string phoneNumber,
        string email,
        string taxCode,
        string website,
        string principalName,
        bool isPrimary = false,
        Guid? parentSchoolId = null)
    {
        ParentSchoolId = parentSchoolId;
        IsPrimary = isPrimary;
        Update(name, code, schoolType, level, address, phoneNumber, email, taxCode, website, principalName);
    }

    public void SetHierarchy(bool isPrimary, Guid? parentSchoolId)
    {
        IsPrimary = isPrimary;
        ParentSchoolId = parentSchoolId;
    }

    public void Update(
        string name,
        string code,
        string schoolType,
        string level,
        string address,
        string phoneNumber,
        string email,
        string taxCode,
        string website,
        string principalName)
    {
        // Basic validation (Domain-level)
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("School name cannot be empty");

        Name = name;
        Code = code;
        SchoolType = schoolType;
        Level = level;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        TaxCode = taxCode;
        Website = website;
        PrincipalName = principalName;
    }
}
