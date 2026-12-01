using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DataBookMOA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private WebView2 webView;

        public MainForm()
        {
            Text = "DataBook MOA — 10m / 25m / 50m (Ctrl+P per stampare A4)";
            Width = 1120;
            Height = 860;
            MinimumSize = new Size(460, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 23, 42);

            webView = new WebView2
            {
                Dock = DockStyle.Fill,
                DefaultBackgroundColor = Color.FromArgb(15, 23, 42)
            };
            Controls.Add(webView);
            Load += MainForm_Load;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                string baseDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "DataBookMOA_App");
                Directory.CreateDirectory(baseDir);

                string htmlPath = Path.Combine(baseDir, "index.html");
                ExtractEmbeddedHtml("index.html", htmlPath);

                string userDataFolder = Path.Combine(baseDir, "WebView2Data");
                var options = new CoreWebView2EnvironmentOptions("--disable-gpu-compositing");
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder, options);

                await webView.EnsureCoreWebView2Async(env);

                webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
                webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;

                webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "databook.local",
                    baseDir,
                    CoreWebView2HostResourceAccessKind.Allow);

                webView.CoreWebView2.Navigate("https://databook.local");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Errore avvio WebView2:\n" + ex.Message +
                    "\n\nAssicurati che Microsoft Edge WebView2 Runtime sia installato.",
                    "DataBook MOA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void ExtractEmbeddedHtml(string fileName, string destinationPath)
        {
            var assembly = Assembly.GetExecutingAssembly();
            foreach (string resName in assembly.GetManifestResourceNames())
            {
                if (resName.EndsWith(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    using Stream stream = assembly.GetManifestResourceStream(resName);
                    using FileStream fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write);
                    stream.CopyTo(fileStream);
                    return;
                }
            }
            File.WriteAllText(destinationPath, "<html><body style='background:#0f172a;color:#fff;font-family:sans-serif;padding:24px'><h2>Errore: index.html non incorporato nell'eseguibile.</h2></body></html>");
        }
    }
}
