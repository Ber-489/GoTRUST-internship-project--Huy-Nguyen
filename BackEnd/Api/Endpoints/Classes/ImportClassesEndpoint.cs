namespace EduPay.Api.Endpoints.Classes;

public class ImportClassesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/classes");

        static async Task<IResult> HandleImportAsync(HttpRequest request, ISender sender)
        {
            if (!request.HasFormContentType)
            {
                return Results.BadRequest("Request must be form-data");
            }

            var form = await request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();

            if (file == null || file.Length == 0)
            {
                return Results.BadRequest("File is required");
            }
            if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return Results.BadRequest("Chỉ hỗ trợ tệp .csv cho chức năng import lớp.");
            }

            var branchId = Guid.TryParse(form["branchId"].ToString(), out var bid) ? bid : Guid.Empty;
            var gradeId = Guid.TryParse(form["gradeId"].ToString(), out var gid) ? gid : Guid.Empty;
            var academicYearId = Guid.TryParse(form["academicYearId"].ToString(), out var aid) ? aid : Guid.Empty;

            var command = new ImportClassCommand { File = file, BranchId = branchId, GradeId = gradeId, AcademicYearId = academicYearId };
            var result = await sender.Send(command);

            return Results.Ok(new
            {
                message = $"Nhập tệp thành công {result} lớp học.",
                imported = result
            });
        }

        group.MapPost("/import", HandleImportAsync)
        .WithTags("Classes")
        .DisableAntiforgery()
        .RequireAuthorization();

        group.MapPost("/import-csv", HandleImportAsync)
        .WithTags("Classes")
        .DisableAntiforgery()
        .RequireAuthorization();
    }
}
