namespace EduPay.Domain.Enums
{
    /// Enum định nghĩa các loại OTP trong hệ thống
    /// Dùng để phân biệt OTP thuộc luồng nào (đăng ký, quên mật khẩu, xoá tài khoản,...)
    public enum OtpType
    {
        /// OTP dùng cho đăng ký tài khoản
        Register = 1,

        /// OTP dùng cho quên mật khẩu (reset password)
        ForgotPassword = 2,

        /// OTP dùng để xác nhận xoá tài khoản
        DeleteAccount = 3,

        /// OTP dùng để đổi mật khẩu (khi user đã đăng nhập)
        ChangePassword = 4
    }
}