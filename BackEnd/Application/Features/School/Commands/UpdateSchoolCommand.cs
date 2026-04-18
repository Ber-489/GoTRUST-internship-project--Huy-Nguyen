namespace EduPay.Application.Features.School.Commands;

/// Command cập nhật thông tin trường chính
public class UpdateSchoolCommand : IRequest<EduPay.Application.Features.School.Dtos.SchoolDto>
{
    /// Id của trường
    public Guid Id { get; set; }

    /// Tên trường
    public string Name { get; set; } = default!;

    /// Mã trường
    public string Code { get; set; } = default!;

    /// Loại hình (Công lập / Tư thục ...)
    public string SchoolType { get; set; } = default!;

    /// Cấp học (Tiểu học / THCS ...)
    public string Level { get; set; } = default!;

    /// Địa chỉ
    public string Address { get; set; } = default!;

    /// Số điện thoại
    public string PhoneNumber { get; set; } = default!;

    /// Email
    public string Email { get; set; } = default!;

    /// Mã số thuế
    public string? TaxCode { get; set; }

    /// Website của trường
    public string? Website { get; set; }

    /// Tên hiệu trưởng
    public string? PrincipalName { get; set; }
}
