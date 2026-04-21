namespace EduPay.Application.Features.School.Dtos;

public sealed class SchoolInfoDto
{
    public SchoolDto School { get; set; } = new();
    public List<BranchDto> Branches { get; set; } = [];
}

public sealed class SchoolDto
{
    public Guid Id { get; set; }

    /// <summary>Id cơ sở chính (trụ sở); luôn dùng khi cần <c>branchId</c> cho dữ liệu theo cơ sở.</summary>
    public Guid? PrimaryBranchId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string SchoolType { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TaxCode { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string PrincipalName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public int TeacherCount { get; set; }
    public int ClassCount { get; set; }
}

public sealed class BranchDto
{
    public Guid Id { get; set; }
    public Guid SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string BranchType { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TaxCode { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public int TeacherCount { get; set; }
    public int ClassCount { get; set; }
}
