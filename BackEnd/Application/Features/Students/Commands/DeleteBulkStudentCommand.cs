namespace EduPay.Application.Features.Students.Commands
{
    /// Command dùng để xóa nhiều học sinh cùng lúc (Bulk Delete)
    public class DeleteBulkStudentCommand : IRequest<bool>
    {
        /// Danh sách Id của học sinh cần xóa
        public List<Guid> StudentIds { get; set; } = new();
    }
}