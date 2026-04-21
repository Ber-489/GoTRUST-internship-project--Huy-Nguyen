namespace EduPay.Infrastructure.Reporting.StudentList;

/// Dòng dữ liệu bind lên báo cáo DevExpress (danh sách học sinh).
public sealed class StudentListReportRow
{
    public int Stt { get; set; }
    public string GradeLabel { get; set; } = "";
    public string ClassCode { get; set; } = "";
    public string StudentCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string BirthDateText { get; set; } = "";
    public string GenderText { get; set; } = "";
    public string ParentName { get; set; } = "";
    public string ParentPhoneText { get; set; } = "";
    public string AddressText { get; set; } = "";
    public string StatusText { get; set; } = "";
}
