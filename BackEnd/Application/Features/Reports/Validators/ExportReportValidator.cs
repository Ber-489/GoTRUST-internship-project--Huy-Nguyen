namespace EduPay.Application.Features.Reports.Validators
{
    /// Validator cho ExportReportCommand
    /// Kiểm tra dữ liệu đầu vào trước khi export báo cáo
    public class ExportReportValidator : AbstractValidator<ExportReportCommand>
    {
        public ExportReportValidator()
        {
            // Report Type (students, teachers, classes...)
            RuleFor(x => x.ReportType)
                .NotEmpty()
                .WithMessage("Loại báo cáo không được để trống.")
                .Must(BeValidReportType)
                .WithMessage("Loại báo cáo không hợp lệ.");

            // Format (pdf, excel...)
            RuleFor(x => x.Format)
                .NotEmpty()
                .WithMessage("Định dạng xuất không được để trống.")
                .Must(BeValidFormat)
                .WithMessage("Định dạng xuất không hợp lệ. Chỉ hỗ trợ PDF hoặc Excel.");

            // Academic Year Id, Grade Id, Class Id (optional - nếu có phải khác Empty)
            RuleFor(x => x.AcademicYearId)
                .Must(id => !id.HasValue || id.Value != Guid.Empty)
                .When(x => x.AcademicYearId.HasValue)
                .WithMessage("AcademicYearId không hợp lệ.");

            RuleFor(x => x.GradeId)
                .Must(id => !id.HasValue || id.Value != Guid.Empty)
                .When(x => x.GradeId.HasValue)
                .WithMessage("GradeId không hợp lệ.");

            RuleFor(x => x.ClassId)
                .Must(id => !id.HasValue || id.Value != Guid.Empty)
                .When(x => x.ClassId.HasValue)
                .WithMessage("ClassId không hợp lệ.");

            // Status (optional)
            RuleFor(x => x.Status)
                .MaximumLength(50)
                .When(x => !string.IsNullOrEmpty(x.Status))
                .WithMessage("Trạng thái không được vượt quá 50 ký tự.");
        }

        /// Validate loại báo cáo hợp lệ
        private bool BeValidReportType(string reportType)
        {
            var validTypes = new[] { "students", "teachers", "classes" };
            return validTypes.Contains(reportType?.ToLower());
        }

        /// Validate format export hợp lệ
        private bool BeValidFormat(string format)
        {
            var validFormats = new[] { "pdf", "excel" };
            return validFormats.Contains(format?.ToLower());
        }
    }
}