using System.Windows.Media.Imaging;
using Datalogics.PDFL;

namespace PdfPageManager.Services
{
    /// <summary>Renders a live Datalogics.PDFL.Page directly into a WPF-displayable thumbnail.</summary>
    public interface IPdfRenderService
    {
        BitmapSource? RenderThumbnail(Page page);
    }
}
