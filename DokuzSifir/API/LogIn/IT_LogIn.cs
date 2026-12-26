using Microsoft.Web.WebView2.Core;
using Sodium;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
/*
 * If one day, my words are against science, choose science. - Mustafa Kemal Atatürk
   www.mbiyik.tr
   mbiyiktr@gmail.com
  https://github.com/mbiyiktr
*/

/// <summary>
/// Instagram giriş isteğini, WebView2 oturum profilini ve giriş sonuçlarını yönetir.
/// </summary>
public static class IT_LogIn
{
    /// <summary>
    /// İlk sayfa ve giriş isteklerinde gönderilen User-Agent değerini belirtir.
    /// </summary>
    private const string LoginUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36";

    /// <summary>
    /// İlk sayfanın HTML içeriğinden okunan giriş parametrelerini tutar.
    /// </summary>
    public static class Cookies_
    {
        /// <summary>
        /// Parola şifreleme paketinde kullanılan açık anahtar kimliğini tutar.
        /// </summary>
        public static string web_key_id { get; set; }
        /// <summary>
        /// Parola için oluşturulan simetrik anahtarı korumakta kullanılan açık anahtarı tutar.
        /// </summary>
        public static string web_pub_key { get; set; }
        /// <summary>
        /// Parola paketinin başlığına yazılan sürümü tutar.
        /// </summary>
        public static string web_key_version { get; set; }
        /// <summary>
        /// İlk sayfadan okunan ve giriş isteğinde gönderilen CSRF belirtecini tutar.
        /// </summary>
        public static string csrfToken { get; set; }
        /// <summary>
        /// Giriş isteğinin <c>X-Instagram-AJAX</c> başlığında kullanılan değeri tutar.
        /// </summary>
        public static string rolloutHash { get; set; }
    }

    /// <summary>
    /// İlk sayfa isteğinin sonuç mesajını tutar.
    /// </summary>
    public static string First_Get_MESSAGE { get; set; }

    /// <summary>
    /// Instagram ana sayfasını eşzamanlı olarak okur ve giriş parametrelerini HTML içeriğinden ayıklar.
    /// </summary>
    /// <returns>İstek ve ayıklama tamamlanırsa <c>true</c>, istisna oluşursa <c>false</c> döndürür.</returns>
    public static Task<bool> GetFirst_Get()
    {
        bool Status = false;

        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://www.instagram.com/");
            request.CookieContainer = IT_Information.LogInCookieContainer;
            request.Timeout = 10000;
            request.KeepAlive = true;
            request.Headers.Add("DNT", @"1");
            request.Headers.Add("Upgrade-Insecure-Requests", @"1");
            request.UserAgent = LoginUserAgent;
            request.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
            request.Headers.Add("Sec-Fetch-Site", @"none");
            request.Headers.Add("Sec-Fetch-Mode", @"navigate");
            request.Headers.Add("Sec-Fetch-Dest", @"document");
            request.Headers.Set(HttpRequestHeader.AcceptLanguage, "tr-TR,tr;q=0.9");

            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                string html = reader.ReadToEnd();
                Cookies_.web_key_id = Help.GetText(html, "\"key_id\":\"", "\",\"public_key");
                Cookies_.web_pub_key = Help.GetText(html, "\"public_key\":\"", "\",\"version");
                Cookies_.web_key_version = Help.GetText(html, "\"version\":\"", "\"}");
                Cookies_.csrfToken = Help.GetText(html, "\"csrf_token\":\"", "\"},");
                Cookies_.rolloutHash = Help.GetText(html, "\"rollout_hash\":\"", "\",\"bundle_variant");
                Status = true;
                First_Get_MESSAGE = "First Get Succefuly";
            }
        }
        catch (Exception ee)
        {
            First_Get_MESSAGE = "First Get ERROR: " + ee.Message;
        }

        return Task.FromResult(Status);
    }

    #region Log_In

    /// <summary>
    /// Son giriş denemesinin sonuç mesajını tutar.
    /// </summary>
    public static string Log_In_User_MESSAGE { get; set; }
    /// <summary>
    /// Sunucunun bildirdiği ve adres denetiminden geçen ek doğrulama bağlantısını tutar.
    /// </summary>
    public static Uri LoginCheckpointUri { get; private set; }

    /// <summary>
    /// Kayıtlı kullanıcı adı ve parolayla giriş isteği gönderir. Geçerli oturum çerezi alınırsa oturum bilgilerini günceller ve çerezleri WebView2 profiline kaydetmeyi dener.
    /// </summary>
    /// <returns>Giriş başarılıysa <c>true</c> döndürür. Çerezlerin WebView2 profiline yazılması ayrı değerlendirilir.</returns>
    public static async Task<bool> GetLog_In_User()
    {
        bool _Status = false;
        IT_Information.LogIn_Status = false;
        Log_In_User_MESSAGE = null;
        LoginCheckpointUri = null;

        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://www.instagram.com/api/v1/web/accounts/login/ajax/");

            Uri target = new Uri("https://www.instagram.com/");
            IT_Information.LogInCookieContainer.Add(new Cookie("rur", "RVA") { Domain = target.Host });

            string enc_password = GenerateEncPassword(IT_Information.LogInPassword,
                Cookies_.web_pub_key, Cookies_.web_key_id, Cookies_.web_key_version);

            request.KeepAlive = true;
            request.Timeout = 10000;
            request.ContentType = "application/x-www-form-urlencoded";
            request.Accept = "*/*";
            request.UserAgent = LoginUserAgent;
            request.CookieContainer = new CookieContainer();
            request.Headers.Add("DNT", @"1");
            request.Headers.Add("X-IG-WWW-Claim", @"0");
            request.Headers.Add("X-Instagram-AJAX", Cookies_.rolloutHash);
            request.Headers.Add("X-Requested-With", @"XMLHttpRequest");
            request.Headers.Add("X-CSRFToken", Cookies_.csrfToken);
            request.Headers.Add("X-IG-App-ID", @"1217981644879628");
            request.Headers.Add("Origin", @"https://www.instagram.com");
            request.Headers.Add("Sec-Fetch-Site", @"same-origin");
            request.Headers.Add("Sec-Fetch-Mode", @"cors");
            request.Headers.Add("Sec-Fetch-Dest", @"empty");
            request.Referer = "https://www.instagram.com/";
            request.Headers.Set(HttpRequestHeader.AcceptLanguage, "tr-TR,tr;q=0.9");
            request.Method = "POST";
            request.ServicePoint.Expect100Continue = false;

            string body = $"username={HttpUtility.UrlEncode(IT_Information.LogInUserName)}&enc_password={HttpUtility.UrlEncode(enc_password)}&queryParams={{}}&optIntoOneTap=false";
            byte[] postBytes = Encoding.UTF8.GetBytes(body);
            request.ContentLength = postBytes.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(postBytes, 0, postBytes.Length);
            }

            try
            {
                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string result = reader.ReadToEnd();
                    var session = response.Cookies["sessionid"];

                    if (!IsValidSession(session))
                    {
                        Log_In_User_MESSAGE = DescribeUnsuccessfulLogin(result, response.StatusCode);
                    }
                    else
                    {
                        IT_Information.LogInCookie = response.Cookies;
                        IT_Information.LogInUserId = response.Cookies["ds_user_id"]?.Value;
                        IT_Information.CSRFToken = response.Cookies["csrftoken"]?.Value ?? Cookies_.csrfToken;
                        IT_Information.LogIn_Status = true;
                        _Status = true;
                        Log_In_User_MESSAGE = "Instagram oturumu açıldı.";

                        if (!await TrySaveCookiesToWebView(IT_Information.LogInUserName, response.Cookies))
                        {
                            Log_In_User_MESSAGE += " Oturum WebView2 profiline kaydedilemedi.";
                        }
                    }
                }
            }
            catch (WebException e) when (e.Status == WebExceptionStatus.ProtocolError && e.Response is HttpWebResponse)
            {
                using (var errorResponse = (HttpWebResponse)e.Response)
                using (Stream data = errorResponse.GetResponseStream())
                using (StreamReader reader = new StreamReader(data, Encoding.UTF8))
                {
                    Log_In_User_MESSAGE = DescribeUnsuccessfulLogin(reader.ReadToEnd(), errorResponse.StatusCode);
                }
            }
        }
        catch (Exception ee)
        {
            Log_In_User_MESSAGE = "Log In ERROR: " + ee.Message;
            _Status = false;
        }

        return _Status;
    }

    #endregion

    #region WebView2_Session

    /// <summary>
    /// WebView2 profilinden oturum yükleme işleminin sonuç mesajını tutar.
    /// </summary>
    public static string SaveUser_LogIn_MESSAGE { get; set; }

    // InstagramBrowserForm da BU klasörü kullanmalı
    /// <summary>
    /// Hesaba ait WebView2 veri klasörünün yolunu oluşturur.
    /// </summary>
    /// <param name="accountName">Yolun hesap klasörü bölümünde kullanılacak kullanıcı adı.</param>
    /// <returns>Klasör yolunu veya ad denetimden geçmezse <c>null</c> döndürür.</returns>
    public static string GetWebViewFolder(string accountName)
    {
        if (string.IsNullOrWhiteSpace(accountName) || accountName != accountName.Trim()
            || accountName.EndsWith(".", StringComparison.Ordinal)
            || accountName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            return null;
        }

        return Path.Combine(Application.StartupPath, "Users", accountName, "WebView2");
    }

    // Kayıtlı profili görünmeyen bir WebView2 ile açar
    /// <summary>
    /// Hesap profilini görünmeyen bir WebView2 denetleyicisiyle açar ve işlem bitince denetleyiciyi kapatır.
    /// </summary>
    /// <typeparam name="T">İşlemin dönüş türü.</typeparam>
    /// <param name="accountName">Açılacak profilin kullanıcı adı.</param>
    /// <param name="action">WebView2 örneğiyle yürütülecek işlem.</param>
    /// <returns>İşlemin sonucunu döndürür.</returns>
    private static async Task<T> UseWebViewOnUi<T>(string accountName, Func<CoreWebView2, Task<T>> action)
    {
        string folder = GetWebViewFolder(accountName)
            ?? throw new ArgumentException("Geçersiz kullanıcı adı.");
        var env = await CoreWebView2Environment.CreateAsync(userDataFolder: folder);

        using var form = new Form();
        var controller = await env.CreateCoreWebView2ControllerAsync(form.Handle);
        try
        {
            return await action(controller.CoreWebView2);
        }
        finally
        {
            controller.Close();
        }
    }
    /// <summary>
    /// Gerekirse işlemi ana formun kullanıcı arayüzü iş parçacığına aktarır.
    /// </summary>
    /// <typeparam name="T">İşlemin dönüş türü.</typeparam>
    /// <param name="accountName">Açılacak profilin kullanıcı adı.</param>
    /// <param name="action">WebView2 örneğiyle yürütülecek işlem.</param>
    /// <returns>İşlemin sonucunu döndüren görev.</returns>
    private static Task<T> UseWebView<T>(string accountName, Func<CoreWebView2, Task<T>> action)
    {
        Form main = Application.OpenForms.Count > 0 ? Application.OpenForms[0] : null;

        if (main != null && main.InvokeRequired)
            return main.Invoke(() => UseWebViewOnUi(accountName, action));

        return UseWebViewOnUi(accountName, action);
    }

    /// <summary>
    /// Kayıtlı kullanıcı adına ait WebView2 profilini açar ve oturumu yüklemeyi dener.
    /// </summary>
    /// <returns>Oturum yükleme işlemi tamamlanırsa <c>true</c>, aksi hâlde <c>false</c> döndürür.</returns>
    public static async Task<bool> GetSaveUser_LogIn()
    {
        try
        {
            return await UseWebView(IT_Information.LogInUserName, GetSaveUser_LogIn);
        }
        catch (Exception ex)
        {
            IT_Information.LogIn_Status = false;
            SaveUser_LogIn_MESSAGE = "WebView2 açılamadı: " + ex.Message;
            return false;
        }
    }

    /// <summary>
    /// WebView2 profilinden Instagram çerezlerini okur, oturum bilgilerini günceller ve ana sayfadan <c>fbDtsg</c> değerini ayıklamayı dener.
    /// </summary>
    /// <param name="web">Oturum çerezlerinin okunacağı WebView2 örneği.</param>
    /// <returns>Geçerli oturum çerezi bulunur ve işlem tamamlanırsa <c>true</c> döndürür.</returns>
    public static async Task<bool> GetSaveUser_LogIn(CoreWebView2 web)
    {
        IT_Information.LogIn_Status = false;
        IT_Information.LogInCookie = new CookieCollection();
        IT_Information.CSRFToken = string.Empty;
        IT_Information.LogInUserId = string.Empty;

        try
        {
            var list = await web.CookieManager.GetCookiesAsync("https://www.instagram.com/");

            var cookies = new CookieCollection();
            foreach (var c in list)
            {
                try { cookies.Add(c.ToSystemNetCookie()); }
                catch (CookieException) { }
            }

            if (!IsValidSession(cookies["sessionid"]))
            {
                SaveUser_LogIn_MESSAGE = "WebView2'de geçerli bir Instagram oturumu yok.";
                return false;
            }



            IT_Information.LogInCookie = cookies;

            // Çerezleri HttpWebRequest'in kullanacağı kaba aktar
            var container = new CookieContainer { PerDomainCapacity = 100, MaxCookieSize = 16384 };
            foreach (Cookie c in cookies)
            {
                try { container.Add(c); }
                catch (CookieException) { }
            }
            IT_Information.LogInCookieContainer = container;

            IT_Information.CSRFToken = cookies["csrftoken"]?.Value ?? string.Empty;
            IT_Information.LogInUserId = cookies["ds_user_id"]?.Value ?? string.Empty;
            IT_Information.LogIn_Status = true;


            string html = string.Empty;


            if (string.IsNullOrWhiteSpace(html))
            {
                using var handler = new HttpClientHandler
                {
                    CookieContainer = IT_Information.LogInCookieContainer,
                    UseCookies = true
                };
                using var client = new HttpClient(handler);
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");

                html = await client.GetStringAsync("https://instagram.com");
            }


            var match = Regex.Match(html, @"""DTSGInit(?:ial)?Data"".*?""token""\s*:\s*""([^""]+)""");
            string fbDtsg = match.Success ? match.Groups[1].Value : string.Empty;
            IT_Information.fbDtsg = fbDtsg;



            // System.IO.File.WriteAllText("instagram_source.html", cleanHtml);
            SaveUser_LogIn_MESSAGE = "Oturum WebView2'den yüklendi.";
            return true;
        }
        catch (Exception ex)
        {
            SaveUser_LogIn_MESSAGE = "Çerez okunamadı: " + ex.Message;
            return false;
        }
    }

    // Parola ile girişten sonra çerezleri WebView2 profiline yazar
    /// <summary>
    /// Verilen çerezleri hesaba ait WebView2 profiline yazar.
    /// </summary>
    /// <param name="accountName">Çerezlerin yazılacağı profilin kullanıcı adı.</param>
    /// <param name="cookies">Profile aktarılacak HTTP çerezleri.</param>
    /// <returns>Profilde <c>sessionid</c> adlı bir çerez bulunursa <c>true</c>, aksi hâlde <c>false</c> döndürür.</returns>
    private static async Task<bool> TrySaveCookiesToWebView(string accountName, CookieCollection cookies)
    {
        try
        {
            return await UseWebView(accountName, async web =>
            {
                foreach (Cookie c in cookies)
                {
                    web.CookieManager.AddOrUpdateCookie(
                        web.CookieManager.CreateCookieWithSystemNetCookie(c));
                }

                var saved = await web.CookieManager.GetCookiesAsync("https://www.instagram.com/");
                return saved.Any(c => c.Name == "sessionid");
            });
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// Oturum çerezinin varlığını, son kullanma durumunu ve değerini yerel olarak denetler.
    /// </summary>
    /// <param name="session">Denetlenecek <c>sessionid</c> çerezi.</param>
    /// <returns>Çerez yerel denetimlerden geçerse <c>true</c> döndürür.</returns>
    private static bool IsValidSession(Cookie session)
    {
        return session != null && !session.Expired && !string.IsNullOrWhiteSpace(session.Value)
            && !string.Equals(session.Value, "deleted", StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region Login_Result

    /// <summary>
    /// Giriş yanıtından ek doğrulama isteğini veya bilinen hata durumunu belirler.
    /// </summary>
    /// <param name="responseBody">Sunucudan alınan yanıt gövdesi.</param>
    /// <param name="statusCode">Yanıtın HTTP durum kodu.</param>
    /// <returns>Kullanıcıya gösterilecek sonuç mesajını döndürür.</returns>
    private static string DescribeUnsuccessfulLogin(string responseBody, HttpStatusCode statusCode)
    {
        string http = $"HTTP {(int)statusCode}";
        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var response = document.RootElement;
            if (response.ValueKind == JsonValueKind.Object)
            {
                if (response.TryGetProperty("checkpoint_url", out var checkpoint)
                    && checkpoint.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(checkpoint.GetString()))
                {
                    LoginCheckpointUri = GetInstagramCheckpointUri(checkpoint.GetString());
                    return "Instagram bu giriş için ek doğrulama istiyor.";
                }

                if (IsTrue(response, "recaptcha_needed") || IsTrue(response, "two_factor_required")
                    || IsTrue(response, "checkpoint_required") || IsTrue(response, "challenge_required")
                    || HasStatusMessage(response, "checkpoint_required") || HasStatusMessage(response, "challenge_required"))
                {
                    return "Ek doğrulama gerekiyor. Girişi Instagram ekranında tamamlayın.";
                }

                if ((response.TryGetProperty("authenticated", out var authenticated)
                        && authenticated.ValueKind == JsonValueKind.False)
                    || (response.TryGetProperty("status", out var status)
                        && status.ValueKind == JsonValueKind.String && status.GetString() == "fail"))
                {
                    return $"Instagram giriş isteğini reddetti. {http}. {GetKnownLoginError(response)}";
                }
            }
        }
        catch (JsonException)
        {
            // Beklenen biçimde olmayan yanıt
        }

        return $"Giriş sonucu doğrulanamadı. {http}. Instagram oturum çerezi vermedi.";
    }

    /// <summary>
    /// Giriş yanıtındaki bilinen hata değerlerini Türkçe mesajlara dönüştürür.
    /// </summary>
    /// <param name="response">Giriş yanıtının JSON nesnesi.</param>
    /// <returns>Bilinen hata mesajını veya sunucunun neden belirtmediğini bildiren mesajı döndürür.</returns>
    private static string GetKnownLoginError(JsonElement response)
    {
        foreach (string field in new[] { "error_type", "message" })
        {
            if (!response.TryGetProperty(field, out var value) || value.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            switch (value.GetString())
            {
                case "bad_password":
                case "incorrect_password":
                    return "Sunucu yanlış parola bildirdi.";
                case "invalid_user":
                case "invalid_username":
                    return "Sunucu kullanıcı adını tanımadı.";
                case "rate_limit_error":
                case "rate_limit_exceeded":
                    return "Sunucu istek sınırı bildirdi.";
                case "login_required":
                    return "Sunucu yeniden giriş istiyor.";
            }
        }

        if (response.TryGetProperty("authenticated", out var authenticated)
            && authenticated.ValueKind == JsonValueKind.False)
        {
            return "Yanıt authenticated=false döndü. Sunucu nedeni belirtmedi.";
        }

        return "Yanıt status=fail döndü. Sunucu nedeni belirtmedi.";
    }

    /// <summary>
    /// Ek doğrulama bağlantısının Instagram üzerindeki HTTPS doğrulama yoluna ait olduğunu denetler.
    /// </summary>
    /// <param name="checkpoint">Sunucunun döndürdüğü mutlak veya göreli bağlantı.</param>
    /// <returns>Denetimden geçen adresi veya <c>null</c> döndürür.</returns>
    private static Uri GetInstagramCheckpointUri(string checkpoint)
    {
        var instagram = new Uri("https://www.instagram.com/");
        if (!Uri.TryCreate(instagram, checkpoint, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps
            || !string.Equals(uri.Host, instagram.Host, StringComparison.OrdinalIgnoreCase)
            || !uri.IsDefaultPort || uri.UserInfo.Length != 0
            || uri.AbsolutePath != "/auth_platform/")
        {
            return null;
        }

        return uri;
    }

    /// <summary>
    /// Belirtilen JSON alanının mantıksal <c>true</c> değerine sahip olup olmadığını denetler.
    /// </summary>
    /// <param name="response">Alanı içerebilecek JSON nesnesi.</param>
    /// <param name="property">Denetlenecek alanın adı.</param>
    private static bool IsTrue(JsonElement response, string property)
    {
        return response.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.True;
    }

    /// <summary>
    /// JSON yanıtındaki <c>message</c> alanını beklenen metinle karşılaştırır.
    /// </summary>
    /// <param name="response">Giriş yanıtının JSON nesnesi.</param>
    /// <param name="expected">Beklenen mesaj değeri.</param>
    private static bool HasStatusMessage(JsonElement response, string expected)
    {
        return response.TryGetProperty("message", out var message)
            && message.ValueKind == JsonValueKind.String && message.GetString() == expected;
    }

    #endregion

    #region CryptoFunction

    /// <summary>
    /// Parolayı AES-GCM ile şifreler ve açık anahtarla korunan oturumluk simetrik anahtarla birlikte giriş isteğinin beklediği biçimde paketler.
    /// </summary>
    /// <param name="password">Şifrelenecek parola.</param>
    /// <param name="publicKey">Onaltılık biçimdeki açık anahtar.</param>
    /// <param name="keyId">Pakete yazılacak açık anahtar kimliği.</param>
    /// <param name="version">Parola paketinin başlığına yazılacak sürüm.</param>
    /// <returns>Giriş isteğinde kullanılan <c>enc_password</c> değerini döndürür.</returns>
    private static string GenerateEncPassword(string password, string publicKey, string keyId, string version)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var keyBytes = Help.HexToBytes(publicKey);

        var key = new byte[32];
        RandomNumberGenerator.Fill(key);

        var iv = new byte[12];
        var tag = new byte[16];
        var plainText = Encoding.UTF8.GetBytes(password);
        var cipherText = new byte[plainText.Length];

        using (var cipher = new AesGcm(key, tag.Length))
        {
            cipher.Encrypt(iv, plainText, cipherText, tag,
                Encoding.UTF8.GetBytes(timestamp.ToString()));
        }

        var encryptedKey = SealedPublicKeyBox.Create(key, keyBytes);
        var bytesOfLen = BitConverter.GetBytes((short)encryptedKey.Length);
        var info = new byte[] { 1, byte.Parse(keyId) };
        var bytes = info.Concat(bytesOfLen).Concat(encryptedKey).Concat(tag).Concat(cipherText);

        return $"#PWD_INSTAGRAM_BROWSER:{version}:{timestamp}:{Convert.ToBase64String(bytes.ToArray())}";
    }

    #endregion
}
