using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PdfPageManager.Services
{
    /// <summary>Code-built WPF dialog with masked fields for the open and permissions passwords.</summary>
    public class PasswordPromptService : IPasswordPromptService
    {
        public PdfPasswords? PromptPasswords(string fileName, bool openPasswordRequired, string? errorMessage)
        {
            var window = new Window
            {
                Title = "Password Protected PDF",
                Width = 420,
                SizeToContent = SizeToContent.Height,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow,
                ShowInTaskbar = false
            };

            var owner = System.Windows.Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            if (owner != null && owner != window)
            {
                window.Owner = owner;
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            var panel = new StackPanel { Margin = new Thickness(15) };

            panel.Children.Add(new TextBlock
            {
                Text = $"\"{fileName}\" is password protected.\nEnter the passwords to open and edit it.",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            });

            PasswordBox? openBox = null;
            if (openPasswordRequired)
            {
                panel.Children.Add(new TextBlock { Text = "Password to open:", Margin = new Thickness(0, 0, 0, 3) });
                openBox = new PasswordBox { Margin = new Thickness(0, 0, 0, 10) };
                panel.Children.Add(openBox);
            }

            panel.Children.Add(new TextBlock
            {
                Text = openPasswordRequired
                    ? "Password to edit (permissions) - leave blank if none:"
                    : "Password to edit (permissions):",
                Margin = new Thickness(0, 0, 0, 3)
            });
            var permissionsBox = new PasswordBox();
            panel.Children.Add(permissionsBox);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                panel.Children.Add(new TextBlock
                {
                    Text = errorMessage,
                    Foreground = Brushes.Firebrick,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 10, 0, 0)
                });
            }

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 15, 0, 0)
            };
            var okButton = new Button { Content = "OK", Width = 75, IsDefault = true };
            okButton.Click += (_, _) => window.DialogResult = true;
            var cancelButton = new Button { Content = "Cancel", Width = 75, Margin = new Thickness(10, 0, 0, 0), IsCancel = true };
            buttons.Children.Add(okButton);
            buttons.Children.Add(cancelButton);
            panel.Children.Add(buttons);

            window.Content = panel;
            window.Loaded += (_, _) => ((Control?)openBox ?? permissionsBox).Focus();

            if (window.ShowDialog() != true) return null;

            return new PdfPasswords(
                string.IsNullOrEmpty(openBox?.Password) ? null : openBox!.Password,
                string.IsNullOrEmpty(permissionsBox.Password) ? null : permissionsBox.Password);
        }
    }
}
