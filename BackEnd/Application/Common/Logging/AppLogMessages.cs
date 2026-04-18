namespace EduPay.Application.Common.Logging;

/// Centralized log message templates for the whole application.
public static class AppLogMessages
{
    // ===================== AUTH =====================

    public const string Auth_Login_Success =
        "User {UserId} logged in successfully";

    public const string Auth_Login_Failed =
        "Login failed for email/phone {Identifier}";

    public const string Auth_RefreshToken_Success =
        "Refresh token success for user {UserId}";

    public const string Auth_Logout =
        "User {UserId} logged out";

    public const string Auth_SendOtp =
        "OTP sent to {Identifier} for {OtpType}";

    public const string Auth_VerifyOtp_Success =
        "OTP verified successfully for {Identifier}";

    public const string Auth_VerifyOtp_Failed =
        "OTP verification failed for {Identifier}";


    // ===================== STUDENT =====================

    public const string Student_Create_Success =
        "Created student {StudentId} - {StudentCode}";

    public const string Student_Update_Success =
        "Updated student {StudentId}";

    public const string Student_Delete_Success =
        "Deleted student {StudentId}";

    public const string Student_DeleteBulk_Success =
        "Deleted {Count} students";

    public const string Student_Get_List =
        "Fetching student list with page {Page} and search '{Search}'";

    public const string Student_Get_ById =
        "Fetching student detail {StudentId}";

    public const string Student_Import_Start =
        "Start importing students from file";

    public const string Student_Import_Success =
        "Imported {Count} students successfully";


    // ===================== CLASS =====================

    public const string Class_Create_Success =
        "Created class {ClassId} - {ClassName}";

    public const string Class_Update_Success =
        "Updated class {ClassId}";

    public const string Class_Delete_Success =
        "Deleted class {ClassId}";

    public const string Class_Get_List =
        "Fetching class list";

    public const string Class_Get_ById =
        "Fetching class detail {ClassId}";

    public const string Class_Import_Start =
        "Start importing classes from CSV";

    public const string Class_Import_Success =
        "Imported {Count} classes successfully";


    // ===================== SCHOOL =====================

    public const string School_Get =
        "Fetching school information";

    public const string School_Update =
        "Updating school information";

    public const string Branch_Create =
        "Created branch {BranchId}";

    public const string Branch_Update =
        "Updated branch {BranchId}";

    public const string Branch_Delete =
        "Deleted branch {BranchId}";

    public const string Branch_Get_List =
        "Fetching branch list";


    // ===================== REPORT =====================

    public const string Report_Get =
        "Fetching reports";

    public const string Report_Export =
        "Exporting report {ReportType}";


    // ===================== SYSTEM =====================

    public const string System_Error =
        "An error occurred: {ErrorMessage}";

    public const string System_Exception =
        "Unhandled exception: {Exception}";

    public const string System_Validation_Failed =
        "Validation failed: {Errors}";

    public const string System_Request_Started =
        "Handling request {RequestName}";

    public const string System_Request_Finished =
        "Finished request {RequestName}";
}