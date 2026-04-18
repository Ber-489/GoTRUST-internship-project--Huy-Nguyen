namespace EduPay.Infrastructure.Services;

/// Service export file template (CSV/Excel) cho import dữ liệu
public class TemplateExportService : ITemplateExportService
{
    private readonly IAppLogger<TemplateExportService> _logger;

    public TemplateExportService(IAppLogger<TemplateExportService> logger)
    {
        _logger = logger;
    }

    public Task<byte[]> ExportStudentTemplateAsync(CancellationToken cancellationToken = default)
    {
        _logger.Information("Export Student template");
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Students");
        var metaSheet = package.Workbook.Worksheets.Add("Meta");

        var headers = new[]
        {
            "Mã học sinh*",
            "Họ tên*",
            "Ngày sinh*",
            "Giới tính*",
            "Mã lớp*",
            "Lớp*",
            "Loại học sinh*",
            "Trạng thái",
            "Email",
            "Sđt",
            "Địa chỉ",
            "Tên phụ huynh",
            "Sđt phụ huynh",
        };

        for (var index = 0; index < headers.Length; index++)
        {
            sheet.Cells[1, index + 1].Value = headers[index];
        }

        // Dropdown sources (ẩn ở sheet Meta) để hạn chế nhập sai dữ liệu.
        var genderOptions = new[] { "Nam", "Nữ", "Khác" };
        var studentTypeOptions = new[] { "Bán trú", "Nội trú", "Ngoại trú" };
        var statusOptions = new[] { "Đang học", "Tạm dừng", "Đã nghỉ" };

        for (var i = 0; i < genderOptions.Length; i++)
        {
            metaSheet.Cells[i + 1, 1].Value = genderOptions[i];
        }
        for (var i = 0; i < studentTypeOptions.Length; i++)
        {
            metaSheet.Cells[i + 1, 2].Value = studentTypeOptions[i];
        }
        for (var i = 0; i < statusOptions.Length; i++)
        {
            metaSheet.Cells[i + 1, 3].Value = statusOptions[i];
        }

        // Cột D: Giới tính*
        var genderValidation = sheet.DataValidations.AddListValidation("D2:D500");
        genderValidation.Formula.ExcelFormula = "Meta!$A$1:$A$3";
        genderValidation.ShowErrorMessage = true;
        genderValidation.ErrorTitle = "Giá trị không hợp lệ";
        genderValidation.Error = "Giới tính chỉ được chọn: Nam, Nữ, Khác.";

        // Cột G: Loại học sinh*
        var studentTypeValidation = sheet.DataValidations.AddListValidation("G2:G500");
        studentTypeValidation.Formula.ExcelFormula = "Meta!$B$1:$B$3";
        studentTypeValidation.ShowErrorMessage = true;
        studentTypeValidation.ErrorTitle = "Giá trị không hợp lệ";
        studentTypeValidation.Error = "Loại học sinh chỉ được chọn: Bán trú, Nội trú, Ngoại trú.";

        // Cột H: Trạng thái
        var statusValidation = sheet.DataValidations.AddListValidation("H2:H500");
        statusValidation.Formula.ExcelFormula = "Meta!$C$1:$C$3";
        statusValidation.ShowErrorMessage = true;
        statusValidation.ErrorTitle = "Giá trị không hợp lệ";
        statusValidation.Error = "Trạng thái chỉ được chọn trong danh sách.";

        var samples = new object[,]
        {
            { "HS001", "Nguyễn Văn An", "01/09/2015", "Nam", "1A1", "1A1", "Bán trú", "Đang học", "an.ph@example.com", "0901234567", "TP.HCM", "Nguyễn Văn B", "0901111222" },
        };

        for (var row = 0; row < samples.GetLength(0); row++)
        {
            for (var col = 0; col < samples.GetLength(1); col++)
            {
                sheet.Cells[row + 2, col + 1].Value = samples[row, col];
            }
        }

        using (var range = sheet.Cells[1, 1, 1, headers.Length])
        {
            range.Style.Font.Bold = true;
        }

        sheet.Cells.AutoFitColumns();
        metaSheet.Hidden = OfficeOpenXml.eWorkSheetHidden.VeryHidden;

        return Task.FromResult(package.GetAsByteArray());
    }

    public Task<byte[]> ExportClassTemplateAsync(CancellationToken cancellationToken = default)
    {
        _logger.Information("Export Class template");
        var csv = new StringBuilder();
        // * = bắt buộc; cột không * (GVCN) có thể để trống. Chi nhánh lấy từ topbar.
        csv.AppendLine("Lớp*,Mã lớp*,Khối*,GVCN");
        csv.AppendLine("1A1,1A1,1,Nguyễn Văn A");
        return Task.FromResult(Encoding.UTF8.GetBytes(csv.ToString()));
    }
}
