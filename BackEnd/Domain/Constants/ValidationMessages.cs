namespace EduPay.Domain.Constants;

/// Centralized validation messages used across the system.
/// Helps maintain consistency and supports future localization.
public static class ValidationMessages
{
    #region Common

    public const string Required = "Trường này là bắt buộc.";
    public const string EmptyIdList = "Danh sách Id không được để trống.";
    public const string InvalidFormat = "Dữ liệu không đúng định dạng.";
    public const string MaxLength = "Độ dài không được vượt quá {0} ký tự.";
    public const string MinLength = "Độ dài phải ít nhất {0} ký tự.";
    public const string InvalidId = "Id không hợp lệ.";

    #endregion

    #region Auth

    public const string InvalidEmail = "Email không đúng định dạng.";
    public const string InvalidPhone = "Số điện thoại không hợp lệ.";
    public const string PasswordTooWeak = "Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường và số.";
    public const string PasswordNotMatch = "Mật khẩu xác nhận không khớp.";
    public const string OtpInvalid = "Mã OTP không hợp lệ.";
    public const string OtpExpired = "Mã OTP đã hết hạn.";

    #endregion

    #region Student

    public const string StudentNameRequired = "Vui lòng nhập họ tên học sinh.";
    public const string StudentDobRequired = "Vui lòng chọn ngày sinh.";
    public const string StudentClassRequired = "Vui lòng chọn lớp.";
    public const string StudentNotFound = "Không tìm thấy học sinh.";

    #endregion

    #region Teacher

    public const string TeacherNameRequired = "Vui lòng nhập họ tên giáo viên.";
    public const string TeacherCodeRequired = "Vui lòng nhập mã giáo viên.";
    public const string TeacherEmailInvalid = "Email giáo viên không hợp lệ.";
    public const string TeacherNotFound = "Không tìm thấy giáo viên.";

    #endregion

    #region Class

    public const string ClassNameRequired = "Vui lòng nhập tên lớp.";
    public const string ClassCodeRequired = "Vui lòng nhập mã lớp.";
    public const string ClassNotFound = "Không tìm thấy lớp.";

    #endregion

    #region School

    public const string SchoolNameRequired = "Vui lòng nhập tên trường.";
    public const string SchoolAddressRequired = "Vui lòng nhập địa chỉ.";
    public const string BranchNameRequired = "Vui lòng nhập tên cơ sở.";

    #endregion

    #region File Import

    public const string FileEmpty = "File không được để trống.";
    public const string FileInvalidFormat = "File không đúng định dạng.";
    public const string FileTooLarge = "Kích thước file vượt quá giới hạn cho phép.";

    #endregion
}
