using System;
using System.Collections.Generic;
using System.IO;
using Datalogics.PDFL;

namespace PdfPageManager.Services
{
    public class PdfDocumentCache : IPdfDocumentCache
    {
        /// <summary>LibraryException.ErrorCode raised when a document needs a (correct) open password.</summary>
        private const int NeedPasswordErrorCode = 1073938471;

        /// <summary>Permissions a source document must grant so its pages can be copied into the output.</summary>
        private const PermissionRequestOperation RequiredEditOps =
            PermissionRequestOperation.Export | PermissionRequestOperation.Copy;

        private readonly IPasswordPromptService _passwordPrompt;
        private readonly Dictionary<string, Document> _openDocuments = new(StringComparer.OrdinalIgnoreCase);

        // Kept after Close() so a file reopened in the same session (e.g. after Save) is not prompted again.
        private readonly Dictionary<string, PdfSecurityInfo> _security = new(StringComparer.OrdinalIgnoreCase);

        public PdfDocumentCache(IPasswordPromptService passwordPrompt)
        {
            _passwordPrompt = passwordPrompt;
        }

        public Document GetOrOpen(string filePath)
        {
            var fullPath = System.IO.Path.GetFullPath(filePath);
            if (_openDocuments.TryGetValue(fullPath, out var existing)) return existing;

            var document = OpenWithPasswords(fullPath);
            _openDocuments[fullPath] = document;
            return document;
        }

        private Document OpenWithPasswords(string fullPath)
        {
            _security.TryGetValue(fullPath, out var known);

            // 1. Try silently: known open password first, otherwise no password.
            string? userPassword = null;
            Document? document = null;
            if (known?.UserPassword != null)
            {
                document = TryOpen(fullPath, known.UserPassword);
                if (document != null) userPassword = known.UserPassword;
            }
            document ??= TryOpen(fullPath, null);
            var needsOpenPassword = document == null;

            var initiallyRestricted = false;
            if (document != null && !CanEdit(document))
            {
                initiallyRestricted = true;
                if (known?.OwnerPassword != null && document.PermRequest(known.OwnerPassword, RequiredEditOps))
                {
                    Remember(fullPath, document, true, userPassword, known.OwnerPassword);
                    return document;
                }
            }

            if (document != null && !initiallyRestricted)
            {
                Remember(fullPath, document, userPassword != null, userPassword, known?.OwnerPassword);
                return document;
            }

            // 2. Protected: ask for both passwords in one dialog until they work or the user cancels.
            var fileName = System.IO.Path.GetFileName(fullPath);
            string? ownerPassword = null;
            string? error = null;
            while (true)
            {
                var passwords = _passwordPrompt.PromptPasswords(fileName, document == null, error);
                if (passwords == null)
                {
                    document?.Dispose();
                    throw new OperationCanceledException($"Opening '{fileName}' was cancelled.");
                }

                if (document == null)
                {
                    // The owner password also opens a PDF, so fall back to the permissions field.
                    var candidate = passwords.OpenPassword ?? passwords.PermissionsPassword;
                    if (candidate == null) { error = "Enter the password to open this file."; continue; }

                    document = TryOpen(fullPath, candidate);
                    if (document == null) { error = "Incorrect open password."; continue; }
                    userPassword = candidate;

                    if (CanEdit(document))
                    {
                        // Either no edit restriction, or the candidate was the owner password.
                        ownerPassword = passwords.PermissionsPassword
                            ?? (passwords.OpenPassword == null ? candidate : null);
                        break;
                    }
                    initiallyRestricted = true;
                }

                var permissionsPassword = passwords.PermissionsPassword;
                if (permissionsPassword != null && document.PermRequest(permissionsPassword, RequiredEditOps))
                {
                    ownerPassword = permissionsPassword;
                    break;
                }

                error = permissionsPassword == null
                    ? "This file restricts editing. Enter the permissions password."
                    : "Incorrect permissions password.";
            }

            Remember(fullPath, document, needsOpenPassword || initiallyRestricted, userPassword, ownerPassword);
            return document;
        }

        private void Remember(string fullPath, Document document, bool isEncrypted, string? userPassword, string? ownerPassword) =>
            _security[fullPath] = new PdfSecurityInfo(isEncrypted, userPassword, ownerPassword, document.PermissionFlags);

        private static bool CanEdit(Document document) => document.PermRequest(RequiredEditOps);

        /// <summary>Returns null when the password is missing or wrong; other errors propagate.</summary>
        private static Document? TryOpen(string fullPath, string? password)
        {
            try
            {
                return password == null
                    ? new Document(fullPath)
                    : new Document(fullPath, password, PermissionRequestOperation.Open, false);
            }
            catch (LibraryException ex) when (ex.ErrorCode == NeedPasswordErrorCode)
            {
                return null;
            }
        }

        public bool IsOpen(string filePath) => _openDocuments.ContainsKey(System.IO.Path.GetFullPath(filePath));

        public PdfSecurityInfo? GetSecurity(string filePath) =>
            _security.TryGetValue(System.IO.Path.GetFullPath(filePath), out var info) ? info : null;

        public void TransferSecurity(string fromPath, string toPath)
        {
            var from = System.IO.Path.GetFullPath(fromPath);
            var to = System.IO.Path.GetFullPath(toPath);
            if (_security.TryGetValue(from, out var info)) _security[to] = info;
            else _security.Remove(to);
        }

        public void Close(string filePath)
        {
            var fullPath = System.IO.Path.GetFullPath(filePath);
            if (!_openDocuments.TryGetValue(fullPath, out var document)) return;

            document.Dispose(); // releases the file lock on filePath
            _openDocuments.Remove(fullPath);
        }

        public void CloseAll()
        {
            foreach (var document in _openDocuments.Values)
                document.Dispose();
            _openDocuments.Clear();
        }

        public void Dispose() => CloseAll();
    }
}
