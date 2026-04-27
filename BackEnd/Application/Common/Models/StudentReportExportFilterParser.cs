namespace EduPay.Application.Common.Models;

public static class StudentReportExportFilterParser
{
    public static StudentReportExportFilter FromReportUrl(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new StudentReportExportFilter();

        var queryIndex = raw.IndexOf('?');
        if (queryIndex < 0 || queryIndex == raw.Length - 1)
            return new StudentReportExportFilter();

        var values = raw[(queryIndex + 1)..]
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('=', 2))
            .Where(part => part.Length == 2)
            .ToDictionary(
                part => Uri.UnescapeDataString(part[0]),
                part => Uri.UnescapeDataString(part[1]),
                StringComparer.OrdinalIgnoreCase);

        return new StudentReportExportFilter(
            ParseGuid(values, "branchId"),
            ParseGuid(values, "academicYearId"),
            ParseGuid(values, "gradeId"),
            ParseGuid(values, "classId"),
            values.TryGetValue("status", out var status) && !string.IsNullOrWhiteSpace(status)
                ? status
                : null);
    }

    private static Guid? ParseGuid(IReadOnlyDictionary<string, string> values, string key)
        => values.TryGetValue(key, out var raw)
           && Guid.TryParse(raw, out var guid)
            ? guid
            : null;
}
