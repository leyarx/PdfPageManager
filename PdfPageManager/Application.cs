#if !DESKTOP
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace PdfPageManager
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class Application : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)
        {
            var ribbonPanel = application.CreateRibbonPanel("PDF Tools");

            AddButton(ribbonPanel);

            return Result.Succeeded;
        }

        private void AddButton(RibbonPanel panel)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            PushButtonData data = new PushButtonData("PdfPageManager", "PDF Page\nManager",
                assembly.Location, typeof(PdfPageManager.Command).FullName)
            {
                LargeImage = new BitmapImage(
                    new Uri("/PdfPageManager;component/Resources/pdf.ico", UriKind.RelativeOrAbsolute)),
                Image = new BitmapImage(
                    new Uri("/PdfPageManager;component/Resources/pdf.ico", UriKind.RelativeOrAbsolute)),
                ToolTip = "Organize and edit PDF pages",
                LongDescription = "Opens PDF Page Manager, a standalone tool for reordering, rotating, " +
                       "inserting, and removing pages across one or more PDF files. " +
                       "Drag and drop pages to reorder them, switch between list and tile views, " +
                       "and use copy/cut/paste or the toolbar to insert pages from other PDFs, " +
                       "replace a page's source, or delete pages. Changes are saved directly " +
                       "back to a PDF file — no intermediate project format is used.",
            };

            data.SetContextualHelp(new ContextualHelp(ContextualHelpType.Url, 
                "https://apps.autodesk.com/RVT/en/Detail/HelpDoc?appId=6538814874927149262&appLang=en&os=Win64&mode=preview"));

            panel.AddItem(data);
        }
    }
}
#endif