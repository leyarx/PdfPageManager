using Datalogics.PDFL;

namespace PdfPageManager.Services
{
    /// <summary>Passwords entered by the user for one protected PDF. Either may be null/empty.</summary>
    public record PdfPasswords(string? OpenPassword, string? PermissionsPassword);

    /// <summary>
    /// Security state remembered per file for the app session (in memory only), so a file is only
    /// prompted for once and Save can re-apply the same protection to the output.
    /// </summary>
    public record PdfSecurityInfo(bool IsEncrypted, string? UserPassword, string? OwnerPassword, PermissionFlags Flags);

    /// <summary>
    /// Asks the user for both passwords of a protected PDF in a single dialog: the open (user)
    /// password and the permissions (owner) password needed to edit/extract pages.
    /// </summary>
    public interface IPasswordPromptService
    {
        /// <param name="fileName">File name shown in the dialog.</param>
        /// <param name="openPasswordRequired">Show the "Password to open" field.</param>
        /// <param name="errorMessage">Optional error from the previous attempt.</param>
        /// <returns>The entered passwords, or null when the user cancels.</returns>
        PdfPasswords? PromptPasswords(string fileName, bool openPasswordRequired, string? errorMessage);
    }
}
