using System.Windows;
using PdfPageManager.Services;
using PdfPageManager.ViewModels;

namespace PdfPageManager
{
    /// <summary>
    /// Composition root. Also owns the Datalogics.PDFL.Library instance: APDFL requires exactly
    /// one Library object alive for the lifetime of any Document/Page work, so it is created here
    /// on startup and disposed on exit rather than per-operation.
    /// </summary>
    public partial class App : Application
    {
        private PdfLibraryService? _pdfLibraryService;
        private PdfDocumentCache? _documentCache;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _pdfLibraryService = new PdfLibraryService();

            string licenseKey = null;

            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            while (true)
            {
                licenseKey = InputBox.Show("Activation", "Please enter your APDFL license key:",
                    "Get a free trial key here", "https://www.datalogics.com/adobe-pdf-library");

                if (licenseKey == null)
                {
                    Shutdown();
                }
                else if (string.IsNullOrWhiteSpace(licenseKey))
                {
                    MessageBox.Show("You entered an empty key. Please enter a key or close.");
                }
                else
                {
                    break;
                }
            }
            this.ShutdownMode = ShutdownMode.OnLastWindowClose;

            try
            {
                _pdfLibraryService.SetLicenseKey(licenseKey);
                _pdfLibraryService.Initialize();

                _documentCache = new PdfDocumentCache(new PasswordPromptService());
                IPdfRenderService renderService = new PdfRenderService();
                IPdfAssemblyService assemblyService = new PdfAssemblyService();
                IFileDialogService fileDialogService = new FileDialogService();
                IPageClipboardService clipboardService = new PageClipboardService();

                var mainViewModel = new MainViewModel(_documentCache, renderService, assemblyService, fileDialogService, clipboardService);

                var mainWindow = new MainWindow { DataContext = mainViewModel };
                MainWindow = mainWindow;
                mainWindow.Show();
            }
            catch(ApplicationException ex)
            {
                MessageBox.Show($"{ex.Message}");
                Shutdown();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _documentCache?.Dispose();     // closes every cached Datalogics Document
            _pdfLibraryService?.Dispose();  // disposes the Library last
            base.OnExit(e);
        }
    }
}
