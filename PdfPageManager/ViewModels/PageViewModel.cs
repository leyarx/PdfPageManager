using System.Windows.Media.Imaging;
using Datalogics.PDFL;
using PdfPageManager.Services;

namespace PdfPageManager.ViewModels
{
    /// <summary>
    /// Presentation wrapper for a single working-list entry. Unlike the original app, this does NOT
    /// hold a private data model - SourceDocument/NativePage are the real Datalogics.PDFL objects,
    /// and RotationDegrees reads/writes Page.Rotate directly. "Name" is the only field that has no
    /// equivalent in the PDF itself (PDF pages are unnamed), so it stays a UI-only label.
    /// </summary>
    public class PageViewModel : ViewModelBase
    {
        private readonly IPdfRenderService _renderService;

        public PageViewModel(Document sourceDocument, string sourceFilePath, int sourcePageIndex, IPdfRenderService renderService)
        {
            SourceDocument = sourceDocument;
            SourceFilePath = sourceFilePath;
            SourcePageIndex = sourcePageIndex;
            _renderService = renderService;

            var pagelabel = sourceDocument.PageLabels?.FirstOrDefault(l => l.StartPageIndex <= sourcePageIndex && sourcePageIndex <= l.EndPageIndex);
            var prefix = pagelabel?.Prefix;

            _name = $"{prefix}"; // {sourcePageIndex + 1}
            LoadThumbnail();
        }

        /// <summary>The live Datalogics document this page currently belongs to (kept open by IPdfDocumentCache).</summary>
        public Document SourceDocument { get; private set; }
        public string SourceFilePath { get; private set; }
        public int SourcePageIndex { get; private set; }

        /// <summary>The actual Adobe PDF Library page object for this entry - fetched fresh each time to avoid holding a stale reference.</summary>
        public Page NativePage => SourceDocument.GetPage(SourcePageIndex);

        private string _name;

        /// <summary>UI-only label; PDF pages carry no "name" of their own, so this is never written back into the PDF.</summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public int RotationDegrees
        {
            get => (int)NativePage.Rotation;
            set
            {
                var normalized = ((value % 360) + 360) % 360;
                PageRotation rotation = (PageRotation)(normalized / 90 * 90);
                var page = NativePage;
                if (page.Rotation == rotation) return;

                page.Rotation = rotation; // mutates the library's own Page model directly
                OnPropertyChanged();
                OnPropertyChanged(nameof(AspectRatio));
                LoadThumbnail();
            }
        }

        private BitmapSource? _thumbnail;
        public BitmapSource? Thumbnail
        {
            get => _thumbnail;
            private set => SetProperty(ref _thumbnail, value);
        }

        /// <summary>Width / Height after rotation, read straight from the page's CropBox, used to size tiles.</summary>
        public double AspectRatio
        {
            get
            {
                var box = NativePage.CropBox;
                double w = box.Right - box.Left;
                double h = box.Top - box.Bottom;
                if (RotationDegrees is 90 or 270) (w, h) = (h, w);
                return h <= 0 ? 1.0 : w / h;
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        private bool _isRenaming;
        public bool IsRenaming
        {
            get => _isRenaming;
            set => SetProperty(ref _isRenaming, value);
        }

        /// <summary>Used by Replace to point this same list slot at a different source page.</summary>
        public void RetargetSource(Document document, string filePath, int pageIndex)
        {
            SourceDocument = document;
            SourceFilePath = filePath;
            SourcePageIndex = pageIndex;
            OnPropertyChanged(nameof(RotationDegrees));
            OnPropertyChanged(nameof(AspectRatio));
            LoadThumbnail();
        }

        private void LoadThumbnail() => Thumbnail = _renderService.RenderThumbnail(NativePage);
    }
}
