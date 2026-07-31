using System.Collections.Generic;
using PdfPageManager.Models;

namespace PdfPageManager.Services
{
    public interface IPageClipboardService
    {
        bool HasContent { get; }
        bool IsCutOperation { get; }

        void SetPages(IEnumerable<PageReference> pages, bool isCut);
        IReadOnlyList<PageReference> GetPages();
        void Clear();
    }
}
