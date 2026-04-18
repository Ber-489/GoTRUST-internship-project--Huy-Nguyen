namespace EduPay.Application.Features.Classes.Commands;

public sealed class CreateClassesBatchCommand : IRequest<BulkCreateClassesResult>
{
    public Guid AcademicYearId { get; set; }
    public Guid GradeId { get; set; }
    public Guid BranchId { get; set; }
    public char StartLetter { get; set; } = 'A';
    public char EndLetter { get; set; } = 'A';
    public int StartNumber { get; set; } = 1;
    public int EndNumber { get; set; } = 1;
}
