namespace EduPay.Infrastructure.Services;

/// Map cột CSV vào <see cref="ClassCsvModel"/>.
public sealed class ClassCsvModelMap : ClassMap<ClassCsvModel>
{
    public ClassCsvModelMap()
    {
        Map(m => m.ClassName).Name("Lớp*", "Lớp", "ClassName");
        Map(m => m.ClassCode).Name("Mã lớp*", "Mã lớp", "ClassCode");
        Map(m => m.GradeLevel).Name("Khối*", "Khối", "GradeLevel");
        Map(m => m.HomeroomTeacherName).Name("GVCN", "HomeroomTeacherName").Optional();
    }
}
