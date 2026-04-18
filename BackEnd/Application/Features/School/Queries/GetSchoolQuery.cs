namespace EduPay.Application.Features.School.Queries
{
    /// Query lấy thông tin trường học
    public class GetSchoolQuery : IRequest<SchoolInfoDto>
    {
        /// Id của trường
        public Guid? SchoolId { get; set; }

        /// Năm học hiện tại để tính số liệu thống kê
        public Guid? AcademicYearId { get; set; }

        public GetSchoolQuery(Guid? schoolId = null, Guid? academicYearId = null)
        {
            SchoolId = schoolId;
            AcademicYearId = academicYearId;
        }
    }
}
