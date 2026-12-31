using System.Collections.Generic;
using Datalogics.PDFL;
using PdfPageManager.ViewModels;

namespace PdfPageManager.Services
{
    public class PdfAssemblyService : IPdfAssemblyService
    {
        public void SaveAs(IEnumerable<PageViewModel> pagesInOrder, string outputPath, PdfSecurityInfo? security)
        {
            using var output = new Document();

            var pageLabels = new List<PageLabel>();

            foreach (var page in pagesInOrder)
            {
                // Copies exactly one page (page.SourcePageIndex) from page.SourceDocument to the end
                // of the output document. Document.LastPage / PageInsertFlags.None mirror the
                // signature used throughout the Datalogics samples for merging/reordering pages.
                output.InsertPages(Document.LastPage, page.SourceDocument, page.SourcePageIndex, 1, PageInsertFlags.None);

                var pageIndex = output.NumPages - 1;
                pageLabels.Add(new PageLabel(pageIndex, NumberStyle.None, page.Name, 1));
                //var insertedPage = output.GetPage(output.NumPages - 1);
                //insertedPage.Rotate = page.RotationDegrees;
            }
            
            output.PageLabels = pageLabels;

            if (security is { IsEncrypted: true })
            {
                // Keep the source file's protection. If the owner password was never needed (no edit
                // restrictions), the open password doubles as the owner password.
                var userPassword = security.UserPassword ?? "";
                var ownerPassword = security.OwnerPassword ?? security.UserPassword ?? "";
                output.Secure(security.Flags, userPassword, ownerPassword); // requires the full save below
            }

            output.Save(SaveFlags.Full, outputPath);
        }
    }
}
