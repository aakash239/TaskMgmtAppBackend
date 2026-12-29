namespace TaskManagement.Core.Enums;

public enum ExternalLoginStatus
{
    Success,
    InvalidCredential,
    InvalidNonce,
    AccountNotFound,
    AccountInactive,
    PasswordRequired,
    InvalidPassword,
    AccountLinkConflict,
    EmailNotVerified
}