using Microsoft.Win32;

namespace PdfPageManager.Services
{
    public class FileDialogService : IFileDialogService
    {
        private const string PdfFilter = "PDF files (*.pdf)|*.pdf";

        public string[]? ShowOpenPdfDialog(bool multiSelect)
        {
            var dialog = new OpenFileDialog { Filter = PdfFilter, Multiselect = multiSelect };
            return dialog.ShowDialog() == true ? dialog.FileNames : null;
        }

        public string? ShowSavePdfDialog(string? suggestedName)
        {
            var dialog = new SaveFileDialog
            {
                Filter = PdfFilter,
                FileName = string.IsNullOrWhiteSpace(suggestedName) ? "Untitled" : suggestedName,
                DefaultExt = ".pdf"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
    }
}
