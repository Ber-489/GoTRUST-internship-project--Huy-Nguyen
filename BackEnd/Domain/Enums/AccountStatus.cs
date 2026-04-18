namespace EduPay.Domain.Enums
{
    /// Trạng thái tài khoản trong hệ thống
    public enum AccountStatus
    {
        /// Tài khoản đang hoạt động bình thường
        Active = 1,

        /// Tài khoản chưa được kích hoạt (chưa verify OTP)
        Pending = 2,

        /// Tài khoản đã bị khóa (do vi phạm hoặc admin khóa)
        Locked = 3,

        /// Tài khoản đã bị xóa mềm (soft delete)
        Deleted = 4
    }
}