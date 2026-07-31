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
        Document GetOrOpen(string filePath);
        bool IsOpen(string filePath);
        void Close(string filePath);
        void CloseAll();
    }
}
