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


/// <summary>
/// Instagram gönderilerinin beğeni durumunu okur ve seçilen beğeni işlemini yürütür.
/// </summary>
public static class IT_Post
{

    /// <summary>
    /// Beğeni durumu okunacak Instagram gönderisinin URL'sini tutar.
    /// </summary>
    public static string PostUrl { get; set; }
    /// <summary>
    /// Son gönderi işleminin özet mesajını tutar.
    /// </summary>
    public static string LikeUnlikePost_Message = string.Empty;
    /// <summary>
    /// Son çağrının gönderi kimliği, beğeni durumu ve işlem sonucuyla ilgili mesajlarını tutar.
    /// </summary>
    public static List<string> LikeUnlike_MessageList = new List<string>();
    /// <summary>
    /// 0=Like, 1=Unlike
    /// </summary>
    /// <remarks>
    /// <c>0</c> beğenmek, <c>1</c> beğeniyi kaldırmak için kullanılır.
    /// </remarks>
    public static int LikeUnlike_SelectOption { get; set; }


    /// <summary>
    /// Oturum çerezleriyle gönderi sayfasını okur ve beğeni durumunu denetler.
    /// Seçilen işlem mevcut durumu değiştirecekse GraphQL isteği gönderir.
    /// </summary>
    /// <returns>
    /// Yanıt başarı ölçütlerini karşılarsa veya istek gönderilmeden akış tamamlanırsa <c>true</c> döndürür.
    /// Kendi gönderisiyle ilgili yerel kontrol de <c>true</c> döndürür. Hata durumunda <c>false</c> döndürür.
    /// </returns>
    public static async Task<bool> GetPostLikeUnlikeAsync()
    {
        bool _Status = false;
        LikeUnlikePost_Message = string.Empty;
        LikeUnlike_MessageList.Clear();

        if (string.IsNullOrWhiteSpace(PostUrl) || !Uri.TryCreate(PostUrl, UriKind.Absolute, out Uri? validUri) || !validUri.Host.Contains("instagram.com"))
        {
            LikeUnlikePost_Message = "Geçersiz Instagram gönderi URL'si.";
            LikeUnlike_MessageList.Add(LikeUnlikePost_Message);
            return false;
        }

        try
        {
            // 1. Çerez Yönetimi
            var container = IT_Information.LogInCookieContainer ?? new CookieContainer();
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
            string graphqlUrl = $"https://{baseDomain}/api/graphql";
            string originUrl = $"https://{baseDomain}";

            // 2. Gönderi Sayfası GET İsteği
            using var getReq = new HttpRequestMessage(HttpMethod.Get, PostUrl);
            getReq.Headers.TryAddWithoutValidation("User-Agent", userAgent);
            getReq.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
            getReq.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
            getReq.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "none");
            getReq.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "navigate");
            getReq.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "document");

            using var getRes = await client.SendAsync(getReq);
            getRes.EnsureSuccessStatusCode();
            string html = await getRes.Content.ReadAsStringAsync();

            // Kendi gönderine işlem yapma kontrolü
            if (html.Contains($"\"username\":\"{IT_Information.LogInUserName}\",\"blocked_by_viewer"))
            {
                LikeUnlikePost_Message = $"Kendi gönderine işlem yapamazsın {DateTime.Now}\n";
                LikeUnlike_MessageList.Add("Kendi gönderine işlem yapamazsın.");
                return true;
            }

            // Dinamik Token ve ID Ayıklama (En az 15 haneli Media ID öncelikli)
            string mediaId = Regex.Match(html, @"(?:instagram://media\?id=|""media_id""\s*:\s*""|""pk""\s*:\s*"")(?<id>\d{15,})").Groups["id"].Value;
            if (string.IsNullOrEmpty(mediaId))
                mediaId = Regex.Match(html, @"(?:instagram://media\?id=|""media_id""\s*:\s*"")(?<id>\d+)").Groups["id"].Value;

            string fbDtsg = Regex.Match(html, @"""DTSGInit(?:ial)?Data"".*?""token""\s*:\s*""(?<t>[^""]+)""").Groups["t"].Value;
            if (string.IsNullOrEmpty(fbDtsg)) fbDtsg = IT_Information.fbDtsg ?? string.Empty;

            string lsd = Regex.Match(html, @"""LSD""\s*,\s*\[\s*\]\s*,\s*\{\s*""token""\s*:\s*""(?<t>[^""]+)""").Groups["t"].Value;
            string actorId = Regex.Match(html, @"""(?:actorID|actor_id|USER_ID)""\s*:\s*""(?<id>\d+)""").Groups["id"].Value;
            string trackingToken = Regex.Match(html, @"""tracking_token""\s*:\s*""(?<t>[^""]+)""").Groups["t"].Value;

            var cookies = container.GetCookies(new Uri(originUrl + "/"));
            string csrfToken = cookies["csrftoken"]?.Value ?? IT_Information.CSRFToken;
            if (string.IsNullOrEmpty(lsd)) lsd = cookies["lsd"]?.Value;

            if (string.IsNullOrEmpty(mediaId))
            {
                LikeUnlike_MessageList.Add("Post not found (Media ID okunamadı).");
                LikeUnlikePost_Message = "Post not found.";
                return false;
            }

            LikeUnlike_MessageList.Add($"Post Id: {mediaId}");

            // Beğeni durumu kontrolü (Tüm güncel Polaris JSON alanları dahil)
            bool isLiked = Regex.IsMatch(html, @"""(?:viewer_has_liked|has_liked|is_liked)""\s*:\s*true");
            LikeUnlike_MessageList.Add(isLiked ? "Bu paylaşımı beğenmişsin." : "Bu paylaşımı beğenmemişsin.");

            bool shouldLike = (LikeUnlike_SelectOption == 0 && !isLiked);
            bool shouldUnlike = (LikeUnlike_SelectOption == 1 && isLiked);

            if (!shouldLike && !shouldUnlike)
            {
                LikeUnlike_MessageList.Add(LikeUnlike_SelectOption == 0
                    ? "Paylaşımı önceden beğenmişsin"
                    : "Paylaşımı zaten beğenmemişsin");
                LikeUnlikePost_Message = "İşlem gerekmiyor.";
                return true;
            }

            // 3. Çalışan GraphQL Ayarları (Like vs Unlike ayrımı)
            string friendlyName = shouldLike
                ? "usePolarisLikeMediaXIGLikeMutation"
                : "usePolarisLikeMediaXIGUnlikeMutation";

            string docId = shouldLike
                ? "29239450962377927"//like
                : "29985658267787028";//unlike

            string variablesJson = shouldLike
                ? JsonSerializer.Serialize(new
                {
                    include_hidden_likes_string_variant = true,
                    input = new
                    {
                        actor_id = actorId,
                        client_mutation_id = "1",
                        container_module = "single_post",
                        media_id = mediaId,
                        tracking_token = trackingToken
                    }
                })
                : JsonSerializer.Serialize(new
                {
                    include_hidden_likes_string_variant = true,
                    input = new
                    {
                        actor_id = actorId,
                        client_mutation_id = "1",
                        media_id = mediaId,
                        tracking_token = trackingToken
                    }
                });

            if (string.IsNullOrEmpty(lsd))
            {
                LikeUnlikePost_Message = "Oturum bilgileri eksik. Instagram oturumunu yenileyin.";
                LikeUnlike_MessageList.Add(LikeUnlikePost_Message);
                return false;
            }

            using var postReq = new HttpRequestMessage(HttpMethod.Post, graphqlUrl);
            //bunları yazmasakta olur ama yazalım
            postReq.Headers.TryAddWithoutValidation("sec-ch-ua-full-version-list", @"""Google Chrome"";v=""159.0.8154.59"", ""Not/A)Brand"";v=""8.0.0.0"", ""Chromium"";v=""159.0.8154.59""");
            postReq.Headers.TryAddWithoutValidation("sec-ch-ua-platform", @"""Windows""");
            postReq.Headers.TryAddWithoutValidation("sec-ch-ua", @"""Google Chrome"";v=""159"", ""Not/A)Brand"";v=""8"", ""Chromium"";v=""159""");
            postReq.Headers.TryAddWithoutValidation("sec-ch-ua-model", @"""""");
            postReq.Headers.TryAddWithoutValidation("sec-ch-ua-mobile", "?0");
            postReq.Headers.TryAddWithoutValidation("X-IG-App-ID", "936619743392459");
            postReq.Headers.TryAddWithoutValidation("X-FB-LSD", lsd);
            postReq.Headers.TryAddWithoutValidation("X-CSRFToken", csrfToken);
            postReq.Headers.TryAddWithoutValidation("X-IG-Max-Touch-Points", "0");
            postReq.Headers.TryAddWithoutValidation("X-FB-Friendly-Name", friendlyName);
            postReq.Headers.TryAddWithoutValidation("X-ASBD-ID", "359341");
            postReq.Headers.TryAddWithoutValidation("sec-ch-prefers-color-scheme", "light");
            postReq.Headers.TryAddWithoutValidation("User-Agent", userAgent);
            postReq.Headers.TryAddWithoutValidation("sec-ch-ua-platform-version", @"""19.0.0""");
            postReq.Headers.TryAddWithoutValidation("Accept", "*/*");
            postReq.Headers.TryAddWithoutValidation("Origin", originUrl);
            postReq.Headers.TryAddWithoutValidation("Sec-Fetch-Site", "same-origin");
            postReq.Headers.TryAddWithoutValidation("Sec-Fetch-Mode", "cors");
            postReq.Headers.TryAddWithoutValidation("Sec-Fetch-Dest", "empty");
            postReq.Headers.TryAddWithoutValidation("Referer", PostUrl);
            postReq.Headers.TryAddWithoutValidation("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");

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
                ["__crn"] = "comet.igweb.PolarisDesktopPostRoute",
                ["fb_api_caller_class"] = "RelayModern",
                ["fb_api_req_friendly_name"] = friendlyName,
                ["server_timestamps"] = "true",
                ["variables"] = variablesJson,
                ["doc_id"] = docId
            };

            postReq.Content = new FormUrlEncodedContent(formFields);

            using var postRes = await client.SendAsync(postReq);
            string response_POST = await postRes.Content.ReadAsStringAsync();

            bool isSuccess = postRes.IsSuccessStatusCode &&
                             !response_POST.Contains(@"""errors""") &&
                             (response_POST.Contains(@"""xdt_mark_media_like""") ||
                              response_POST.Contains(@"""xdt_mark_media_unlike""") ||
                              response_POST.Contains(@"""status"":""ok""") ||
                              response_POST.Contains(@"""data"""));

            if (shouldLike)
            {
                LikeUnlike_MessageList.Add(isSuccess ? $"Beğendin: {mediaId}" : $"Beğenemedin!: {mediaId}");
            }
            else
            {
                LikeUnlike_MessageList.Add(isSuccess ? $"Beğenmekten vazgeçtin: {mediaId}" : $"Beğenmekten vazgeçemedin!: {mediaId}");
            }

            LikeUnlikePost_Message = "Succesfully Get read.";
            _Status = isSuccess;
        }
        catch (HttpRequestException e)
        {
            LikeUnlike_MessageList.Add("LikeUnlikePost_Message ERROR: URL'de bir sorun var!");
            LikeUnlike_MessageList.Add(e.Message);
            LikeUnlikePost_Message = $"LikeUnlikePost_Message ERROR: URL'de bir sorun var!\n{e.Message}";
            _Status = false;
        }
        catch (Exception e)
        {
            LikeUnlike_MessageList.Add($"LikeUnlikePost_Message ERROR: {e.Message}");
            LikeUnlikePost_Message = $"LikeUnlikePost_Message ERROR:\n{e.Message}";
            _Status = false;
        }
        return _Status;
    }


}
