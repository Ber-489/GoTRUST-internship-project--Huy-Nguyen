namespace EduPay.Application.Common.Interfaces;

/// Service export báo cáo (PDF, Excel, Word) sử dụng DevExpress
public interface IReportExportService
{
    /// Export báo cáo học sinh
    /// <param name="filter">Điều kiện lọc báo cáo</param>
    /// <param name="format">Định dạng file (pdf, excel, word)</param>
    /// <returns>File dạng byte[]</returns>
    Task<byte[]> ExportStudentReportAsync(StudentReportExportFilter? filter, string format);

    /// Export báo cáo giáo viên
    Task<byte[]> ExportTeacherReportAsync(object filter, string format);

    /// Export báo cáo lớp học
    Task<byte[]> ExportClassReportAsync(object filter, string format);

    /// Export báo cáo tổng (generic)
    /// <typeparam name="T">Kiểu dữ liệu report</typeparam>
    /// <param name="data">Data đã query</param>
    /// <param name="format">pdf | excel | word</param>
    Task<byte[]> ExportAsync<T>(IEnumerable<T> data, string format);
}