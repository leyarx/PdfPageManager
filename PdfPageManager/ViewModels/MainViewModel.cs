using PdfPageManager.Models;
using PdfPageManager.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Document = Datalogics.PDFL.Document;
using LibraryException = Datalogics.PDFL.LibraryException;

namespace PdfPageManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IPdfDocumentCache _documentCache;
        private readonly IPdfRenderService _renderService;
        private readonly IPdfAssemblyService _assemblyService;
        private readonly IFileDialogService _fileDialogService;
        private readonly IPageClipboardService _clipboardService;

        public const double BaseThumbnailSize = 150;

        public ObservableCollection<PageViewModel> Pages { get; } = new();

        /// <summary>Kept in sync with the ListBox's selection via Behaviors.BindableSelection.</summary>
        public ObservableCollection<PageViewModel> SelectedPages { get; } = new();

        private ViewMode _currentViewMode = ViewMode.Tile;
        public ViewMode CurrentViewMode
        {
            get => _currentViewMode;
            set => SetProperty(ref _currentViewMode, value);
        }

        private double _previewScale = 1.0;
        public double PreviewScale
        {
            get => _previewScale;
            set => SetProperty(ref _previewScale, Math.Clamp(value, 0.4, 5.0));
        }

        private string? _currentPdfPath;
        public string? CurrentPdfPath
        {
            get => _currentPdfPath;
            private set { SetProperty(ref _currentPdfPath, value); OnPropertyChanged(nameof(WindowTitle)); }
        }

        private bool _isDirty;
        public bool IsDirty
        {
            get => _isDirty;
            private set { SetProperty(ref _isDirty, value); OnPropertyChanged(nameof(WindowTitle)); }
        }

        public string WindowTitle =>
            $"PDF Page Manager - {(string.IsNullOrEmpty(CurrentPdfPath) ? "Untitled" : Path.GetFileName(CurrentPdfPath))}{(IsDirty ? "*" : "")}";

        public ICommand RotateLeftCommand { get; }
        public ICommand RotateRightCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand InsertCommand { get; }
        public ICommand ReplaceCommand { get; }
        public ICommand RenameCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand CutCommand { get; }
        public ICommand PasteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand SaveAsCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand DropFilesCommand { get; }
        public ICommand SwitchToListViewCommand { get; }
        public ICommand SwitchToTileViewCommand { get; }
        public ICommand ViewHelpCommand { get; }
        public ICommand PrivacyPolicyCommand { get; }
        public ICommand AboutCommand { get; }

        public MainViewModel(
            IPdfDocumentCache documentCache,
            IPdfRenderService renderService,
            IPdfAssemblyService assemblyService,
            IFileDialogService fileDialogService,
            IPageClipboardService clipboardService)
        {
            _documentCache = documentCache;
            _renderService = renderService;
            _assemblyService = assemblyService;
            _fileDialogService = fileDialogService;
            _clipboardService = clipboardService;

            RotateLeftCommand = new RelayCommand(_ => RotateSelected(-90), _ => SelectedPages.Count > 0);
            RotateRightCommand = new RelayCommand(_ => RotateSelected(90), _ => SelectedPages.Count > 0);
            RemoveCommand = new RelayCommand(_ => RemoveSelected(), _ => SelectedPages.Count > 0);
            InsertCommand = new RelayCommand(_ => InsertPages());
            ReplaceCommand = new RelayCommand(
                p => ReplacePage(p as PageViewModel ?? SelectedPages.FirstOrDefault()),
                p => (p as PageViewModel ?? SelectedPages.FirstOrDefault()) != null);
            RenameCommand = new RelayCommand(
                p => BeginRename(p as PageViewModel ?? SelectedPages.FirstOrDefault()),
                p => (p as PageViewModel ?? SelectedPages.FirstOrDefault()) != null);
            CopyCommand = new RelayCommand(_ => CopySelected(), _ => SelectedPages.Count > 0);
            CutCommand = new RelayCommand(_ => CutSelected(), _ => SelectedPages.Count > 0);
            PasteCommand = new RelayCommand(p => PastePages(p as PageViewModel), _ => _clipboardService.HasContent);
            SaveCommand = new RelayCommand(_ => Save(), _ => Pages.Count > 0);
            SaveAsCommand = new RelayCommand(_ => SaveAs(), _ => Pages.Count > 0);
            OpenCommand = new RelayCommand(_ => Open());
            DropFilesCommand = new RelayCommand(p => OnFilesDropped(p as string[]));
            SwitchToListViewCommand = new RelayCommand(_ => CurrentViewMode = ViewMode.List);
            SwitchToTileViewCommand = new RelayCommand(_ => CurrentViewMode = ViewMode.Tile);
            ViewHelpCommand = new RelayCommand(_ => ViewHelp());
            PrivacyPolicyCommand = new RelayCommand(_ => PrivacyPolicy());
            AboutCommand = new RelayCommand(_ => About());

            Pages.CollectionChanged += (_, _) => IsDirty = true;
            SelectedPages.CollectionChanged += (_, _) => RaiseSelectionDependentCommands();
        }

        private void RaiseSelectionDependentCommands()
        {
            (RotateLeftCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RotateRightCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RemoveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (CopyCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (CutCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (ReplaceCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RenameCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void BeginRename(PageViewModel? target)
        {
            if (target == null) return;
            foreach (var page in Pages) page.IsRenaming = false; // only one editor open at a time
            target.IsRenaming = true;
        }

        private void RotateSelected(int deltaDegrees)
        {
            foreach (var page in SelectedPages.ToList())
                page.RotationDegrees += deltaDegrees;
        }

        private void RemoveSelected()
        {
            foreach (var page in SelectedPages.ToList())
                Pages.Remove(page);
            SelectedPages.Clear();
        }

        /// <summary>Insert Pages: pick one or more PDF files and append every page of each into the working list.</summary>
        private void InsertPages()
        {
            var files = _fileDialogService.ShowOpenPdfDialog(multiSelect: true);
            if (files == null || files.Length == 0) return;

            var insertIndex = SelectedPages.Count > 0
                ? Pages.IndexOf(SelectedPages.Last()) + 1
                : Pages.Count;

            foreach (var file in files)
            {
                var document = TryOpenDocument(file);
                if (document == null) continue;
                for (var i = 0; i < document.NumPages; i++)
                    Pages.Insert(insertIndex++, new PageViewModel(document, file, i, _renderService));
            }
        }

        /// <summary>Replace: swap the right-clicked page's source for page 0 of a newly chosen PDF, keeping its list position.</summary>
        private void ReplacePage(PageViewModel? target)
        {
            if (target == null) return;
            var files = _fileDialogService.ShowOpenPdfDialog(multiSelect: false);
            if (files == null || files.Length == 0) return;

            var document = TryOpenDocument(files[0]);
            if (document == null) return;
            target.RetargetSource(document, files[0], 0);
        }

        private void CopySelected() =>
            _clipboardService.SetPages(
                SelectedPages.Select(p => new PageReference(p.SourceFilePath, p.SourcePageIndex, p.RotationDegrees)),
                isCut: false);

        private void CutSelected()
        {
            _clipboardService.SetPages(
                SelectedPages.Select(p => new PageReference(p.SourceFilePath, p.SourcePageIndex, p.RotationDegrees)),
                isCut: true);
            RemoveSelected();
        }

        private void PastePages(PageViewModel? target)
        {
            var references = _clipboardService.GetPages();
            if (references.Count == 0) return;

            var insertIndex = target != null
                ? Pages.IndexOf(target) + 1
                : SelectedPages.Count > 0
                    ? Pages.IndexOf(SelectedPages.Last()) + 1
                    : Pages.Count;

            foreach (var reference in references)
            {
                var document = TryOpenDocument(reference.SourceFilePath);
                if (document == null) continue;
                var pasted = new PageViewModel(document, reference.SourceFilePath, reference.SourcePageIndex, _renderService)
                {
                    RotationDegrees = reference.RotationDegrees
                };
                Pages.Insert(insertIndex++, pasted);
            }

            if (_clipboardService.IsCutOperation)
                _clipboardService.Clear();
        }

        /// <summary>Windows Explorer drop: only .pdf files are accepted, every page of each dropped file is appended.</summary>
        private void OnFilesDropped(string[]? files)
        {
            if (files == null) return;

            foreach (var file in files.Where(f => Path.GetExtension(f).Equals(".pdf", StringComparison.OrdinalIgnoreCase)))
            {
                var document = TryOpenDocument(file);
                if (document == null) continue;
                for (var i = 0; i < document.NumPages; i++)
                    Pages.Add(new PageViewModel(document, file, i, _renderService));
            }
        }

        private void Save()
        {
            if (string.IsNullOrEmpty(CurrentPdfPath)) { SaveAs(); return; }
            SaveToPath(CurrentPdfPath);
        }

        private void SaveAs()
        {
            var suggested = CurrentPdfPath is null ? "Untitled" : Path.GetFileNameWithoutExtension(CurrentPdfPath);
            var path = _fileDialogService.ShowSavePdfDialog(suggested);
            if (string.IsNullOrEmpty(path)) return;
            SaveToPath(path);
        }

        /// <summary>
        /// Assembles the output PDF from the current page order. If we're overwriting a file that is
        /// itself currently open as a source document (the common "Save" case), we write to a sibling
        /// temp file first, close the cached handle to release the lock, then replace the original.
        /// After saving, the document is reloaded so all pages/state reflect the file actually on disk.
        /// </summary>
        private void SaveToPath(string path)
        {
            var fullPath = Path.GetFullPath(path);
            var overwritingOpenSource = _documentCache.IsOpen(fullPath);
            var writePath = overwritingOpenSource
                ? Path.Combine(Path.GetDirectoryName(fullPath)!, $"~{Path.GetFileName(fullPath)}.tmp")
                : fullPath;

            // Protection follows the opened file (also for Save As).
            var security = CurrentPdfPath != null ? _documentCache.GetSecurity(CurrentPdfPath) : null;

            try
            {
                _assemblyService.SaveAs(Pages, writePath, security);
            }
            catch (LibraryException ex)
            {
                if (File.Exists(writePath) && overwritingOpenSource) File.Delete(writePath);
                ShowError($"Could not save \"{Path.GetFileName(fullPath)}\".", ex);
                return;
            }

            if (overwritingOpenSource)
            {
                _documentCache.Close(fullPath);
                File.Copy(writePath, fullPath, overwrite: true);
                File.Delete(writePath);
            }

            // Remember the passwords for the saved file so reloading it doesn't prompt again.
            if (CurrentPdfPath != null)
                _documentCache.TransferSecurity(CurrentPdfPath, fullPath);

            LoadPdf(fullPath);
        }

        private void Open()
        {
            var files = _fileDialogService.ShowOpenPdfDialog(multiSelect: false);
            if (files == null || files.Length == 0) return;
            LoadPdf(files[0]);
        }

        /// <summary>Opens (or re-opens) a PDF and replaces the working list with one PageViewModel per page.</summary>
        public void LoadPdf(string path)
        {
            var document = TryOpenDocument(path);
            if (document == null) return; // cancelled or failed: keep the current pages

            Pages.Clear();
            for (var i = 0; i < document.NumPages; i++)
                Pages.Add(new PageViewModel(document, path, i, _renderService));

            CurrentPdfPath = path;
            IsDirty = false;
        }

        /// <summary>
        /// Opens a PDF through the cache (which prompts for passwords if needed). Returns null when
        /// the user cancels the password prompt or the file can't be opened (an error is shown).
        /// </summary>
        private Document? TryOpenDocument(string path)
        {
            try
            {
                return _documentCache.GetOrOpen(path);
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (LibraryException ex)
            {
                ShowError($"Could not open \"{Path.GetFileName(path)}\".", ex);
                return null;
            }
        }

        private static void ShowError(string message, Exception ex) =>
            MessageBox.Show($"{message}\n\n{ex.Message}","PDF Page Manager", MessageBoxButton.OK, MessageBoxImage.Error);

        private void ViewHelp()
        {
            string url = "https://apps.autodesk.com/RVT/en/Detail/HelpDoc?appId=6538814874927149262&appLang=en&os=Win64&mode=preview";
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void PrivacyPolicy()
        {
            string url = "https://leyarx.github.io/PdfPageManager/privacy-policy.html";
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void About()
        {
            MessageBox.Show(
                "PDF Page Manager 1.0.0 by leyarx",
                "About PDF Page Manager",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }
}
