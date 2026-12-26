using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DokuzSifir
{
    internal sealed class InstagramBrowserForm : Form
    {
        private const string DefaultTitle = "Instagram giriş ve doğrulama";
        private static readonly Uri InstagramHome = new Uri("https://www.instagram.com/");
        private readonly System.Windows.Forms.Timer sessionIndicatorTimer = new System.Windows.Forms.Timer { Interval = 2000 };
        private bool checkingSessionIndicator;
        private static int isOpen;
        private readonly string dataFolder;
        private readonly WebView2 browser = new WebView2 { Dock = DockStyle.Fill };

        internal static void Open(string accountName)
        {
            string profileFolder = GetAccountDataFolder(Application.StartupPath, accountName);
            if (profileFolder == null)
            {
                MessageBox.Show("Kullanıcı adı profil klasörü için geçerli değil.", "Instagram",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Interlocked.CompareExchange(ref isOpen, 1, 0) != 0)
            {
                return;
            }

            var uiThread = new Thread(() =>
            {
                try
                {
                    Application.OleRequired();
                    using var form = new InstagramBrowserForm(profileFolder);
                    Application.Run(form);
                }
                finally
                {
                    Interlocked.Exchange(ref isOpen, 0);
                }
            })
            {
                IsBackground = true,
                Name = "DokuzSifir Instagram WebView2"
            };

            try
            {
                uiThread.SetApartmentState(ApartmentState.STA);
                uiThread.Start();
            }
            catch
            {
                Interlocked.Exchange(ref isOpen, 0);
                throw;
            }
        }

        private static string GetAccountDataFolder(string startupPath, string accountName)
        {
            if (string.IsNullOrWhiteSpace(accountName) || accountName != accountName.Trim()
                || accountName.EndsWith(".", StringComparison.Ordinal)
                || accountName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return null;
            }

            return Path.Combine(startupPath, "Users", accountName, "WebView2");
        }

        private InstagramBrowserForm(string profileFolder)
        {
            dataFolder = profileFolder;
            Text = DefaultTitle;
            ClientSize = new Size(960, 720);
            MinimumSize = new Size(520, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(browser);
            sessionIndicatorTimer.Tick += UpdateSessionIndicator;
            FormClosed += (_, _) => sessionIndicatorTimer.Dispose();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            string step = "WebView2 profil klasörü hazırlanıyor";
            try
            {
                Directory.CreateDirectory(dataFolder);
                step = "WebView2 ortamı oluşturuluyor";
                var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: dataFolder);
                if (IsDisposed || Disposing)
                {
                    return;
                }

                step = "WebView2 denetimi başlatılıyor";
                await browser.EnsureCoreWebView2Async(environment);
                if (!IsDisposed && !Disposing)
                {
                    step = "Instagram açılıyor";
                    browser.Source = InstagramHome;
                    sessionIndicatorTimer.Start();
                }
            }
            catch (Exception ex) when (ex is WebView2RuntimeNotFoundException
                or System.Runtime.InteropServices.COMException or UnauthorizedAccessException
                or IOException or InvalidOperationException or DllNotFoundException
                or BadImageFormatException or System.ComponentModel.Win32Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    string message = ex is WebView2RuntimeNotFoundException
                        ? "Microsoft Edge WebView2 Runtime bulunamadı."
                        : "Instagram penceresi başlatılamadı.";
                    string details = $"{message}{Environment.NewLine}{step}{Environment.NewLine}"
                        + $"{ex.GetType().Name} (0x{ex.HResult:X8})";
                    MessageBox.Show(this, details, "Instagram", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
            }
        }

        private async void UpdateSessionIndicator(object sender, EventArgs e)
        {
            var uri = browser.Source;
            if (uri == null || uri.Scheme != Uri.UriSchemeHttps || uri.Host != InstagramHome.Host)
            {
                Text = DefaultTitle;
                return;
            }

            if (checkingSessionIndicator || browser.CoreWebView2 == null)
            {
                return;
            }

            checkingSessionIndicator = true;
            try
            {
                // Observe the visible Instagram navigation without reading credentials or cookies.
                string result = await browser.ExecuteScriptAsync("""
                    location.origin === 'https://www.instagram.com' &&
                    !document.querySelector('input[type="password"]') &&
                    Array.from(document.querySelectorAll('a[href]')).some(link =>
                        (link.pathname === '/direct/inbox/' || link.pathname === '/direct/inbox') &&
                        link.origin === location.origin && link.getClientRects().length > 0)
                    """);
                if (!IsDisposed && !Disposing)
                {
                    Text = result == "true" ? "Instagram — oturum açık" : DefaultTitle;
                }
            }
            catch (InvalidOperationException)
            {
                // The browser may close during an asynchronous UI check.
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                // A later check can run after navigation settles.
            }
            finally
            {
                checkingSessionIndicator = false;
            }
        }
    }
}
