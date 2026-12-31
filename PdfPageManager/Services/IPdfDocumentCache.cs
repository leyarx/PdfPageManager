using System;
using Datalogics.PDFL;

namespace PdfPageManager.Services
{
    /// <summary>
    /// Keeps at most one open Datalogics.PDFL.Document per file path for the app's lifetime, so
    /// PageViewModels can reference pages of a document (for rendering and later re-assembly)
    /// without repeatedly reopening the same PDF from disk.
    /// </summary>
    public interface IPdfDocumentCache : IDisposable
    {
        /// <summary>
        /// Opens (or returns the cached) document. For protected files the user is asked for the
        /// open and permissions passwords; throws OperationCanceledException if they cancel.
        /// </summary>
        Document GetOrOpen(string filePath);
        bool IsOpen(string filePath);

        /// <summary>Protection of a file opened this session (passwords + permission flags), or null.</summary>
        PdfSecurityInfo? GetSecurity(string filePath);

        /// <summary>Copies remembered protection from one path to another (after Save As).</summary>
        void TransferSecurity(string fromPath, string toPath);
        void Close(string filePath);
        void CloseAll();
    }
}
