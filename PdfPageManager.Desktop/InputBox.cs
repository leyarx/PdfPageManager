using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace PdfPageManager
{
    internal class InputBox
    {
        public static string Show(string title, string prompt, string linkText = null, string linkUri = null)
        {
            string inputResult = string.Empty;

            // Create the window
            Window window = new Window
            {
                Title = title,
                Width = 400,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow
            };

            // Create layout container
            StackPanel stackPanel = new StackPanel { Margin = new Thickness(15) };

            // Create prompt label
            TextBlock label = new TextBlock { Text = prompt, Margin = new Thickness(0, 0, 0, 10) };
            stackPanel.Children.Add(label);

            // Create input textbox
            TextBox textBox = new TextBox { Focusable = true };
            stackPanel.Children.Add(textBox);

            // Create lower panel
            var grid = new Grid
            {
                VerticalAlignment = VerticalAlignment.Center
            };

            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            if (!string.IsNullOrEmpty(linkUri) && !string.IsNullOrEmpty(linkText))
            {
                // Create link text
                var hyperlink = new Hyperlink(new Run(linkText))
                {
                    NavigateUri = new Uri(linkUri)
                };
                hyperlink.RequestNavigate += (s, e) =>
                {
                    Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
                    {
                        UseShellExecute = true
                    });
                    e.Handled = true;
                };
                var link = new TextBlock() { VerticalAlignment = VerticalAlignment.Center };
                link.Inlines.Add(hyperlink);

                Grid.SetColumn(link, 0);
                grid.Children.Add(link);
            }

            // Create button container
            StackPanel buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 15, 0, 0)
            };

            Grid.SetColumn(buttonPanel, 1);
            grid.Children.Add(buttonPanel);

            // Create Submit button
            Button okButton = new Button { Content = "Submit", Width = 75, IsDefault = true };
            okButton.Click += (s, e) =>
            {
                inputResult = textBox.Text;
                window.DialogResult = true;
                window.Close();
            };

            // Create Cancel button
            Button cancelButton = new Button { Content = "Cancel", Width = 75, Margin = new Thickness(10, 0, 0, 0), IsCancel = true };
            cancelButton.Click += (s, e) => { window.Close(); };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stackPanel.Children.Add(grid);

            window.Content = stackPanel;

            // Focus the text box automatically when opened
            window.Loaded += (s, e) => textBox.Focus();

            // Show dialog blocks execution until closed
            var status = window.ShowDialog();

            return (status ?? false) ? inputResult : null;
        }
    }
}
