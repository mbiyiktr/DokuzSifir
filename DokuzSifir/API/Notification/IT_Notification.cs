using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


public static class IT_Notification
{
    public static class Notification
    {
        public static int Count { get; set; }
        /// <summary>
        /// timestamp aktarirken tarihi donusturuyorum direkt tarihi aliyor
        /// </summary>
        public static List<DateTime> timestamp = new List<DateTime>();
        public static List<string> id = new List<string>();
        public static List<string> username = new List<string>();
        public static List<string> full_name = new List<string>();
        public static List<string> profile_pic_url = new List<string>();
        public static List<bool> requested_by_viewer = new List<bool>();
        /// <summary>
        /// beni takip etti ise true
        /// </summary>
        public static List<bool> followed_by_viewer = new List<bool>();
    }

    private static int SayBaBa { get; set; }
    public static string Notification_GET_MESSAGE { get; set; } = string.Empty;

    public static async Task<bool> Notification_GET()
    {
        #region Default_Load
        Notification.Count = 0;
        SayBaBa = 0;
        Notification.timestamp.Clear();
        Notification.id.Clear();
        Notification.username.Clear();
        Notification.full_name.Clear();
        Notification.profile_pic_url.Clear();
        Notification.requested_by_viewer.Clear();
        Notification.followed_by_viewer.Clear();
        #endregion

        bool Status = false;

        try
        {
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

            using var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(15)
            };

            string baseDomain = "www." + "instagram.com";
            string originUrl = $"https://{baseDomain}";
            string inboxUrl = $"https://{baseDomain}/api/v1/news/inbox/?mark_as_seen=false&timezone_offset=10800";

            var cookies = container.GetCookies(new Uri(originUrl + "/"));
            string csrfToken = cookies["csrftoken"]?.Value ?? IT_Information.CSRFToken;

            using var request = new HttpRequestMessage(HttpMethod.Get, inboxUrl);
            request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36");
            request.Headers.TryAddWithoutValidation("Accept", "*/*");
            request.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
            request.Headers.TryAddWithoutValidation("X-IG-App-ID", "936619743392459");
            request.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");
            request.Headers.TryAddWithoutValidation("Referer", $"{originUrl}/accounts/activity/");
            request.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
            request.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "cors");
            request.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "empty");

            if (!string.IsNullOrEmpty(csrfToken))
            {
                request.Headers.TryAddWithoutValidation("X-CSRFToken", csrfToken);
            }

            using var response = await client.SendAsync(request);
            string responseResult = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode || responseResult.Contains("loginForm") || responseResult.Contains("/accounts/login/"))
            {
                Notification_GET_MESSAGE = "Notification Not Read. PLEASE ACCOUNT LOG IN!";
                return false;
            }

            // 1. Güncel API v1 News Inbox JSON formatını ayrıştır
            using (JsonDocument doc = JsonDocument.Parse(responseResult))
            {
                JsonElement root = doc.RootElement;
                ProcessStoriesArray(root, "new_stories");
                ProcessStoriesArray(root, "old_stories");
                ProcessStoriesArray(root, "aymf");
            }

            // 2. Eğer v1 formatından kayıt çıkmadıysa eski GraphQL "node" desenini yedek olarak tara
            if (Notification.Count == 0 && responseResult.Contains(@"""node"""))
            {
                foreach (Match match in Regex.Matches(responseResult, @"""node"":\{(?<User_Info>.*?)\}\}\},\{", RegexOptions.Singleline))
                {
                    if (!match.Success) continue;

                    string cut = match.Groups["User_Info"].Value;
                    string uName = Help.GetText(cut, @"""username"":""", @""",""");
                    if (string.IsNullOrWhiteSpace(uName)) continue;

                    SayBaBa++;
                    Notification.Count = SayBaBa;

                    string tsRaw = Help.GetText(cut, @"""timestamp"":", @",""");
                    Notification.timestamp.Add(!string.IsNullOrEmpty(tsRaw) ? Help.String.GetTimeNow(tsRaw) : DateTime.Now);
                    Notification.id.Add(Help.GetText(cut, @"{""id"":""", @""","""));
                    Notification.username.Add(uName);
                    Notification.full_name.Add(WebUtility.HtmlDecode(Help.GetText(cut, @"""full_name"":""", @""",""")));
                    Notification.profile_pic_url.Add(Help.GetText(cut, @"""profile_pic_url"":""", @""","""));

                    bool reqByViewer = Regex.IsMatch(cut, @"""requested_by_viewer""\s*:\s*true");
                    bool folByViewer = Regex.IsMatch(cut, @"""(?:followed_by_viewer|following)""\s*:\s*true");

                    Notification.requested_by_viewer.Add(reqByViewer);
                    Notification.followed_by_viewer.Add(folByViewer);
                }
            }

            Status = true;
            Notification_GET_MESSAGE = "Notification Read Succesfuly";
        }
        catch (HttpRequestException e)
        {
            Notification_GET_MESSAGE = "Notification_GET_MESSAGE ERROR: URL'de bir sorun var! " + e.Message;
            Status = false;
        }
        catch (Exception e)
        {
            Notification_GET_MESSAGE = "Notification Read ERROR: " + e.Message;
            Status = false;
        }

        return Status;
    }

    private static void ProcessStoriesArray(JsonElement root, string arrayPropertyName)
    {
        if (!root.TryGetProperty(arrayPropertyName, out JsonElement stories) || stories.ValueKind != JsonValueKind.Array)
            return;

        foreach (JsonElement story in stories.EnumerateArray())
        {
            if (!story.TryGetProperty("args", out JsonElement args))
                continue;

            string userName = string.Empty;
            string userId = string.Empty;
            string fullName = string.Empty;
            string profilePic = string.Empty;
            bool isFollowing = false;
            bool isRequested = false;
            DateTime storyTime = DateTime.Now;

            // Zaman damgası
            if (args.TryGetProperty("timestamp", out JsonElement tsEl))
            {
                if (tsEl.ValueKind == JsonValueKind.Number && tsEl.TryGetDouble(out double unixSec))
                    storyTime = DateTimeOffset.FromUnixTimeSeconds((long)unixSec).LocalDateTime;
                else if (tsEl.ValueKind == JsonValueKind.String && double.TryParse(tsEl.GetString(), out double unixStr))
                    storyTime = DateTimeOffset.FromUnixTimeSeconds((long)unixStr).LocalDateTime;
            }

            // Kullanıcı adı (links dizisi veya profile_name üzerinden)
            if (args.TryGetProperty("profile_name", out JsonElement profNameEl))
                userName = profNameEl.GetString() ?? string.Empty;

            if (string.IsNullOrEmpty(userName) && args.TryGetProperty("links", out JsonElement links) && links.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement link in links.EnumerateArray())
                {
                    if (link.TryGetProperty("type", out JsonElement typeEl) && typeEl.GetString() == "user")
                    {
                        if (link.TryGetProperty("id", out JsonElement idEl))
                            userId = idEl.ToString();
                        break;
                    }
                }
            }

            if (args.TryGetProperty("profile_id", out JsonElement profIdEl))
                userId = profIdEl.ToString();

            if (args.TryGetProperty("profile_image", out JsonElement profImgEl))
                profilePic = profImgEl.GetString() ?? string.Empty;

            // Takip durumu (inline_follow nesnesi içinden)
            if (args.TryGetProperty("inline_follow", out JsonElement inlineFollow) && inlineFollow.ValueKind == JsonValueKind.Object)
            {
                if (inlineFollow.TryGetProperty("following", out JsonElement folEl) && folEl.ValueKind == JsonValueKind.True)
                    isFollowing = true;

                if (inlineFollow.TryGetProperty("outgoing_request", out JsonElement reqEl) && reqEl.ValueKind == JsonValueKind.True)
                    isRequested = true;

                if (inlineFollow.TryGetProperty("user_info", out JsonElement uInfo) && uInfo.ValueKind == JsonValueKind.Object)
                {
                    if (uInfo.TryGetProperty("username", out JsonElement uNameEl))
                        userName = uNameEl.GetString() ?? userName;
                    if (uInfo.TryGetProperty("full_name", out JsonElement fNameEl))
                        fullName = fNameEl.GetString() ?? string.Empty;
                    if (uInfo.TryGetProperty("pk", out JsonElement pkEl))
                        userId = pkEl.ToString();
                    if (uInfo.TryGetProperty("profile_pic_url", out JsonElement picEl))
                        profilePic = picEl.GetString() ?? profilePic;
                }
            }
            if (string.IsNullOrWhiteSpace(userName))
                continue;
            SayBaBa++;
            Notification.Count = SayBaBa;
            Notification.timestamp.Add(storyTime);
            Notification.id.Add(userId);
            Notification.username.Add(userName);
            Notification.full_name.Add(WebUtility.HtmlDecode(fullName));
            Notification.profile_pic_url.Add(profilePic);
            Notification.requested_by_viewer.Add(isRequested);
            Notification.followed_by_viewer.Add(isFollowing);
        }
    }
}

