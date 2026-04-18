namespace EduPay.Application.Features.School.Commands;

/// Command cập nhật thông tin cơ sở (Branch)
public class UpdateBranchCommand : IRequest<EduPay.Application.Features.School.Dtos.BranchDto>
{
    /// Id của cơ sở cần cập nhật
    public Guid Id { get; set; }

    /// Tên cơ sở
    public string Name { get; set; } = default!;

    /// Mã cơ sở
    public string Code { get; set; } = default!;

    /// Loại hình (Công lập / Tư thục ...)
    public string BranchType { get; set; } = default!;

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
}
