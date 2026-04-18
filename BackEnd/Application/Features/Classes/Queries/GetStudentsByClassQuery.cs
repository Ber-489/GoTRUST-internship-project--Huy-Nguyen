namespace EduPay.Application.Features.Classes.Queries
{
    /// Query lấy danh sách học sinh theo lớp
    public class GetStudentsByClassQuery : IRequest<PaginationResponse<StudentDto>>
    {
        /// Id của lớp
        public Guid ClassId { get; set; }

        /// Phân trang
        public PaginationRequest Pagination { get; set; } = new();
    }
}