using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DokuzSifir.API.User
{
    /// <summary>
    /// Instagram erişimini kontrol eder, profil sayfasını okur ve profil ile takip bilgilerini sorgular.
    /// </summary>
    public static class Graph_User_Function
    {
        /// <summary>
        /// Arayüzde art arda düğme tıklamalarının işleme alınmasını önlemek için kullanılan meşguliyet bayrağıdır.
        /// </summary>
        public static bool _isBusy = false; // buton spam'ini engellemek için



        /// <summary>
        /// İnternet bağlantısını hızlıca test eder.
        /// true = internete çıkabiliyor, false = bağlantı yok / erişemiyor.
        /// </summary>
        /// <returns>
        /// Instagram ana sayfası isteği başarılı bir HTTP durum kodu döndürürse <c>true</c> döndürür.
        /// HTTP hatasında, zaman aşımında veya başka bir istisnada <c>false</c> döndürür.
        /// </returns>
        public static async Task<bool> CheckInternetAsync()
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression =
                        DecompressionMethods.GZip |
                        DecompressionMethods.Deflate |
                        DecompressionMethods.Brotli
                };

                using (var client = new HttpClient(handler))
                {
                    // 5 saniye içinde cevap gelmezse "yok" say
                    client.Timeout = TimeSpan.FromSeconds(5);

                    var sw = Stopwatch.StartNew();

                    using (var response = await client.GetAsync("https://www.instagram.com/"))
                    {
                        sw.Stop();

                        if (!response.IsSuccessStatusCode)
                            return false;

                        if (sw.ElapsedMilliseconds > 3000)
                        {
                            Debug.WriteLine("İnternet yavaş görünüyor: " + sw.ElapsedMilliseconds + " ms");
                        }

                        return true;
                    }
                }
            }
            catch
            {
                // DNS, timeout, vs: internete çıkamıyor kabul et
                return false;
            }
        }


        /// <summary>
        /// .NET 9 HttpClient ile verilen kullanıcı adının profil HTML'ini asenkron çeker.
        /// </summary>
        /// <param name="userName">Profil sayfası istenecek Instagram kullanıcı adı.</param>
        /// <returns>Profil isteğinin ham HTML yanıt gövdesini döndürür.</returns>
        /// <exception cref="HttpRequestException">İstek başarısız olduğunda veya sunucu başarısız bir HTTP durum kodu döndürdüğünde oluşabilir.</exception>
        public static async Task<string> GetInstagramProfileHtmlAsync(string userName)
        {
            string baseDomain = "www." + "instagram.com";
            string url = $"https://{baseDomain}/{userName}/";

            using var handler = new HttpClientHandler
            {
                CookieContainer = IT_Information.LogInCookieContainer ?? new CookieContainer(),
                UseCookies = true,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
            };

            using var client = new HttpClient(handler);
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36");
            request.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            request.Headers.TryAddWithoutValidation("Referer", $"https://{baseDomain}/");
            request.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
            request.Headers.TryAddWithoutValidation("Cache-Control", "max-age=0");

            if (!string.IsNullOrEmpty(IT_Information.CSRFToken))
            {
                request.Headers.TryAddWithoutValidation("X-CSRFToken", IT_Information.CSRFToken);
            }

            request.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "document");
            request.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "navigate");
            request.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
            request.Headers.TryAddWithoutValidation("Sec-Fetch-User", "?1");
            request.Headers.TryAddWithoutValidation("Upgrade-Insecure-Requests", "1");
            request.Headers.TryAddWithoutValidation("dpr", "1");
            request.Headers.TryAddWithoutValidation("sec-ch-prefers-color-scheme", "light");
            request.Headers.TryAddWithoutValidation("sec-ch-ua", @"""Google Chrome"";v=""159"", ""Not/A)Brand"";v=""8"", ""Chromium"";v=""159""");
            request.Headers.TryAddWithoutValidation("sec-ch-ua-full-version-list", @"""Google Chrome"";v=""159.0.8154.59"", ""Not/A)Brand"";v=""8.0.0.0"", ""Chromium"";v=""159.0.8154.59""");
            request.Headers.TryAddWithoutValidation("sec-ch-ua-mobile", "?0");
            request.Headers.TryAddWithoutValidation("sec-ch-ua-model", @"""""");
            request.Headers.TryAddWithoutValidation("sec-ch-ua-platform", @"""Windows""");
            request.Headers.TryAddWithoutValidation("sec-ch-ua-platform-version", @"""19.0.0""");

            using var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>
        /// .NET 9 HttpClient ile profil sayfasını çekip UserId ve güncel PolarisProfilePageContentQuery takip/profil detaylarını alır.
        /// </summary>
        /// <param name="userName">Profil ve takip bilgileri sorgulanacak Instagram kullanıcı adı.</param>
        /// <returns>
        /// GraphQL yanıtı <c>Graph_User_Info.Get_Graph_User</c> metoduna iletilir ve çağrı istisnasız tamamlanırsa <c>true</c> döndürür.
        /// Ön koşullar sağlanmazsa, kullanıcı kimliği bulunamazsa veya sorgu sırasında istisna oluşursa <c>false</c> döndürür.
        /// </returns>
        /// <remarks>
        /// Kullanıcı kimliği bulunamazsa profil HTML'ini <c>profile_error.html</c> dosyasına yazmayı dener.
        /// </remarks>
        public static async Task<bool> FetchInstagramFollowInfoAsync(string userName)
        {
            if (!IT_Information.LogIn_Status)
            {
                MessageBox.Show("Önce hesaba giriş yapmalısın (IT_Information.LogIn_Status = false).");
                return false;
            }

            if (!await CheckInternetAsync())
            {
                MessageBox.Show("İnternet bağlantısı yok gibi görünüyor.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("Kullanıcı adı boş olamaz.");
                return false;
            }

            try
            {
                string baseDomain = "www." + "instagram.com";
                string profileUrl = $"https://{baseDomain}/{userName}/";
                string graphqlUrl = $"https://{baseDomain}/api/graphql";
                string originUrl = $"https://{baseDomain}";

                // ========== 1. İSTEK: PROFİL SAYFASI ==========
                string firstResponse = await GetInstagramProfileHtmlAsync(userName);

                // HTML içinden güncel fb_dtsg, lsd ve actorId yakala
                Match dtsgMatch = Regex.Match(firstResponse, @"""DTSGInit(?:ial)?Data"".*?""token""\s*:\s*""(?<Token>[^""]+)""");
                if (dtsgMatch.Success)
                {
                    IT_Information.fbDtsg = dtsgMatch.Groups["Token"].Value;
                }

                Match lsdMatch = Regex.Match(firstResponse, @"""LSD""\s*,\s*\[\s*\]\s*,\s*\{\s*""token""\s*:\s*""(?<Lsd>[^""]+)""");
                string activeLsd = lsdMatch.Success ? lsdMatch.Groups["Lsd"].Value : IT_Information.LogInCookieContainer?.GetCookies(new Uri(originUrl + "/"))["lsd"]?.Value;

                string activeActorId = !string.IsNullOrEmpty(IT_Information.LogInUserId)
                    ? IT_Information.LogInUserId
                    : Regex.Match(firstResponse, @"""(?:actorID|actor_id|USER_ID)""\s*:\s*""(?<ActorId>\d+)""").Groups["ActorId"].Value;

                if (string.IsNullOrEmpty(activeActorId) || string.IsNullOrEmpty(activeLsd))
                {
                    MessageBox.Show("Oturum bilgileri eksik. Instagram oturumunu yenileyin.");
                    return false;
                }

                // Hedef User ID yakalama
                string get_userid = Help.GetText(firstResponse, @"""props"":{""id"":""", @""",""show_suggested_profiles");
                if (string.IsNullOrWhiteSpace(get_userid))
                {
                    Match userMatch = Regex.Match(firstResponse, @"(?:""profilePage_|""profile_id""\s*:\s*""|""target_user_id""\s*:\s*""|""user_id""\s*:\s*""|""userID""\s*:\s*"")(?<UserId>\d{5,})""?");
                    if (userMatch.Success)
                        get_userid = userMatch.Groups["UserId"].Value;
                }

                if (string.IsNullOrWhiteSpace(get_userid))
                {
                    Match blockMatch = Regex.Match(firstResponse, $@"""username""\s*:\s*""{Regex.Escape(userName)}""[^}}]{{0,400}}?""(?:id|pk)""\s*:\s*""(?<UserId>\d{{5,}})""", RegexOptions.IgnoreCase);
                    if (blockMatch.Success)
                        get_userid = blockMatch.Groups["UserId"].Value;
                }

                if (string.IsNullOrWhiteSpace(get_userid))
                {
                    string errPath = Path.Combine(Application.StartupPath, "profile_error.html");
                    await File.WriteAllTextAsync(errPath, firstResponse, Encoding.UTF8);

                    MessageBox.Show(
                        "Kullanıcı ID alınamadı. Profil sayfası beklenen formatta değil.\n" +
                        "Ham cevap profile_error.html dosyasına kaydedildi.");
                    return false;
                }

                await Task.Delay(500);

                // ========== 2. İSTEK: GÜNCEL GRAPHQL TAKİP / PROFİL BİLGİSİ ==========
                using var handler = new HttpClientHandler
                {
                    CookieContainer = IT_Information.LogInCookieContainer ?? new CookieContainer(),
                    UseCookies = true,
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
                };

                using var client = new HttpClient(handler);
                using var postRequest = new HttpRequestMessage(HttpMethod.Post, graphqlUrl);

                postRequest.Headers.TryAddWithoutValidation("sec-ch-ua-full-version-list", @"""Google Chrome"";v=""159.0.8154.59"", ""Not/A)Brand"";v=""8.0.0.0"", ""Chromium"";v=""159.0.8154.59""");
                postRequest.Headers.TryAddWithoutValidation("sec-ch-ua-platform", @"""Windows""");
                postRequest.Headers.TryAddWithoutValidation("sec-ch-ua", @"""Google Chrome"";v=""159"", ""Not/A)Brand"";v=""8"", ""Chromium"";v=""159""");
                postRequest.Headers.TryAddWithoutValidation("sec-ch-ua-model", @"""""");
                postRequest.Headers.TryAddWithoutValidation("sec-ch-ua-mobile", "?0");
                postRequest.Headers.TryAddWithoutValidation("X-IG-App-ID", "936619743392459");
                postRequest.Headers.TryAddWithoutValidation("X-FB-LSD", activeLsd);
                postRequest.Headers.TryAddWithoutValidation("X-IG-Max-Touch-Points", "0");
                postRequest.Headers.TryAddWithoutValidation("X-FB-Friendly-Name", "PolarisProfilePageContentQuery");
                postRequest.Headers.TryAddWithoutValidation("X-ASBD-ID", "359341");
                postRequest.Headers.TryAddWithoutValidation("sec-ch-prefers-color-scheme", "light");
                postRequest.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36");
                postRequest.Headers.TryAddWithoutValidation("sec-ch-ua-platform-version", @"""19.0.0""");
                postRequest.Headers.TryAddWithoutValidation("Accept", "*/*");
                postRequest.Headers.TryAddWithoutValidation("Origin", originUrl);
                postRequest.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
                postRequest.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "cors");
                postRequest.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "empty");
                postRequest.Headers.TryAddWithoutValidation("Referer", profileUrl);
                postRequest.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");

                if (!string.IsNullOrEmpty(IT_Information.CSRFToken))
                {
                    postRequest.Headers.TryAddWithoutValidation("X-CSRFToken", IT_Information.CSRFToken);
                }

                string variablesJson = System.Text.Json.JsonSerializer.Serialize(new
                {
                    enable_integrity_filters = true,
                    id = get_userid,
                    __relay_internal__pv__PolarisCannesGuardianExperienceEnabledrelayprovider = true,
                    __relay_internal__pv__PolarisCASB976ProfileEnabledrelayprovider = false,
                    __relay_internal__pv__PolarisProfileInformTreatmentBannerEnabledrelayprovider = false,
                    __relay_internal__pv__PolarisWebSchoolsEnabledrelayprovider = false,
                    __relay_internal__pv__PolarisProfileRingsGradientEnabledrelayprovider = true,
                    __relay_internal__pv__PolarisLegalReportEnabledrelayprovider = false,
                    __relay_internal__pv__PolarisRepostsConsumptionEnabledrelayprovider = false,
                    __relay_internal__pv__PolarisShortDramaEnabledrelayprovider = true
                });

                var formFields = new Dictionary<string, string>
                {
                    ["av"] = activeActorId,
                    ["__d"] = "www",
                    ["__user"] = "0",
                    ["__a"] = "1",
                    ["dpr"] = "1",
                    ["__ccg"] = "EXCELLENT",
                    ["__comet_req"] = "7",
                    ["fb_dtsg"] = IT_Information.fbDtsg ?? string.Empty,
                    ["lsd"] = activeLsd,
                    ["__spin_b"] = "trunk",
                    ["__spin_t"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ["fb_api_caller_class"] = "RelayModern",
                    ["fb_api_req_friendly_name"] = "PolarisProfilePageContentQuery",
                    ["server_timestamps"] = "true",
                    ["variables"] = variablesJson,
                    ["doc_id"] = "29442174885450179"
                };
                postRequest.Content = new FormUrlEncodedContent(formFields);
                using var postResponse = await client.SendAsync(postRequest);
                string secondResponse = await postResponse.Content.ReadAsStringAsync();
                Graph_User_Info.Clear_Graph_User_Info();
                Graph_User_Info.Get_Graph_User(secondResponse);

                //File.WriteAllText(Application.StartupPath + "//response.html", secondResponse);
                // Help.RunWebPage(Application.StartupPath + "response.html");
                return true;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Ağ/HTTP hatası oluştu: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message);
                return false;
            }
        }

    }
}
