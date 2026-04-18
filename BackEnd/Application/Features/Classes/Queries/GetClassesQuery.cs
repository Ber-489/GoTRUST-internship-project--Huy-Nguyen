namespace EduPay.Application.Features.Classes.Queries
{
    /// Query lấy danh sách lớp học (có phân trang + tìm kiếm)
    public class GetClassesQuery : IRequest<PaginationResponse<ClassDto>>
    {
        /// Số trang hiện tại
        public int PageNumber { get; set; } = 1;

        /// Số lượng record mỗi trang
        public int PageSize { get; set; } = 10;

        /// Từ khóa tìm kiếm (tên lớp, mã lớp...)
        public string? Search { get; set; }

        /// Lọc theo khối (GradeId)
        public Guid? GradeId { get; set; }

        public Guid? AcademicYearId { get; set; }

        public Guid? BranchId { get; set; }
    }
}
