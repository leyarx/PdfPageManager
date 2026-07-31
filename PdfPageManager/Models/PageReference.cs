namespace PdfPageManager.Models
{
    /// <summary>
    /// Minimal descriptor used only by the clipboard (copy/cut/paste) so a page can be re-referenced
    /// without holding a live Datalogics.PDFL.Page across clipboard operations. This is NOT a
    /// replacement for the library's own Document/Page model - PageViewModel always wraps the real
    /// Datalogics objects; this struct just remembers "which page, in which file, at what rotation"
    /// long enough to paste it back in.
    /// </summary>
    public readonly record struct PageReference(string SourceFilePath, int SourcePageIndex, int RotationDegrees);
}
