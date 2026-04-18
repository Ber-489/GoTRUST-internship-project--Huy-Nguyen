namespace Api.Endpoints.Students;

public class ImportStudentsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/students/import", async (
            IFormFile file,
            ISender sender,
            IExcelImportService excelImportService,
            IStudentCsvImportService studentCsvImportService,
            HttpRequest request,
            CancellationToken cancellationToken) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("File is required");

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls" && extension != ".csv")
                return Results.BadRequest("Chỉ hỗ trợ file Excel hoặc CSV (.xlsx, .xls, .csv)");

            List<EduPay.Application.Common.Models.StudentExcelModel> students;
            if (extension == ".csv")
            {
                var (data, errors) = await studentCsvImportService.ImportStudentsAsync(file, cancellationToken);
                if (errors.Count > 0)
                {
                    return Results.BadRequest(string.Join("; ", errors));
                }

                students = data;
            }
            else
            {
                await using var stream = file.OpenReadStream();
                students = await excelImportService.ReadStudentsAsync(stream);
            }

            if (students == null || students.Count == 0)
                return Results.BadRequest("Tệp không có dữ liệu hợp lệ");

            var academicYearId = Guid.TryParse(request.Form["academicYearId"].ToString(), out var aid) ? aid : (Guid?)null;
            var classId = Guid.TryParse(request.Form["classId"].ToString(), out var cid) ? cid : (Guid?)null;
            var branchId = Guid.TryParse(request.Form["branchId"].ToString(), out var bid) ? bid : (Guid?)null;

            var command = new ImportStudentCommand(students)
            {
                AcademicYearId = academicYearId,
                ClassId = classId,
                BranchId = branchId
            };
            var result = await sender.Send(command, cancellationToken);

            return Results.Ok(new
            {
                imported = result,
                message = $"Nhập tệp thành công {result} học sinh."
            });
        })
        .DisableAntiforgery()
        .WithName("ImportStudents")
        .WithTags("Students")
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .RequireAuthorization();
    }
}
