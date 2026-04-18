namespace EduPay.Application.Features.Students.Validators
{
    /// Validator cho chức năng import danh sách học sinh từ file Excel/CSV
    public class ImportStudentValidator : AbstractValidator<IFormFile>
    {
        public ImportStudentValidator()
        {
            RuleFor(file => file)
                .NotNull()
                .WithMessage("Vui lòng chọn file để import.");

            RuleFor(file => file.Length)
                .GreaterThan(0)
                .WithMessage("File không được để trống.");

            RuleFor(file => file.Length)
                .LessThanOrEqualTo(10 * 1024 * 1024) // 10MB
                .WithMessage("Dung lượng file tối đa là 10MB.");

            RuleFor(file => file.FileName)
                .Must(HaveValidExtension)
                .WithMessage("Chỉ hỗ trợ file .xlsx, .xls hoặc .csv.");
        }

        /// Kiểm tra định dạng file hợp lệ
        private bool HaveValidExtension(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var extension = Path.GetExtension(fileName).ToLower();

            return extension == ".xlsx"
                || extension == ".xls"
                || extension == ".csv";
        }
    }
}