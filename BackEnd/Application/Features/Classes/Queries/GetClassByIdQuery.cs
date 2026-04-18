namespace EduPay.Application.Features.Classes.Queries
{
    /// Query lấy thông tin chi tiết 1 lớp học theo Id
    public class GetClassByIdQuery : IRequest<ClassDto>
    {
        /// Id của lớp học
        public Guid Id { get; set; }

        public GetClassByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}