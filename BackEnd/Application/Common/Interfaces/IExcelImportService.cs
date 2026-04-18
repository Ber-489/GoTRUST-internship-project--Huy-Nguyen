namespace EduPay.Application.Common.Interfaces;

// Service dùng để import dữ liệu từ file Excel.
// Áp dụng cho các module như Student (import học sinh).
public interface IExcelImportService
{
    /// Đọc file Excel và parse thành danh sách StudentExcelModel.
    /// <param name="fileStream">Stream của file Excel (.xlsx, .xls)</param>
    /// <returns>Danh sách dữ liệu học sinh đã được parse</returns>
    Task<List<StudentExcelModel>> ImportStudentsAsync(Stream fileStream);

    /// Alias for ImportStudentsAsync
    Task<List<StudentExcelModel>> ReadStudentsAsync(Stream fileStream);

    /// Kiểm tra file Excel có thể đọc được và có worksheet để import.
    /// <param name="fileStream">Stream của file Excel</param>
    /// <returns>True nếu file có thể dùng để import, ngược lại false</returns>
    Task<bool> ValidateStudentFileAsync(Stream fileStream);
}