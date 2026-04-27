namespace EduPay.Infrastructure.Reporting.StudentList;

/// Chuẩn bị dữ liệu cho báo cáo danh sách học sinh (in / PDF).
public static class StudentListReportDataLoader
{
    public static async Task<(string SchoolName, string FilterCaption, List<StudentListReportRow> Rows)> LoadAsync(
        IAppDbContext db,
        StudentReportExportFilter? filter,
        CancellationToken cancellationToken)
    {
        filter ??= new StudentReportExportFilter();

        string schoolName;
        if (filter.BranchId.HasValue)
        {
            var scopeId = filter.BranchId.Value;
            var branchName = await db.Branches.AsNoTracking()
                .Where(b => !b.IsDeleted && b.Id == scopeId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(cancellationToken);

            schoolName = !string.IsNullOrWhiteSpace(branchName)
                ? branchName
                : await ResolveDefaultSchoolNameAsync(db, cancellationToken);
        }
        else
        {
            schoolName = await ResolveDefaultSchoolNameAsync(db, cancellationToken);
        }

        var query = db.Students.AsNoTracking()
            .Include(s => s.ClassRoom)
            .Where(s => !s.IsDeleted && s.ClassRoomId != null);

        if (filter.BranchId.HasValue)
        {
            var scopeId = filter.BranchId.Value;
            query = query.Where(s => s.ClassRoom != null
                && (s.ClassRoom.BranchId == scopeId
                    || db.Branches.Any(b => b.Id == s.ClassRoom.BranchId && b.SchoolId == scopeId)));
        }

        if (filter.AcademicYearId.HasValue)
        {
            var ay = filter.AcademicYearId.Value;
            query = query.Where(s => s.ClassRoom != null && s.ClassRoom.AcademicYearId == ay);
        }

        if (filter.ClassId.HasValue)
        {
            var cid = filter.ClassId.Value;
            query = query.Where(s => s.ClassRoomId == cid);
        }

        if (filter.GradeId.HasValue)
        {
            var gl = await db.GradeLevels.AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == filter.GradeId.Value, cancellationToken);
            if (gl != null)
            {
                var m = Regex.Match(gl.Name ?? "", @"\d+");
                if (m.Success && int.TryParse(m.Value, out var gradeNum))
                    query = query.Where(s => s.ClassRoom != null && s.ClassRoom.Grade == gradeNum);
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var raw = filter.Status.Trim();
            if (Enum.TryParse<StudentStatus>(raw, true, out var st))
                query = query.Where(s => s.Status == st);
        }

        var students = await query
            .OrderBy(s => s.ClassRoom!.Grade)
            .ThenBy(s => s.ClassRoom!.Code)
            .ThenBy(s => s.FullName)
            .ToListAsync(cancellationToken);

        var rows = new List<StudentListReportRow>();
        string? lastKey = null;
        var stt = 0;

        foreach (var s in students)
        {
            var c = s.ClassRoom!;
            var key = $"{c.Grade}|{c.Code}";
            if (key != lastKey)
            {
                stt = 0;
                lastKey = key;
            }

            stt++;
            rows.Add(new StudentListReportRow
            {
                Stt = stt,
                GradeLabel = $"Khối {c.Grade}",
                ClassCode = c.Code,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                BirthDateText = s.DateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                GenderText = MapGender(s.Gender),
                ParentName = s.ParentName ?? "",
                ParentPhoneText = s.ParentPhone ?? s.PhoneNumber ?? "",
                AddressText = s.Address ?? "",
                StatusText = MapStatus(s.Status),
            });
        }

        var filterCaption = BuildFilterCaption(filter);
        return (schoolName, filterCaption, rows);
    }

    private static async Task<string> ResolveDefaultSchoolNameAsync(
        IAppDbContext db,
        CancellationToken cancellationToken)
    {
        var rootSchool = await db.Schools.AsNoTracking()
            .Where(s => !s.IsDeleted && s.IsPrimary)
            .OrderBy(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken)
            ?? await db.Schools.AsNoTracking()
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.Name)
                .FirstOrDefaultAsync(cancellationToken);

        return rootSchool?.Name ?? "Nhà trường";
    }

    private static string BuildFilterCaption(StudentReportExportFilter f)
    {
        if (!f.BranchId.HasValue && !f.AcademicYearId.HasValue && !f.GradeId.HasValue && !f.ClassId.HasValue &&
            string.IsNullOrWhiteSpace(f.Status))
            return "Tất cả";

        var parts = new List<string>();
        if (f.BranchId.HasValue) parts.Add("Theo cơ sở");
        if (f.ClassId.HasValue) parts.Add("Theo lớp");
        else if (f.GradeId.HasValue) parts.Add("Theo khối");
        if (f.AcademicYearId.HasValue) parts.Add("Theo năm học");
        if (!string.IsNullOrWhiteSpace(f.Status)) parts.Add($"Trạng thái: {f.Status}");
        return parts.Count > 0 ? string.Join(" · ", parts) : "Tất cả";
    }

    private static string MapGender(Gender g) => g switch
    {
        Gender.Male => "Nam",
        Gender.Female => "Nữ",
        _ => "Khác",
    };

    private static string MapStatus(StudentStatus s) => s switch
    {
        StudentStatus.Active => "Đang học",
        StudentStatus.Inactive => "Nghỉ học",
        StudentStatus.Suspended => "Tạm dừng",
        StudentStatus.Graduated => "Đã tốt nghiệp",
        _ => s.ToString(),
    };
}
