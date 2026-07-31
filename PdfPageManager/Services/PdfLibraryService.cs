using Datalogics.PDFL;

namespace PdfPageManager.Services
{
    public class PdfLibraryService : IPdfLibraryService
    {
        private Library? _library;

        public void SetLicenseKey(string licenseKey) => Library.LicenseKey = licenseKey;

        public void Initialize()
        {
            // Must be constructed before any Document/Page object is used, and kept alive
            // for as long as any such object is in use anywhere in the app.
            _library = new Library();
        }

        public void Dispose()
        {
            _library?.Dispose();
            _library = null;
        }
    }
}
