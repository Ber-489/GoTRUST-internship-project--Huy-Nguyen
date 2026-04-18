namespace EduPay.Application.Features.Students.Commands
{
    /// Command dùng để xóa 1 học sinh theo Id
    public class DeleteStudentCommand : IRequest<bool>
    {
        /// Id của học sinh cần xóa
        public Guid Id { get; set; }

        public DeleteStudentCommand(Guid id)
        {
            Id = id;
        }
    }
}