namespace EduPay.Application.Common.Interfaces;

public interface IStudentCsvImportService
{
    Task<List<StudentExcelModel>> ReadStudentsAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    Task<List<string>> ValidateStudentsAsync(
        List<StudentExcelModel> models,
        CancellationToken cancellationToken = default);

    Task<(List<StudentExcelModel> Data, List<string> Errors)> ImportStudentsAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);
}
