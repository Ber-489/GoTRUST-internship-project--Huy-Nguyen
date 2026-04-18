namespace EduPay.Application.Features.School.Commands;

/// Command xoá cơ sở (Branch)
public class DeleteBranchCommand : IRequest<bool>
{
    /// Id của cơ sở cần xoá
    public Guid Id { get; set; }
}