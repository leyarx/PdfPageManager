using System.Collections.Generic;
using System.Linq;
using PdfPageManager.Models;

namespace PdfPageManager.Services
{
    public class PageClipboardService : IPageClipboardService
    {
        private List<PageReference> _pages = new();

        public bool HasContent => _pages.Count > 0;
        public bool IsCutOperation { get; private set; }

        public void SetPages(IEnumerable<PageReference> pages, bool isCut)
        {
            _pages = pages.ToList();
            IsCutOperation = isCut;
        }

        public IReadOnlyList<PageReference> GetPages() => _pages;

        public void Clear()
        {
            _pages.Clear();
            IsCutOperation = false;
        }
    }
}
