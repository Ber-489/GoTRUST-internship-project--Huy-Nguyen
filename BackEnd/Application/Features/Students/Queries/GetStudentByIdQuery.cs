namespace EduPay.Application.Features.Students.Queries
{
    /// Query dùng để lấy thông tin chi tiết của một học sinh theo Id
    public class GetStudentByIdQuery : IRequest<StudentDto>
    {
        /// Id của học sinh cần lấy
        public Guid Id { get; set; }

        public GetStudentByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}