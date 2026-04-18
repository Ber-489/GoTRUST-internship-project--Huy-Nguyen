namespace EduPay.Infrastructure.Services;

public class ExcelImportService : IExcelImportService
{
    private static readonly CultureInfo ViCulture = new("vi-VN");
    private readonly IAppLogger<ExcelImportService> _logger;

    public ExcelImportService(IAppLogger<ExcelImportService> logger)
    {
        _logger = logger;
    }

    /// Đọc file Excel và map thành danh sách object T
    /// <typeparam name="T"></typeparam>
    /// <param name="stream"></param>
    /// <returns></returns>
    public async Task<List<T>> ImportAsync<T>(Stream stream) where T : new()
    {
        try
        {
            _logger.Information("Start importing Excel file for type {Type}", typeof(T).Name);

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
                throw new Exception(ErrorCodes.FILE_INVALID);

            var rowCount = worksheet.Dimension.Rows;
            var colCount = worksheet.Dimension.Columns;

            var result = new List<T>();

            // Lấy header (row 1)
            var headers = new Dictionary<int, string>();
            for (int col = 1; col <= colCount; col++)
            {
                var header = worksheet.Cells[1, col].Text.Trim();
                if (!string.IsNullOrEmpty(header))
                {
                    headers[col] = header;
                }
            }

            // Map từng row -> object
            for (int row = 2; row <= rowCount; row++)
            {
                var item = new T();

                foreach (var col in headers.Keys)
                {
                    var header = headers[col];
                    var value = worksheet.Cells[row, col].Text?.Trim();

                    if (string.IsNullOrEmpty(header))
                        continue;

                    var property = ResolveProperty(typeof(T), header);
                    if (property == null)
                        continue;

                    try
                    {
                        object? convertedValue = ConvertValue(value, property.PropertyType);
                        property.SetValue(item, convertedValue);
                    }
                    catch (Exception ex)
                    {
                        _logger.Warning("Failed to map column {Column} at row {Row}: {Ex}", header, row, ex.Message);
                    }
                }

                result.Add(item);
            }

            _logger.Information("Excel import success. Total rows: {Count}", result.Count);

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error while importing Excel file");
            throw;
        }
    }

    /// <summary>
    /// Convert string value sang đúng kiểu dữ liệu của property
    /// </summary>
    private object? ConvertValue(string? value, Type targetType)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var type = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (type == typeof(string))
            return value;

        if (type == typeof(int))
            return int.TryParse(value, out var i) ? i : null;

        if (type == typeof(long))
            return long.TryParse(value, out var l) ? l : null;

        if (type == typeof(decimal))
            return decimal.TryParse(value, out var d) ? d : null;

        if (type == typeof(double))
            return double.TryParse(value, out var db) ? db : null;

        if (type == typeof(DateTime))
        {
            if (DateTime.TryParse(value, ViCulture, DateTimeStyles.None, out var viDate))
                return viDate;

            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var invariantDate))
                return invariantDate;

            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var oaDate))
                return DateTime.FromOADate(oaDate);

            return null;
        }

        if (type == typeof(bool))
            return bool.TryParse(value, out var b) ? b : null;

        // fallback
        return Convert.ChangeType(value, type);
    }

    private static System.Reflection.PropertyInfo? ResolveProperty(Type type, string header)
    {
        foreach (var propertyName in GetHeaderAliases(header))
        {
            var property = type.GetProperty(propertyName);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static IEnumerable<string> GetHeaderAliases(string header)
    {
        yield return header;

        var normalized = NormalizeHeader(header);
        if (normalized.Length == 0)
            yield break;

        if (!StudentHeaderMappings.TryGetValue(normalized, out var aliases))
            yield break;

        foreach (var alias in aliases)
        {
            yield return alias;
        }
    }

    private static string NormalizeHeader(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(ch))
                builder.Append(char.ToLowerInvariant(ch));
        }

        return builder.ToString();
    }

    private static readonly Dictionary<string, string[]> StudentHeaderMappings = new()
    {
        ["mahocsinh"] = ["StudentCode"],
        ["studentcode"] = ["StudentCode"],
        ["hoten"] = ["FullName"],
        ["hovaten"] = ["FullName"],
        ["fullname"] = ["FullName"],
        ["email"] = ["Email"],
        ["sodienthoai"] = ["PhoneNumber"],
        ["phone"] = ["PhoneNumber"],
        ["phonenumber"] = ["PhoneNumber"],
        ["gioitinh"] = ["Gender"],
        ["gender"] = ["Gender"],
        ["ngaysinh"] = ["DateOfBirth"],
        ["dateofbirth"] = ["DateOfBirth"],
        ["tenlop"] = ["ClassName"],
        ["lop"] = ["ClassName"],
        ["classname"] = ["ClassName"],
        ["malop"] = ["ClassCode"],
        ["classcode"] = ["ClassCode"],
        ["loaihocsinh"] = ["StudentType"],
        ["studenttype"] = ["StudentType"],
        ["trangthai"] = ["Status"],
        ["status"] = ["Status"],
        ["diachi"] = ["Address"],
        ["address"] = ["Address"],
        ["tenphuhuynh"] = ["ParentName"],
        ["parentname"] = ["ParentName"],
        ["sdtphuhuynh"] = ["ParentPhone"],
        ["parentphone"] = ["ParentPhone"],
    };

    public async Task<List<StudentExcelModel>> ImportStudentsAsync(Stream fileStream)
    {
        return await ImportAsync<StudentExcelModel>(fileStream);
    }

    public Task<List<StudentExcelModel>> ReadStudentsAsync(Stream fileStream) => ImportStudentsAsync(fileStream);

    public async Task<bool> ValidateStudentFileAsync(Stream fileStream)
    {
        try
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage(fileStream);
            return package.Workbook.Worksheets.Any();
        }
        catch
        {
            return false;
        }
    }
}
