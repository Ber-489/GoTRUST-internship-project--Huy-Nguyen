namespace EduPay.Application.Common.Interfaces;

// Service dùng để import dữ liệu từ file CSV (dùng cho Classes)
public interface ICsvImportService
{
    /// Đọc file CSV và parse thành danh sách ClassCsvModel
    /// <param name="file">File CSV upload</param>
    /// <returns>Danh sách dữ liệu đã parse</returns>
    Task<List<ClassCsvModel>> ReadClassesAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    /// Validate dữ liệu CSV (business basic validation)
    /// <param name="models">Danh sách dữ liệu đã parse</param>
    /// <returns>Danh sách lỗi (nếu có)</returns>
    Task<List<string>> ValidateClassesAsync(
        List<ClassCsvModel> models,
        CancellationToken cancellationToken = default);

    /// Parse + Validate trong 1 bước (dùng nhanh trong Handler)
    Task<(List<ClassCsvModel> Data, List<string> Errors)> ImportClassesAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);
}