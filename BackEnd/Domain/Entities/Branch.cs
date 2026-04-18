namespace EduPay.Domain.Entities;

/// Entity đại diện cho Cơ sở (Chi nhánh) của trường
public class Branch : BaseEntity
{
    /// Tên cơ sở
    public string Name { get; set; } = string.Empty;

    /// Mã cơ sở (unique)
    public string Code { get; set; } = string.Empty;

    /// Loại hình (Công lập / Tư thục)
    public string Type { get; set; } = string.Empty;

    /// Cấp học (Tiểu học, THCS,...)
    public string Level { get; set; } = string.Empty;

    /// Địa chỉ
    public string Address { get; set; } = string.Empty;

    /// Số điện thoại
    public string PhoneNumber { get; set; } = string.Empty;

    /// Email
    public string Email { get; set; } = string.Empty;

    /// Mã số thuế
    public string TaxCode { get; set; } = string.Empty;

    /// FK đến School
    public Guid SchoolId { get; set; }

    /// Navigation tới School
    public School? School { get; set; }

    /// Navigation tới danh sách lớp thuộc cơ sở này
    public ICollection<Class> Classes { get; set; } = new List<Class>();

}