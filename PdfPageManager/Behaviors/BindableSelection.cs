using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace PdfPageManager.Behaviors
{
    public static class BindableSelection
    {
        public static readonly DependencyProperty SelectedItemsProperty =
            DependencyProperty.RegisterAttached(
                "SelectedItems",
                typeof(IList),
                typeof(BindableSelection),
                new PropertyMetadata(null, OnSelectedItemsChanged));

        public static IList GetSelectedItems(DependencyObject obj) => (IList)obj.GetValue(SelectedItemsProperty);
        public static void SetSelectedItems(DependencyObject obj, IList value) => obj.SetValue(SelectedItemsProperty, value);

        private static void OnSelectedItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ListBox listBox) return;

            listBox.SelectionChanged -= ListBox_SelectionChanged;
            listBox.SelectionChanged += ListBox_SelectionChanged;
        }

        private static void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listBox = (ListBox)sender;
            var boundList = GetSelectedItems(listBox);
            if (boundList == null) return;

            foreach (var removed in e.RemovedItems)
                boundList.Remove(removed);

            foreach (var added in e.AddedItems)
                if (!boundList.Contains(added))
                    boundList.Add(added);
        }
    }
}
