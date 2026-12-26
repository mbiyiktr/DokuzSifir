using DokuzSifir.API.User;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
 
public static class IT_User
    {
    #region User_Follow
    public static string Follow_UserName = string.Empty;
    public static string Return_UserId = string.Empty;
    public static string FollowUser_Message = string.Empty;
    public static string FollowUserRes_Message = string.Empty;
    public static List<string> FollowUserRes_MessageList = new List<string>();
    /// <summary>
    /// 0=Follow, 1=If it follow me, follow it - 2= If it dont follow me, unfollow
    /// </summary>
    public static int Follow_SelectOption { get; set; }




    public static async Task<bool> GetFollowUserAsync()
    {
        bool _Status = false;
        FollowUserRes_MessageList.Clear();
        FollowUserRes_Message = string.Empty;

        try
        {
            string targetUserName = Follow_UserName?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(targetUserName))
            {
                FollowUserRes_MessageList.Add("Kullanıcı adı boş.");
                FollowUser_Message = "Username is empty.";
                return false;
            }

            // 1. Çerez Yönetimi
            var container = IT_Information.LogInCookieContainer ?? new CookieContainer { PerDomainCapacity = 100, MaxCookieSize = 16384 };
            if (IT_Information.LogInCookie != null && container.Count == 0)
            {
                foreach (Cookie c in IT_Information.LogInCookie)
                {
                    try { container.Add(c); } catch { }
                }
            }

            using var handler = new HttpClientHandler
            {
                CookieContainer = container,
                UseCookies = true,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
            };

            using var client = new HttpClient(handler);
            string userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36";

            string baseDomain = "www." + "instagram.com";
            string profileUrl = $"https://{baseDomain}/{targetUserName}/";
            string searchUrl = $"https://{baseDomain}/web/search/topsearch/?context=blended&query={targetUserName}&include_reel=false";
            string graphqlUrl = $"https://{baseDomain}/api/graphql";
            string originUrl = $"https://{baseDomain}";

            var domainCookies = container.GetCookies(new Uri(originUrl + "/"));
            string csrfToken = domainCookies["csrftoken"]?.Value ?? IT_Information.CSRFToken;
            string actorId = !string.IsNullOrEmpty(IT_Information.LogInUserId)
                ? IT_Information.LogInUserId
                : (domainCookies["ds_user_id"]?.Value ?? string.Empty);

            // 2. Profil Sayfası GET (fb_dtsg, lsd ve User ID yakalamak için)
            using var getReq = new HttpRequestMessage(HttpMethod.Get, profileUrl);
            getReq.Headers.TryAddWithoutValidation("User-Agent", userAgent);
            getReq.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
            getReq.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
            getReq.Headers.TryAddWithoutValidation("Referer", originUrl + "/");
            getReq.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
            getReq.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "navigate");
            getReq.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "document");

            using var getRes = await client.SendAsync(getReq);
            string html = await getRes.Content.ReadAsStringAsync();

            string fbDtsg = Regex.Match(html, @"""DTSGInit(?:ial)?Data"".*?""token""\s*:\s*""(?<t>[^""]+)""").Groups["t"].Value;
            if (string.IsNullOrEmpty(fbDtsg)) fbDtsg = IT_Information.fbDtsg ?? string.Empty;

            string lsd = Regex.Match(html, @"""LSD""\s*,\s*\[\s*\]\s*,\s*\{\s*""token""\s*:\s*""(?<t>[^""]+)""").Groups["t"].Value;
            if (string.IsNullOrEmpty(lsd)) lsd = domainCookies["lsd"]?.Value;

            if (string.IsNullOrEmpty(actorId))
                actorId = Regex.Match(html, @"""(?:actorID|actor_id|USER_ID)""\s*:\s*""(?<id>\d+)""").Groups["id"].Value;

            if (string.IsNullOrEmpty(lsd) || string.IsNullOrEmpty(actorId))
            {
                FollowUserRes_Message = "Oturum bilgileri eksik. Instagram oturumunu yenileyin.";
                FollowUserRes_MessageList.Add(FollowUserRes_Message);
                return false;
            }

            // Hedef User ID'yi HTML'den bul, yoksa TopSearch'ten al
            Return_UserId = Regex.Match(html, @"(?:""profilePage_|""profile_id""\s*:\s*""|""target_user_id""\s*:\s*""|""user_id""\s*:\s*""|""userID""\s*:\s*"")(?<UserId>\d{5,})""?").Groups["UserId"].Value;
            if (string.IsNullOrEmpty(Return_UserId))
            {
                Return_UserId = Regex.Match(html, $@"""username""\s*:\s*""{Regex.Escape(targetUserName)}""[^}}]{{0,400}}?""(?:id|pk)""\s*:\s*""(?<UserId>\d{{5,}})""", RegexOptions.IgnoreCase).Groups["UserId"].Value;
            }

            if (string.IsNullOrEmpty(Return_UserId))
            {
                using var searchReq = new HttpRequestMessage(HttpMethod.Get, searchUrl);
                searchReq.Headers.TryAddWithoutValidation("User-Agent", userAgent);
                searchReq.Headers.TryAddWithoutValidation("Accept", "*/*");
                searchReq.Headers.TryAddWithoutValidation("X-IG-App-ID", "936619743392459");
                searchReq.Headers.TryAddWithoutValidation("X-CSRFToken", csrfToken);
                searchReq.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");
                searchReq.Headers.TryAddWithoutValidation("Referer", originUrl + "/");

                using var searchRes = await client.SendAsync(searchReq);
                if (searchRes.IsSuccessStatusCode)
                {
                    string searchJson = await searchRes.Content.ReadAsStringAsync();
                    Match m = Regex.Match(searchJson, $@"""pk""\s*:\s*""(?<UserId>\d+)""[^}}]{{0,400}}?""username""\s*:\s*""{Regex.Escape(targetUserName)}""", RegexOptions.IgnoreCase);
                    if (!m.Success)
                        m = Regex.Match(searchJson, $@"""username""\s*:\s*""{Regex.Escape(targetUserName)}""[^}}]{{0,400}}?""pk""\s*:\s*""(?<UserId>\d+)""", RegexOptions.IgnoreCase);
                    if (m.Success) Return_UserId = m.Groups["UserId"].Value;
                }
            }

            if (string.IsNullOrEmpty(Return_UserId))
            {
                FollowUserRes_MessageList.Add($"@{targetUserName} için User_Id okunamadı.");
                FollowUser_Message = "User_Id not read.";
                return false;
            }

            // 3. SENİN ÇALIŞAN SORGUN: PolarisProfilePageContentQuery (doc_id: 29442174885450179)
            string profileQueryVars = System.Text.Json.JsonSerializer.Serialize(new
            {
                enable_integrity_filters = true,
                id = Return_UserId,
                __relay_internal__pv__PolarisCannesGuardianExperienceEnabledrelayprovider = true,
                __relay_internal__pv__PolarisCASB976ProfileEnabledrelayprovider = false,
                __relay_internal__pv__PolarisProfileInformTreatmentBannerEnabledrelayprovider = false,
                __relay_internal__pv__PolarisWebSchoolsEnabledrelayprovider = false,
                __relay_internal__pv__PolarisProfileRingsGradientEnabledrelayprovider = true,
                __relay_internal__pv__PolarisLegalReportEnabledrelayprovider = false,
                __relay_internal__pv__PolarisRepostsConsumptionEnabledrelayprovider = false,
                __relay_internal__pv__PolarisShortDramaEnabledrelayprovider = true
            });

            using (var infoReq = new HttpRequestMessage(HttpMethod.Post, graphqlUrl))
            {
                infoReq.Headers.TryAddWithoutValidation("User-Agent", userAgent);
                infoReq.Headers.TryAddWithoutValidation("Accept", "*/*");
                infoReq.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
                infoReq.Headers.TryAddWithoutValidation("X-IG-App-ID", "936619743392459");
                infoReq.Headers.TryAddWithoutValidation("X-FB-LSD", lsd);
                infoReq.Headers.TryAddWithoutValidation("X-CSRFToken", csrfToken);
                infoReq.Headers.TryAddWithoutValidation("X-IG-Max-Touch-Points", "0");
                infoReq.Headers.TryAddWithoutValidation("X-FB-Friendly-Name", "PolarisProfilePageContentQuery");
                infoReq.Headers.TryAddWithoutValidation("X-ASBD-ID", "359341");
                infoReq.Headers.TryAddWithoutValidation("Origin", originUrl);
                infoReq.Headers.TryAddWithoutValidation("Referer", profileUrl);
                infoReq.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
                infoReq.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "cors");
                infoReq.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "empty");

                var infoFields = new Dictionary<string, string>
                {
                    ["av"] = actorId,
                    ["__d"] = "www",
                    ["__user"] = "0",
                    ["__a"] = "1",
                    ["dpr"] = "1",
                    ["__ccg"] = "EXCELLENT",
                    ["__comet_req"] = "7",
                    ["fb_dtsg"] = fbDtsg,
                    ["lsd"] = lsd,
                    ["__spin_b"] = "trunk",
                    ["__spin_t"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ["fb_api_caller_class"] = "RelayModern",
                    ["fb_api_req_friendly_name"] = "PolarisProfilePageContentQuery",
                    ["server_timestamps"] = "true",
                    ["variables"] = profileQueryVars,
                    ["doc_id"] = "29442174885450179"
                };

                infoReq.Content = new FormUrlEncodedContent(infoFields);
                using var infoRes = await client.SendAsync(infoReq);
                string profileJson = await infoRes.Content.ReadAsStringAsync();

                // Senin Graph_User_Info sınıfın ile verileri doğrudan ayrıştır
                Graph_User_Info.Clear_Graph_User_Info();
                Graph_User_Info.Get_Graph_User(profileJson);
            }

            bool BeniTakipEdiyorMu = Graph_User_Info.fs_followed_by;
            bool BenTakipEdiyorMuyum = Graph_User_Info.fs_following;
            bool IstekGonderilmisMi = Graph_User_Info.fs_outgoing_request;

            FollowUser_Message = "Succesfully User_Id read.";
            _Status = true;

            string ResponseMessage = string.Empty;

            string seniTakipMetni = BeniTakipEdiyorMu ? $"@{targetUserName} seni takip ediyor" : $"@{targetUserName} seni takip etmiyor";
            ResponseMessage += $"{seniTakipMetni} {DateTime.Now}\n";
            FollowUserRes_MessageList.Add(seniTakipMetni);

            string senTakipMetni = BenTakipEdiyorMuyum
                ? $"@{targetUserName} takip ediyorsun"
                : (IstekGonderilmisMi ? $"@{targetUserName} takip isteği gönderilmiş" : $"@{targetUserName} takip etmiyorsun");
            ResponseMessage += $"{senTakipMetni} {DateTime.Now}\n";
            FollowUserRes_MessageList.Add(senTakipMetni);
            // 4. Seçilen İşleme Göre Aksiyon Belirleme
            bool _Follows = false;
            bool _UnFollows = false;
            switch (Follow_SelectOption)
            {
                case 0: // Takip Et
                    if (!BenTakipEdiyorMuyum && !IstekGonderilmisMi)
                    {
                        _Follows = true;
                        FollowUserRes_MessageList.Add($"@{targetUserName} takip edilecek");
                    }
                    else
                    {
                        FollowUserRes_MessageList.Add($"@{targetUserName} zaten takip ediliyor veya istek gönderilmiş");
                    }
                    break;
                case 1: // Seni takip ediyorsa takip et
                    if (BeniTakipEdiyorMu && !BenTakipEdiyorMuyum && !IstekGonderilmisMi)
                    {
                        _Follows = true;
                        FollowUserRes_MessageList.Add($"@{targetUserName} seni takip ettiği için takip edilecek");
                    }
                    else
                    {
                        FollowUserRes_MessageList.Add(BeniTakipEdiyorMu
                        ? $"@{targetUserName} zaten takip ediliyor"
                        : $"@{targetUserName} seni takip etmediği için takip edilmedi");
                    }
                    break;
                case 2: // Seni takip etmiyorsa takipten çık
                    if (!BeniTakipEdiyorMu && (BenTakipEdiyorMuyum || IstekGonderilmisMi))
                    {
                        _UnFollows = true;
                        FollowUserRes_MessageList.Add($"@{targetUserName} seni takip etmediği için takipten çıkılacak");
                    }
                    else
                    {
                        FollowUserRes_MessageList.Add(BeniTakipEdiyorMu
                        ? $"@{targetUserName} seni takip ettiği için takipten çıkılmadı"
                        : $"@{targetUserName} zaten takip edilmiyor");
                    }
                    break;
                case 3: // Koşulsuz Takipten Çık
                    if (BenTakipEdiyorMuyum || IstekGonderilmisMi)
                    {
                        _UnFollows = true;
                        FollowUserRes_MessageList.Add($"@{targetUserName} takipten çıkılacak");
                    }
                    else
                    {
                        FollowUserRes_MessageList.Add($"@{targetUserName} zaten takip edilmiyor");
                    }
                    break;
            }
            // 5. GraphQL Takip Etme / Takipten Çıkma İsteği
            if (_Follows || _UnFollows)
            {
                string friendlyName = _UnFollows ? "usePolarisUnfollowMutation" : "usePolarisFollowMutation";
                string docId = _UnFollows ? "27789106940691111" : "26508036048874888";
                string variablesJson = System.Text.Json.JsonSerializer.Serialize(new
                {
                    target_user_id = Return_UserId,
                    container_module = "profile",
                    nav_chain = "PolarisProfilePostsTabRoot:profilePage:1:via_cold_start"
                });
                using var postReq = new HttpRequestMessage(HttpMethod.Post, graphqlUrl);
                postReq.Headers.TryAddWithoutValidation("User-Agent", userAgent);
                postReq.Headers.TryAddWithoutValidation("Accept", "/");
                postReq.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
                postReq.Headers.TryAddWithoutValidation("X-IG-App-ID", "936619743392459");
                postReq.Headers.TryAddWithoutValidation("X-FB-LSD", lsd);
                postReq.Headers.TryAddWithoutValidation("X-CSRFToken", csrfToken);
                postReq.Headers.TryAddWithoutValidation("X-FB-Friendly-Name", friendlyName);
                postReq.Headers.TryAddWithoutValidation("X-ASBD-ID", "359341");
                postReq.Headers.TryAddWithoutValidation("Origin", originUrl);
                postReq.Headers.TryAddWithoutValidation("Referer", profileUrl);
                postReq.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
                postReq.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "cors");
                postReq.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "empty");
                var formFields = new Dictionary<string, string>
                {
                    ["av"] = actorId,
                    ["__d"] = "www",
                    ["__user"] = "0",
                    ["__a"] = "1",
                    ["dpr"] = "1",
                    ["__ccg"] = "EXCELLENT",
                    ["__comet_req"] = "7",
                    ["fb_dtsg"] = fbDtsg,
                    ["lsd"] = lsd,
                    ["__spin_b"] = "trunk",
                    ["__spin_t"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ["__crn"] = "comet.igweb.PolarisProfilePostsTabRoute",
                    ["fb_api_caller_class"] = "RelayModern",
                    ["fb_api_req_friendly_name"] = friendlyName,
                    ["server_timestamps"] = "true",
                    ["variables"] = variablesJson,
                    ["doc_id"] = docId
                };
                postReq.Content = new FormUrlEncodedContent(formFields);
                using var postRes = await client.SendAsync(postReq);
                string response_POST = await postRes.Content.ReadAsStringAsync();
                if (_UnFollows)
                {
                    bool ok = postRes.IsSuccessStatusCode &&
                    !response_POST.Contains(@"""errors""") &&
                    (response_POST.Contains(@"""following"":false") ||
                    response_POST.Contains(@"""xdt_destroy_friendship""") ||
                    response_POST.Contains(@"""data"""));
                    string sonucMesaji = ok ? $"@{targetUserName} takipten çıktın" : $"@{targetUserName} takipten çıkamadın!";
                    ResponseMessage += $"{sonucMesaji} {DateTime.Now}\n";
                    FollowUserRes_MessageList.Add(sonucMesaji);
                    _Status = ok;
                }
                else
                {
                    if (response_POST.Contains(@"""following"":true") || response_POST.Contains(@"""following"""))
                    {
                        ResponseMessage += $"@{targetUserName} takip ettin {DateTime.Now}\n";
                        FollowUserRes_MessageList.Add($"@{targetUserName} takip ettin");
                        _Status = true;
                    }
                    else if (response_POST.Contains(@"""outgoing_request"":true") || response_POST.Contains(@"""requested"""))
                    {
                        ResponseMessage += $"@{targetUserName} takip isteği gönderildi {DateTime.Now}\n";
                        FollowUserRes_MessageList.Add($"@{targetUserName} takip isteği gönderildi");
                        _Status = true;
                    }
                    else
                    {
                        ResponseMessage += $"@{targetUserName} takip edemedin! {DateTime.Now}\n";
                        FollowUserRes_MessageList.Add($"@{targetUserName} takip edemedin!");
                        _Status = false;
                    }
                }
            }
            FollowUserRes_Message = ResponseMessage;
        }
        catch (Exception e)
        {
            FollowUserRes_MessageList.Add($"FollowUser_Message ERROR: {e.Message}");
            FollowUser_Message = $"FollowUser_Message ERROR:\n{e.Message}";
            _Status = false;
        }
        return _Status;
    }




    #endregion

    /// <summary>
    /// Exe'nin yanında bulunan users klasöründeki kayıtlı kullanıcı sayısını döndürür.
    /// </summary>
    public static int RegUserCount
    {
        get
        {
            string basePath = Path.Combine(AppContext.BaseDirectory, "users");

            if (!Directory.Exists(basePath))
                return 0;

            int count = 0;
            foreach (string dir in Directory.GetDirectories(basePath))
            {
                string userName = Path.GetFileName(dir);
                string webViewPath = Path.Combine(dir, "WebView2", "EBWebView");
                string legacyTcfPath = Path.Combine(dir, $"{userName}.tcf");

                if (Directory.Exists(webViewPath) || File.Exists(legacyTcfPath))
                    count++;
            }

            return count;
        }
        set { }
    }


}

