namespace EduPay.Infrastructure.Logging;

/// <summary>
/// Implementation của IAppLogger sử dụng Serilog.
/// </summary>
public class AppLogger<T> : IAppLogger<T>
{
    private readonly Serilog.ILogger _logger;

    public AppLogger()
    {
        _logger = Serilog.Log.ForContext<T>();
    }

    public void Information(string message, params object[] args)
    {
        _logger.Information(message, args);
    }

    public void Warning(string message, params object[] args)
    {
        _logger.Warning(message, args);
    }

    public void Error(string message, params object[] args)
    {
        _logger.Error(message, args);
    }

    public void Error(Exception exception, string message, params object[] args)
    {
        _logger.Error(exception, message, args);
    }

    public void Debug(string message, params object[] args)
    {
        _logger.Debug(message, args);
    }

    public void Trace(string message, params object[] args)
    {
        _logger.Debug(message, args);
    }
}