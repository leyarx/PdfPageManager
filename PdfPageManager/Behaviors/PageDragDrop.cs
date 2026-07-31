using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PdfPageManager.ViewModels;

namespace PdfPageManager.Behaviors
{
    /// <summary>
    /// Attached behavior for a ListBox that provides:
    ///  1) Click-and-drag reordering of PageViewModel items within the bound collection.
    ///  2) Drag-and-drop of files from Windows Explorer, forwarded to DropFilesCommand
    ///     (MainViewModel.OnFilesDropped filters to *.pdf and expands each file into its pages).
    /// </summary>
    public static class PageDragDrop
    {
        private const string InternalFormat = "PdfPageManager.PageViewModel";

        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(PageDragDrop),
                new PropertyMetadata(false, OnIsEnabledChanged));

        public static readonly DependencyProperty PagesProperty =
            DependencyProperty.RegisterAttached("Pages", typeof(ObservableCollection<PageViewModel>), typeof(PageDragDrop));

        public static readonly DependencyProperty DropFilesCommandProperty =
            DependencyProperty.RegisterAttached("DropFilesCommand", typeof(ICommand), typeof(PageDragDrop));

        public static bool GetIsEnabled(DependencyObject obj) => (bool)obj.GetValue(IsEnabledProperty);
        public static void SetIsEnabled(DependencyObject obj, bool value) => obj.SetValue(IsEnabledProperty, value);

        public static ObservableCollection<PageViewModel> GetPages(DependencyObject obj) =>
            (ObservableCollection<PageViewModel>)obj.GetValue(PagesProperty);
        public static void SetPages(DependencyObject obj, ObservableCollection<PageViewModel> value) =>
            obj.SetValue(PagesProperty, value);

        public static ICommand GetDropFilesCommand(DependencyObject obj) => (ICommand)obj.GetValue(DropFilesCommandProperty);
        public static void SetDropFilesCommand(DependencyObject obj, ICommand value) => obj.SetValue(DropFilesCommandProperty, value);

        private static Point _dragStartPoint;
        private static PageViewModel? _draggedItem;

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ListBox listBox || e.NewValue is not true) return;

            listBox.AllowDrop = true;

            listBox.PreviewMouseLeftButtonDown += (s, args) =>
            {
                _dragStartPoint = args.GetPosition(null);
                _draggedItem = FindPageViewModel(args.OriginalSource as DependencyObject);
            };

            listBox.PreviewMouseMove += (s, args) =>
            {
                if (args.LeftButton != MouseButtonState.Pressed || _draggedItem == null) return;

                var current = args.GetPosition(null);
                if (Math.Abs(current.X - _dragStartPoint.X) < SystemParameters.MinimumHorizontalDragDistance &&
                    Math.Abs(current.Y - _dragStartPoint.Y) < SystemParameters.MinimumVerticalDragDistance)
                    return;

                var data = new DataObject(InternalFormat, _draggedItem);
                DragDrop.DoDragDrop(listBox, data, DragDropEffects.Move);
                _draggedItem = null;
            };

            listBox.DragEnter += (s, args) => SetDropEffects(args);
            listBox.DragOver += (s, args) => SetDropEffects(args);

            listBox.Drop += (s, args) =>
            {
                if (args.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    var files = (string[])args.Data.GetData(DataFormats.FileDrop);
                    GetDropFilesCommand(listBox)?.Execute(files);
                    return;
                }

                if (args.Data.GetDataPresent(InternalFormat))
                {
                    var dragged = (PageViewModel)args.Data.GetData(InternalFormat);
                    var targetItem = FindPageViewModel(args.OriginalSource as DependencyObject);
                    var pages = GetPages(listBox);
                    if (pages == null || dragged == null) return;

                    var oldIndex = pages.IndexOf(dragged);
                    var newIndex = targetItem != null ? pages.IndexOf(targetItem) : pages.Count - 1;
                    if (oldIndex < 0 || newIndex < 0 || oldIndex == newIndex) return;

                    pages.Move(oldIndex, newIndex);
                }
            };
        }

        private static void SetDropEffects(DragEventArgs args)
        {
            args.Effects = args.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy
                : args.Data.GetDataPresent(InternalFormat) ? DragDropEffects.Move
                : DragDropEffects.None;
            args.Handled = true;
        }

        private static PageViewModel? FindPageViewModel(DependencyObject? source)
        {
            while (source != null && source is not ListBoxItem)
                source = VisualTreeHelper.GetParent(source);
            return (source as ListBoxItem)?.DataContext as PageViewModel;
        }
    }
}
