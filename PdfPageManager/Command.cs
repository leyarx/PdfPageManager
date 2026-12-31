#if !DESKTOP
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using PdfPageManager.Services;
using PdfPageManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace PdfPageManager
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    internal class Command : IExternalCommand
    {
        private PdfLibraryService? _pdfLibraryService;
        private PdfDocumentCache? _documentCache;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            var document = uiDoc.Document;

            // INFO: Exporting a PDF activates a Revit APDFL license in the current thread.
            // This way, we don't need our own license or setting the Library.LicenseKey property.
            try
            {
                var test = ExportToPdf(IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            }
            catch(SEHException) { }
            catch(Exception)
            {
                // TODO: Log exception
                return Result.Failed;
            }

            _pdfLibraryService = new PdfLibraryService();
            _pdfLibraryService.Initialize();

            _documentCache = new PdfDocumentCache(new PasswordPromptService());
            IPdfRenderService renderService = new PdfRenderService();
            IPdfAssemblyService assemblyService = new PdfAssemblyService();
            IFileDialogService fileDialogService = new FileDialogService();
            IPageClipboardService clipboardService = new PageClipboardService();

            var mainViewModel = new MainViewModel(_documentCache, renderService, assemblyService, fileDialogService, clipboardService);

            var mainWindow = new MainWindow { DataContext = mainViewModel };

            mainWindow.ShowDialog();

            _documentCache?.Dispose();     // closes every cached Datalogics Document
            _pdfLibraryService?.Dispose();  // disposes the Library last

            return Result.Succeeded;
        }

        [DllImport("Interface.dll",
            EntryPoint = "?exportToPdf@PDFUtils@@SA_NPEAVADocument@@AEBVAString@@W4SheetsType@@AEBV?$Arr@VElementId@@@@AEBVPDFExportOptions@@PEAV5@@Z",
            CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.U1)]
        public static extern bool ExportToPdf(
            IntPtr pDocument,
            IntPtr pOutputStringPath,
            int sheetsType,
            IntPtr pElementIdArray,
            IntPtr pExportOptions,
            IntPtr pOutputElementIdArray
        );
    }
}
#endif