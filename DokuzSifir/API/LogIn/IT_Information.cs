using System.Net;

/*
 * If one day, my words are against science, choose science. - Mustafa Kemal Atatürk
   www.mbiyik.tr
   mbiyiktr@gmail.com
  https://github.com/mbiyiktr
*/

/// <summary>
/// Oturum bilgilerini, oturum çerezlerini ve isteklerde kullanılan belirteçleri tutar.
/// </summary>
public static class IT_Information
{
    /// <summary>
    /// Kullanıcının oturum açıp açmadığını gösterir.
    /// </summary>
    public static bool LogIn_Status = false;

    /// <summary>
    /// Oturum açmak için kullanılan kullanıcı adını tutar.
    /// </summary>
    public static string LogInUserName = "";

    /// <summary>
    /// Oturum açmak için kullanılan parolayı tutar.
    /// </summary>
    public static string LogInPassword = "";

    /// <summary>
    /// Oturum açan kullanıcının kimliğini tutar.
    /// </summary>
    public static string LogInUserId = "";

    /// <summary>
    /// HTTP isteklerinde kullanılacak çerezleri alan adı ve yol bilgisine göre saklar.
    /// </summary>
    public static CookieContainer LogInCookieContainer = new CookieContainer();

    /// <summary>
    /// Oturuma ait çerezleri bir koleksiyon olarak tutar.
    /// </summary>
    public static CookieCollection LogInCookie = new CookieCollection();

    /// <summary>
    /// Kullanıcılara ait dosyaların bulunduğu dizinin yolunu tutar.
    /// </summary>
    public static string UsersDirectoryPath = "";

    /// <summary>
    /// Siteler arası istek sahteciliğine (CSRF) karşı doğrulama belirtecini tutar.
    /// </summary>
    public static string CSRFToken = "";

    /// <summary>
    /// İsteklerde kullanılan <c>fb_dtsg</c> doğrulama belirtecini tutar.
    /// </summary>
    public static string fbDtsg = "";

    #region Cookie

    #endregion
}