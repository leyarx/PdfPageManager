using System.Collections.Generic;
using PdfPageManager.ViewModels;

namespace PdfPageManager.Services
{
    /// <summary>
    /// Assembles a brand-new Datalogics.PDFL.Document from the current working list of PageViewModels,
    /// in their current order, honoring each page's rotation - then saves it directly as a .pdf file.
    /// This is what makes Save/Save As work directly against PDF instead of a custom project format.
    /// </summary>
    public interface IPdfAssemblyService
    {
        /// <param name="security">When encrypted, the same passwords and permissions are applied to the output.</param>
        void SaveAs(IEnumerable<PageViewModel> pagesInOrder, string outputPath, PdfSecurityInfo? security);
    }
}
