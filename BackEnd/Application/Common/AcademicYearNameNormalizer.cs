namespace EduPay.Application.Common;

/// <summary>Chuẩn hóa tên năm học dạng YYYY-YYYY (ví dụ "2024 - 2025" → "2024-2025").</summary>
public static partial class AcademicYearNameNormalizer
{
    [GeneratedRegex(@"^\s*(\d{4})\s*[-–—]\s*(\d{4})\s*$", RegexOptions.CultureInvariant)]
    private static partial Regex YearPairPattern();

    /// <summary>Trả về tên đã chuẩn hóa; nếu không khớp dạng hai năm 4 chữ số thì trim và thay dấu gạch dài bằng '-'.</summary>
    public static string Normalize(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        var trimmed = name.Trim();
        var m = YearPairPattern().Match(trimmed);
        if (m.Success)
            return $"{m.Groups[1].Value}-{m.Groups[2].Value}";

        var unified = trimmed.Replace('–', '-').Replace('—', '-');
        var parts = unified.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length >= 2
            && parts[0].Length == 4
            && parts[^1].Length == 4
            && int.TryParse(parts[0], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out _)
            && int.TryParse(parts[^1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out _))
        {
            return $"{parts[0]}-{parts[^1]}";
        }

        return Regex.Replace(unified, @"\s+", " ");
    }
}
