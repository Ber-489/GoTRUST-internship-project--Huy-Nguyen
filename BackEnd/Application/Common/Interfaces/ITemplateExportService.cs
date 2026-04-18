namespace EduPay.Application.Common.Interfaces
{

    /// Service chịu trách nhiệm export các file template (Excel/CSV)
    public interface ITemplateExportService
    {
        /// Xuất file template Excel cho import học sinh.
        /// <param name="cancellationToken">Token huỷ tác vụ</param>
        /// <returns>Mảng byte của file Excel (.xlsx)</returns>
        Task<byte[]> ExportStudentTemplateAsync(CancellationToken cancellationToken = default);

        /// Xuất file template CSV cho import lớp học.
        /// <param name="cancellationToken">Token huỷ tác vụ</param>
        /// <returns>Mảng byte của file CSV</returns>
        Task<byte[]> ExportClassTemplateAsync(CancellationToken cancellationToken = default);
    }
}