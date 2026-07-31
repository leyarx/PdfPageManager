using System;

namespace PdfPageManager.Services
{
    /// <summary>
    /// Wraps Datalogics.PDFL.Library, the process-wide handle APDFL requires before any
    /// Document/Page work can happen. Exactly one instance should exist for the app's lifetime.
    /// </summary>
    public interface IPdfLibraryService : IDisposable
    {
        void Initialize();
        void SetLicenseKey(string licenseKey);
    }
}
