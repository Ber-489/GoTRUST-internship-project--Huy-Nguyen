namespace EduPay.Application.Common.Logging;

/// Abstraction cho logging (wrap Serilog).
/// Dùng trong Application layer để không phụ thuộc trực tiếp vào Serilog.
/// <typeparam name="T">Class đang sử dụng logger (for context)</typeparam>
public interface IAppLogger<T>
{
    /// Log thông tin (Information)
    void Information(string message, params object[] args);

    /// Log cảnh báo (Warning)
    void Warning(string message, params object[] args);

    /// Log lỗi (Error)
    void Error(string message, params object[] args);

    /// Log lỗi kèm Exception
    void Error(Exception exception, string message, params object[] args);

    /// Log debug (chỉ dùng dev)
    void Debug(string message, params object[] args);

    /// Log trace (chi tiết hơn debug)
    void Trace(string message, params object[] args);
}