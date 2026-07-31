using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PdfPageManager.ViewModels;

namespace PdfPageManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PageItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is PageViewModel page
                && DataContext is MainViewModel vm)
            {
                vm.RenameCommand.Execute(page);
            }
        }

        private void RenameTextBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is TextBox tb && tb.IsVisible)
            {
                tb.Focus();
                tb.SelectAll();
            }
        }

        private void RenameTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not TextBox tb || tb.DataContext is not PageViewModel page) return;

            if (e.Key == Key.Enter || e.Key == Key.Escape)
            {
                page.IsRenaming = false;
                e.Handled = true;
            }
        }

        private void RenameTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && tb.DataContext is PageViewModel page)
                page.IsRenaming = false;
        }
    }
}
