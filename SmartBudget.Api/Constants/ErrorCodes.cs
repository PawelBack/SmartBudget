namespace SmartBudget.Api.Constants;

// Error code constants used across API responses
public static class ErrorCodes
{
    public const string AuthEmailInUse = "AUTH_EMAIL_IN_USE";
    public const string AuthInvalidCredentials = "AUTH_INVALID_CREDENTIALS";
    public const string CategoryNotFound = "CATEGORY_NOT_FOUND";
    public const string CategotyNameRequired = "CATEGORY_NAME_REQUIRED";
    public const string CategoryInvalidColor = "CATEGORY_INVALID_COLOR";
    public const string CategoryInUse = "CATEGORY_IN_USE";
    public const string CategotyTypeLocked = "CATEGORY_TYPE_LOCKED";
    public const string TransactionNotFound = "TRANSACTION_NOT_FOUND";
    public const string TransactionInvalidAmount = "TRANSACTION_INVALID_AMOUNT";
    public const string TransactionCategoryInvalid = "TRANSACTION_CATEGORY_INVALID";
    public const string InvalidDateRange = "INVALID_DATE_RANGE";
    public const string EmailNotConfirmed = "AUTH_EMAIL_NOT_CONFIRMED";
    public const string InvalidVerificationCode = "AUTH_INVALID_VERIFICATION_CODE";
}