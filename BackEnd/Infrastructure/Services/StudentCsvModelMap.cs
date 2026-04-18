namespace EduPay.Infrastructure.Services;

/// Map header CSV học sinh (tiếng Việt/tiếng Anh, có hoặc không có dấu *) vào StudentExcelModel.
public sealed class StudentCsvModelMap : ClassMap<StudentExcelModel>
{
    public StudentCsvModelMap()
    {
        Map(x => x.StudentCode).Name("Mã học sinh*", "Mã học sinh", "StudentCode");
        Map(x => x.FullName).Name("Họ tên*", "Họ tên", "Họ và tên*", "Họ và tên", "FullName");
        Map(x => x.DateOfBirth).Name("Ngày sinh*", "Ngày sinh", "DateOfBirth");
        Map(x => x.Gender).Name("Giới tính*", "Giới tính", "Gender");
        Map(x => x.ClassCode).Name("Mã lớp*", "Mã lớp", "ClassCode");
        Map(x => x.ClassName).Name("Lớp*", "Lớp", "ClassName");
        Map(x => x.StudentType).Name("Loại học sinh*", "Loại học sinh", "StudentType");
        Map(x => x.Status).Name("Trạng thái", "Status").Optional();
        Map(x => x.Email).Name("Email", "Email đăng nhập App").Optional();
        Map(x => x.PhoneNumber).Name("Sđt", "Số điện thoại", "PhoneNumber").Optional();
        Map(x => x.Address).Name("Địa chỉ", "Address").Optional();
        Map(x => x.ParentName).Name("Tên phụ huynh", "ParentName").Optional();
        Map(x => x.ParentPhone).Name("Sđt phụ huynh", "ParentPhone").Optional();
    }
}
