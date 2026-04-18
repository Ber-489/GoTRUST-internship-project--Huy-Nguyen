namespace EduPay.Application.Common;

/// Response phân trang dùng chung cho toàn hệ thống
/// <typeparam name="T">Kiểu dữ liệu trả về</typeparam>
public class PaginationResponse<T>
{
    /// Danh sách dữ liệu của trang hiện tại
    public IEnumerable<T> Items { get; set; } = new List<T>();

    /// Trang hiện tại
    public int PageNumber { get; set; }

    /// Số lượng bản ghi mỗi trang
    public int PageSize { get; set; }

    /// Tổng số bản ghi (không phải số trang)
    public int TotalCount { get; set; }

    /// Tổng số trang
    public int TotalPages { get; set; }

    /// Có trang trước hay không
    public bool HasPrevious => PageNumber > 1;

    /// Có trang tiếp theo hay không
    public bool HasNext => PageNumber < TotalPages;

    /// Constructor mặc định
    public PaginationResponse() { }

    /// Constructor tiện lợi để build response
    public PaginationResponse(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;

        // Tính tổng số trang (ceil)
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }
}