namespace EduPay.Application.Features.Classes.Validators
{
    /// Validator cho ImportClassCommand (upload file CSV lớp học)
    public class ImportClassValidator : AbstractValidator<ImportClassCommand>
    {
        private readonly string[] _allowedExtensions = { ".csv", ".xlsx", ".xls" };
        private const long _maxFileSize = 10 * 1024 * 1024; // 10MB

        public ImportClassValidator()
        {
            RuleFor(x => x.File)
                .NotNull()
                .WithMessage("Vui lòng chọn file để import.");

            RuleFor(x => x.File)
                .Must(BeValidExtension)
                .WithMessage("Chỉ hỗ trợ file .csv, .xlsx, .xls.")
                .When(x => x.File != null);

            RuleFor(x => x.File)
                .Must(BeValidSize)
                .WithMessage("Dung lượng file không được vượt quá 10MB.")
                .When(x => x.File != null);
        }

        /// <summary>
        /// Kiểm tra extension file hợp lệ
        /// </summary>
        private bool BeValidExtension(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedExtensions.Contains(extension);
        }

        /// <summary>
        /// Kiểm tra kích thước file
        /// </summary>
        private bool BeValidSize(IFormFile file)
        {
            return file.Length <= _maxFileSize;
        }
    }
}