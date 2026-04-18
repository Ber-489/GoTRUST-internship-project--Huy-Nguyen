namespace EduPay.Domain.Constants;

/// Centralized error codes for the whole system.
/// Use these codes for consistent API responses, logging, and debugging.
public static class ErrorCodes
{
    // =========================
    // COMMON (1000 - 1999)
    // =========================
    public const string UNKNOWN_ERROR = "ERR_1000";
    public const string INVALID_REQUEST = "ERR_1001";
    public const string UNAUTHORIZED = "ERR_1002";
    public const string FORBIDDEN = "ERR_1003";
    public const string NOT_FOUND = "ERR_1004";
    public const string VALIDATION_FAILED = "ERR_1005";

    // =========================
    // AUTH (2000 - 2999)
    // =========================
    public const string INVALID_CREDENTIALS = "ERR_2000";
    public const string ACCOUNT_NOT_FOUND = "ERR_2001";
    public const string ACCOUNT_LOCKED = "ERR_2002";
    public const string TOKEN_EXPIRED = "ERR_2003";
    public const string INVALID_TOKEN = "ERR_2004";
    public const string REFRESH_TOKEN_INVALID = "ERR_2005";

    // =========================
    // OTP (3000 - 3999)
    // =========================
    public const string OTP_NOT_FOUND = "ERR_3000";
    public const string OTP_INVALID = "ERR_3001";
    public const string OTP_EXPIRED = "ERR_3002";
    public const string OTP_MAX_ATTEMPTS = "ERR_3003";

    // =========================
    // ACCOUNT (4000 - 4999)
    // =========================
    public const string ACCOUNT_ALREADY_EXISTS = "ERR_4000";
    public const string ACCOUNT_DELETE_FAILED = "ERR_4001";

    // =========================
    // USER (5000 - 5999)
    // =========================
    public const string USER_NOT_FOUND = "ERR_5000";

    // =========================
    // STUDENT (6000 - 6999)
    // =========================
    public const string STUDENT_NOT_FOUND = "ERR_6000";
    public const string STUDENT_ALREADY_EXISTS = "ERR_6001";
    public const string STUDENT_IMPORT_FAILED = "ERR_6002";

    // =========================
    // CLASS (7000 - 7999)
    // =========================
    public const string CLASS_NOT_FOUND = "ERR_7000";
    public const string CLASS_HAS_STUDENTS = "ERR_7003";
    public const string CLASS_ALREADY_EXISTS = "ERR_7001";
    public const string CLASS_IMPORT_FAILED = "ERR_7002";

    // =========================
    // SCHOOL (8000 - 8999)
    // =========================
    public const string SCHOOL_NOT_FOUND = "ERR_8000";
    public const string BRANCH_NOT_FOUND = "ERR_8001";

    // =========================
    // FILE / IMPORT / EXPORT (9000 - 9999)
    // =========================
    public const string REPORT_EXPORT_FAILED = "ERR_9003";
    public const string FILE_INVALID = "ERR_9000";
    public const string FILE_INVALID_FORMAT = "ERR_9000";
    public const string FILE_TOO_LARGE = "ERR_9001";
    public const string EXPORT_FAILED = "ERR_9002";
}