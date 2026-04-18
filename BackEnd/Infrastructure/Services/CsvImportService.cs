namespace EduPay.Infrastructure.Services;

public class CsvImportService : ICsvImportService
{
    private readonly ILogger<CsvImportService> _logger;

    public CsvImportService(ILogger<CsvImportService> logger)
    {
        _logger = logger;
    }

    public async Task<List<ClassCsvModel>> ReadClassesAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            var raw = await reader.ReadToEndAsync(cancellationToken);
            var lines = raw
                .Replace("\r\n", "\n", StringComparison.Ordinal)
                .Split('\n')
                .Select(x => x.TrimEnd('\r'))
                .ToList();

            if (!TryFindHeaderRow(lines, out var headerRow, out var delimiter))
            {
                throw new InvalidOperationException("Không tìm thấy dòng header hợp lệ. Vui lòng dùng đúng mẫu CSV của hệ thống.");
            }

            var normalizedCsv = string.Join('\n', lines.Skip(headerRow));
            using var normalizedReader = new StringReader(normalizedCsv);
            using var csv = new CsvReader(normalizedReader, GetCsvConfig(delimiter));
            csv.Context.RegisterClassMap<ClassCsvModelMap>();
            var list = new List<ClassCsvModel>();
            await foreach (var record in csv.GetRecordsAsync<ClassCsvModel>(cancellationToken))
            {
                if (!IsBlankClassRow(record))
                    list.Add(record);
            }
            _logger.LogInformation("Read {Count} class records from CSV", list.Count);
            return list;
        }
        catch (TypeConverterException ex)
        {
            throw new InvalidOperationException(
                $"Tệp CSV không đúng định dạng. Giá trị ở cột Khối* phải là số từ 1 đến 12 (dòng {ex.Context?.Parser?.Row ?? 0}).",
                ex);
        }
        catch (HeaderValidationException ex)
        {
            throw new InvalidOperationException(
                "Header tệp CSV không hợp lệ. Vui lòng dùng mẫu với các cột: Lớp*, Mã lớp*, Khối*, GVCN.",
                ex);
        }
        catch (ReaderException ex)
        {
            throw new InvalidOperationException("Không đọc được tệp CSV. Vui lòng kiểm tra định dạng và thử lại.", ex);
        }
    }

    public Task<List<string>> ValidateClassesAsync(List<ClassCsvModel> models, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        for (var i = 0; i < models.Count; i++)
        {
            var m = models[i];
            var line = i + 2;
            // Chỉ bắt buộc các cột có dấu * trong mẫu (Lớp*, Mã lớp*, Khối*). GVCN / Chi nhánh để trống được.
            if (string.IsNullOrWhiteSpace(m.ClassName))
                errors.Add($"Dòng {line}: Thiếu tên lớp (cột Lớp*)");
            if (string.IsNullOrWhiteSpace(m.ClassCode))
                errors.Add($"Dòng {line}: Thiếu mã lớp (cột Mã lớp*)");
            if (m.GradeLevel < 1 || m.GradeLevel > 12)
                errors.Add($"Dòng {line}: Khối lớp bắt buộc và phải từ 1 đến 12 (cột Khối*)");
        }
        return Task.FromResult(errors);
    }

    public async Task<(List<ClassCsvModel> Data, List<string> Errors)> ImportClassesAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var data = await ReadClassesAsync(file, cancellationToken);
        var errors = await ValidateClassesAsync(data, cancellationToken);
        return (data, errors);
    }

    private static CsvConfiguration GetCsvConfig(string delimiter)
    {
        return new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = delimiter,
            HasHeaderRecord = true,
            IgnoreBlankLines = true,
            MissingFieldFound = null,
            HeaderValidated = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim,
        };
    }

    private static bool TryFindHeaderRow(IReadOnlyList<string> lines, out int headerRowIndex, out string delimiter)
    {
        headerRowIndex = -1;
        delimiter = ",";
        var delimiters = new[] { ",", ";", "\t", "|" };

        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            foreach (var d in delimiters)
            {
                var cells = line.Split(d).Select(NormalizeHeaderCell).Where(x => x.Length > 0).ToArray();
                if (cells.Length < 3)
                {
                    continue;
                }

                var hasClassName = cells.Contains("lop*") || cells.Contains("lop") || cells.Contains("classname");
                var hasClassCode = cells.Contains("malop*") || cells.Contains("malop") || cells.Contains("classcode");
                var hasGrade = cells.Contains("khoi*") || cells.Contains("khoi") || cells.Contains("gradelevel");
                if (hasClassName && hasClassCode && hasGrade)
                {
                    headerRowIndex = i;
                    delimiter = d;
                    return true;
                }
            }
        }

        return false;
    }

    private static string NormalizeHeaderCell(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var cleaned = value
            .Trim()
            .Trim('"')
            .Replace("\uFEFF", string.Empty, StringComparison.Ordinal) // BOM
            .Replace('\u00A0', ' '); // non-breaking space

        // Unicode normalize + strip diacritics so "Lớp*", "Lop*", "LỚP*" all map consistently.
        var decomposed = cleaned.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            var c = char.ToLowerInvariant(ch switch
            {
                'đ' => 'd',
                'Đ' => 'd',
                _ => ch
            });

            // Keep only letters/digits/* to avoid punctuation or hidden separators.
            if (char.IsLetterOrDigit(c) || c == '*')
            {
                builder.Append(c);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Bỏ dòng không có dữ liệu (ô trống / 0 mặc định từ CSV). Khối 1–12 nhưng thiếu tên vẫn không coi là blank.</summary>
    private static bool IsBlankClassRow(ClassCsvModel m) =>
        string.IsNullOrWhiteSpace(m.ClassName)
        && string.IsNullOrWhiteSpace(m.ClassCode)
        && string.IsNullOrWhiteSpace(m.HomeroomTeacherName)
        && string.IsNullOrWhiteSpace(m.BranchName)
        && m.GradeLevel == 0;
}
