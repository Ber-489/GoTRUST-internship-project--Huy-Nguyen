namespace EduPay.Application.Features.School.Queries
{
    /// Query lấy thông tin trường học
    public class GetSchoolQuery : IRequest<SchoolInfoDto>
    {
        /// Id của hệ thống trường (school root)
        public Guid? SchoolId { get; set; }

        /// Không còn ảnh hưởng payload: thẻ trường chính luôn là tenant; giữ tham số cho tương thích URL.
        public Guid? BranchId { get; set; }

        /// Năm học hiện tại để tính số liệu thống kê
        public Guid? AcademicYearId { get; set; }

        public GetSchoolQuery(Guid? schoolId = null, Guid? branchId = null, Guid? academicYearId = null)
        {
            SchoolId = schoolId;
            BranchId = branchId;
            AcademicYearId = academicYearId;
        }
    }
}
