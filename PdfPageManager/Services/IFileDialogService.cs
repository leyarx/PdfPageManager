namespace PdfPageManager.Services
{
    public interface IFileDialogService
    {
        /// <summary>Returns selected .pdf file paths (used by Insert, Explorer-drop is handled separately), or null if cancelled.</summary>
        string[]? ShowOpenPdfDialog(bool multiSelect);

        /// <summary>Returns the chosen .pdf save path, or null if cancelled.</summary>
        string? ShowSavePdfDialog(string? suggestedName);
    }
}
