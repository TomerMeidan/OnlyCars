namespace OnlyCars.Application.Common;

/// <summary>
/// An email the provider refused (NOT-2). Carries the provider's status code only, never its reply text, which can repeat the
/// address; so the status is safe to log and says why it failed (e.g. MailboxUnavailable for an address that doesn't exist).
/// </summary>
public sealed class EmailSendException(string status) : Exception($"Email send failed: {status}.")
{
    public string Status { get; } = status;
}
