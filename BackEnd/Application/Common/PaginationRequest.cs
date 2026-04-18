namespace EduPay.Application.Common;

/// Request phân trang dùng chung cho toàn hệ thống
public class PaginationRequest
{
    private const int MaxPageSize = 100;
    
    /// Trang hiện tại (mặc định = 1)
    public int PageNumber { get; set; } = 1;

    private int _pageSize = 10;

    /// Số lượng bản ghi mỗi trang (mặc định = 10, tối đa = 100)
    public int PageSize
    {
        get => _pageSize;
        set
        {
            // Giới hạn page size để tránh query quá nặng
            _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }

    /// Từ khóa tìm kiếm (optional)
    public string? Search { get; set; }

    /// Sắp xếp theo field (optional)
    /// Ví dụ: "name", "createdAt"
    public string? SortBy { get; set; }

    /// Sắp xếp tăng/giảm
    /// true = ASC, false = DESC
    public bool IsAscending { get; set; } = true;
}