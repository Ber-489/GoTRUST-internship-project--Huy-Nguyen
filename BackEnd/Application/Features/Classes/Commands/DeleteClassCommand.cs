namespace EduPay.Application.Features.Classes.Commands
{
    /// Command dùng để xoá lớp học
    public class DeleteClassCommand : IRequest<bool>
    {
        /// Id của lớp cần xoá
        public Guid Id { get; set; }

        public DeleteClassCommand(Guid id)
        {
            Id = id;
        }
    }
}