namespace EduPay.Infrastructure.Services;

public class StudentCsvImportService : IStudentCsvImportService
{
    private readonly ILogger<StudentCsvImportService> _logger;

    public StudentCsvImportService(ILogger<StudentCsvImportService> logger)
    {
        _logger = logger;
    }

    public async Task<List<StudentExcelModel>> ReadStudentsAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        await using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        using var csv = new CsvReader(reader, GetCsvConfig());
        csv.Context.RegisterClassMap<StudentCsvModelMap>();
        var list = new List<StudentExcelModel>();

        await foreach (var record in csv.GetRecordsAsync<StudentExcelModel>(cancellationToken))
        {
            list.Add(record);
        }

        _logger.LogInformation("Read {Count} student records from CSV", list.Count);
        return list;
    }

    public Task<List<string>> ValidateStudentsAsync(List<StudentExcelModel> models, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();

        for (var i = 0; i < models.Count; i++)
        {
            var row = i + 2;
            var student = models[i];

            if (string.IsNullOrWhiteSpace(student.StudentCode)) errors.Add($"Dòng {row}: Thiếu mã học sinh");
            if (string.IsNullOrWhiteSpace(student.FullName)) errors.Add($"Dòng {row}: Thiếu họ và tên");
            if (string.IsNullOrWhiteSpace(student.Gender)) errors.Add($"Dòng {row}: Thiếu giới tính");
            if (student.DateOfBirth == default) errors.Add($"Dòng {row}: Thiếu ngày sinh");
            if (string.IsNullOrWhiteSpace(student.ClassName)) errors.Add($"Dòng {row}: Thiếu lớp");
        }

        return Task.FromResult(errors);
    }

    public async Task<(List<StudentExcelModel> Data, List<string> Errors)> ImportStudentsAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var data = await ReadStudentsAsync(file, cancellationToken);
        var errors = await ValidateStudentsAsync(data, cancellationToken);
        return (data, errors);
    }

    private static CsvConfiguration GetCsvConfig()
    {
        return new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            IgnoreBlankLines = true,
            MissingFieldFound = null,
            HeaderValidated = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim,
        };
    }
}
