
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Net.Http;
using System.Diagnostics;

using System.Threading.Tasks;
using System.Windows.Forms;

public static class Help
{
    /*
     * If one day, my words are against science, choose science. - Mustafa Kemal Atatürk
       www.mbiyik.tr
       mbiyiktr@gmail.com
      https://github.com/mbiyiktr
    */

    #region Text Placeholder
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

    #endregion

    public static async Task<bool> CheckInternetAsync()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var sw = Stopwatch.StartNew();

            using var response = await client.GetAsync("http://www.msftconnecttest.com/connecttest.txt");
            sw.Stop();

            if (sw.ElapsedMilliseconds > 3000)
                Debug.WriteLine("İnternet yavaş görünüyor: " + sw.ElapsedMilliseconds + " ms");

            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }


#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
    public static async Task WebBrowser_Wait_Load(WebBrowser _Browser)

    {
        int waittime = 100000;
        int counter = 0;
        WebBrowserReadyState loadStatus;
        while (true)
        {
            loadStatus = _Browser.ReadyState;
            Application.DoEvents();

            if ((counter > waittime) || (loadStatus == WebBrowserReadyState.Uninitialized) || (loadStatus == WebBrowserReadyState.Loading) || (loadStatus == WebBrowserReadyState.Interactive))
            {
                foreach (HtmlElement elem in _Browser.Document.GetElementsByTagName("p"))
                {
                    string text = elem.OuterText;
                }
                break; // TODO: might not be correct. Was : Exit While
            }
            counter += 1;
        }
        counter = 0;
        while (true)
        {
            loadStatus = _Browser.ReadyState;
            Application.DoEvents();

            if (loadStatus == WebBrowserReadyState.Complete)
            {
                foreach (HtmlElement elem in _Browser.Document.GetElementsByTagName("p"))
                {
                    string text = elem.OuterText;
                }
                break; // TODO: might not be correct. Was : Exit While
            }

            counter += 1;
        }
    }

    public static string HtmlDecode(string value)
    {
        //this is my html decode :) 
        string Deger = value;

        Deger = Deger.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"").Replace("&apos;", "'");
        Deger = Deger.Replace("&nbsp;", " ").Replace("&iexcl;", "¡").Replace("&cent;", "¢").Replace("&pound;", "£").Replace("&curren;", "¤");
        Deger = Deger.Replace("&yen;", "¥").Replace("&brvbar;", "¦").Replace("&sect;", "§").Replace("&uml;", "¨").Replace("&copy;", "©");
        Deger = Deger.Replace("&ordf;", "ª").Replace("&laquo;", "«").Replace("&not;", "¬").Replace("&shy;", "").Replace("&reg;", "®");
        Deger = Deger.Replace("&macr;", "¯").Replace("&deg;", "°").Replace("&plusmn;", "±").Replace("&sup2;", "²").Replace("&sup3;", "³");
        Deger = Deger.Replace("&acute;", "´").Replace("&micro;", "µ").Replace("&para;", "¶").Replace("&middot;", "·").Replace("&cedil;", "¸");
        Deger = Deger.Replace("&sup1;", "¹").Replace("&ordm;", "º").Replace("&raquo;", "»").Replace("&frac14;", "¼").Replace("&frac12;", "½");
        Deger = Deger.Replace("&frac34;", "¾").Replace("&iquest;", "¿").Replace("&Agrave;", "À").Replace("&Aacute;", "Á").Replace("&Acirc;", "Â");
        Deger = Deger.Replace("&Atilde;", "Ã").Replace("&Auml;", "Ä").Replace("&Aring;", "Å").Replace("&AElig;", "Æ").Replace("&Ccedil;", "Ç");
        Deger = Deger.Replace("&Egrave;", "È").Replace("&Eacute;", "É").Replace("&Ecirc", "Ê").Replace("&Euml;", "Ë").Replace("&Igrave;", "Ì");
        Deger = Deger.Replace("&Iacute;", "Í").Replace("&Icirc;", "Î").Replace("&Iuml;", "Ï").Replace("&ETH;", "Ð").Replace("&Ntilde;", "Ñ");
        Deger = Deger.Replace("&Ograve;", "Ò").Replace("&Oacute;", "Ó").Replace("&Ocirc;", "Ô").Replace("&Otilde;", "Õ").Replace("&Ouml;", "Ö");
        Deger = Deger.Replace("&times;", "×").Replace("&Oslash;", "Ø").Replace("&Ugrave;", "Ù").Replace("&Uacute;", "Ú").Replace("&Ucirc;", "Û");
        Deger = Deger.Replace("&Uuml;", "Ü").Replace("&Yacute;", "Ý").Replace("&THORN;", "Þ").Replace("&szlig;", "ß").Replace("&agrave;", "à");
        Deger = Deger.Replace("&aacute;", "á").Replace("&acirc;", "â").Replace("&atilde;", "ã").Replace("&auml;", "ä").Replace("&aring;", "å");
        Deger = Deger.Replace("&aelig;", "æ").Replace("&ccedil;", "ç").Replace("&egrave;", "è").Replace("&eacute;", "é").Replace("&ecirc;", "ê");
        Deger = Deger.Replace("&euml;", "ë").Replace("&igrave;", "ì").Replace("&iacute;", "í").Replace("&icirc;", "î").Replace("&iuml;", "ï");
        Deger = Deger.Replace("&eth;", "ð").Replace("&ntilde;", "ñ").Replace("&ograve;", "ò").Replace("&oacute;", "ó").Replace("&ocirc;", "ô");
        Deger = Deger.Replace("&otilde;", "õ").Replace("&ouml;", "ö").Replace("&divide;", "÷").Replace("&oslash;", "ø").Replace("&ugrave;", "ù");
        Deger = Deger.Replace("&uacute;", "ú").Replace("&ucirc;", "û").Replace("&uuml;", "ü").Replace("&yacute;", "ý").Replace("&thorn;", "þ");
        Deger = Deger.Replace("&yuml;", "ÿ").Replace("&euro;", "€");
        Deger = Deger.Replace("#39;", "'");//'
        int Say = 31;
        string[] ReplaceList = new string[] { " ", "!", "\"", "#", "$", "%", "&", "'", "(",")","*","+",",","-",".","/",
            "0","1","2","3","4","5","6","7","8","9",":",";","<","=",">","?","@","A","B","C","D","E","F","G","H","I","J","K","L","M","N","O","P","Q","R",
            "S","T","U","V","W","X","Y","Z","[","\\","]","^","_","`","a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z",
            "{","|","}","~","DEL"};

        foreach (string i in ReplaceList)
        {
            Say++;
            Deger = Deger.Replace("&#" + Say + ";", i);
        }
        return Deger.Trim();
    }

    /// <summary>
    /// Chrome yüklüyse URL'yi Chrome ile, değilse varsayılan tarayıcıyla açar.
    /// </summary>
    /// <param name="URL">Açılacak web adresi.</param>
    public static void RunWebPage(string URL)
    {
        string chromePath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            @"Google\Chrome\Application\chrome.exe");

        if (!System.IO.File.Exists(chromePath))
        {
            chromePath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                @"Google\Chrome\Application\chrome.exe");
        }

        if (!System.IO.File.Exists(chromePath))
        {
            chromePath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Google\Chrome\Application\chrome.exe");
        }

        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = System.IO.File.Exists(chromePath) ? chromePath : URL,
            Arguments = System.IO.File.Exists(chromePath) ? $"\"{URL}\"" : string.Empty,
            UseShellExecute = true
        });
    }

    /// <summary>
    /// get text for 2 string between 
    /// </summary>
    /// <param name="SourceText"></param>
    /// <param name="StartString"></param>
    /// <param name="StopString"></param>
    /// <returns></returns>
    public static string GetText(string SourceText, string StartString, string StopString)
    {
        //source my old  blog : https://ccsharpcodesss.blogspot.com/2017/12/iki-kelime-arasndakini-bul.html
        int Start, End;

        //1 sorun yok, 0 null, 2 null degil ama kaynakta yok
        int ErrorSourceText;
        if (!string.IsNullOrEmpty(SourceText))
        { ErrorSourceText = 1; }
        else { ErrorSourceText = 0; }//kaynak bos olamaz

        int ErrorStartString;
        if (!string.IsNullOrEmpty(StartString))
        {
            if (SourceText.Contains(StartString))
            {
                ErrorStartString = 1;
            }
            else { ErrorStartString = 2; }//startstring bulunamadi
        }
        else { ErrorStartString = 0; }//startstring bos olamaz

        int ErrorStopString;
        if (!string.IsNullOrEmpty(StopString))
        {
            if (SourceText.Contains(StopString))
            {
                ErrorStopString = 1;
            }
            else { ErrorStopString = 2; }//StopString bulunamadi
        }
        else { ErrorStopString = 0; }//StopString bos olamaz

        string ReturnText = "";

        if (ErrorSourceText == 1 && ErrorStartString == 1 && ErrorStopString == 1)
        {
            Start = SourceText.IndexOf(StartString, 0) + StartString.Length;
            End = SourceText.IndexOf(StopString, Start);
            ReturnText = SourceText.Substring(Start, End - Start);
        }
        if (ErrorSourceText == 0)
        {
            ReturnText = "Metin Kaynağı boş olamaz.";
        }
        else if (ErrorSourceText == 1 && ErrorStartString == 0 && ErrorStopString == 1)
        {
            ReturnText = "Başlangıç yazısı bulunamadı.";
        }
        else if (ErrorSourceText == 1 && ErrorStartString == 1 && ErrorStopString == 0)
        {
            ReturnText = "Bitiş yazısı bulunamadı.";
        }
        else if (ErrorSourceText == 1 && ErrorStartString == 0 && ErrorStopString == 0)
        {
            ReturnText = "Başlangıç ve Bitiş yazısı bulunamadı.";
        }

        return ReturnText;
    }

    public static string StripHTML(string input)
    {
        return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", System.String.Empty);
    }

    //save_file_from_url(file_name, url);
    // string url = "URL/logo.jpg";
    // string file_name = Server.MapPath(".") + "\\logo.jpg";
    public static void Save_URL_IMAGE(string file_name, string url)
    {
        byte[] content;
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        WebResponse response = request.GetResponse();

        Stream stream = response.GetResponseStream();

        using (BinaryReader br = new BinaryReader(stream))
        {
            content = br.ReadBytes(500000);
            br.Close();
        }
        response.Close();

        FileStream fs = new FileStream(file_name, FileMode.Create);
        BinaryWriter bw = new BinaryWriter(fs);
        try
        {
            bw.Write(content);
        }
        finally
        {
            fs.Close();
            bw.Close();
        }
    }
    #region Twitter Securty Bypass

    //here twitter certificate bypass
#pragma warning disable IDE0060 // Remove unused parameter
    public static bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
#pragma warning restore IDE0060 // Remove unused parameter
    {
        return true;
    }
    #endregion


    public static string TwoListCompareMsg = string.Empty;
    /// <summary>
    /// İki ListBox aynı mı, karşılaştırma yapıyor.
    /// </summary>
    /// <param name="List1">Birinci ListBox</param>
    /// <param name="List2">İkinci ListBox</param>
    /// <returns>bool status= TwoListCompare(BirinciListBox,IkinciListBox);</returns>
    public static bool TwoListCompare(
        ListBox List1, ListBox List2)
    {
        var listOne = new System.Collections.Generic.HashSet<string>();
        var listTwo = new System.Collections.Generic.HashSet<string>();


        //any list count 0 = false
        if (List1.Items.Count == 0 || List2.Items.Count == 1)
        {
            TwoListCompareMsg = "List items not found.";
            return false;
        }
        else//add list item
        {
            foreach (string item in List1.Items)
            {
                listOne.Add(item);
            }
            foreach (string item in List2.Items)
            {
                listTwo.Add(item);
            }
        }
        //if the list is the same TRUE OR FALSE
        var result = listOne.SetEquals(listTwo);
        // clean memory
        listOne.Clear();
        listTwo.Clear();
        bool Status = Convert.ToBoolean(result.ToString());
        switch (Status.ToString())
        {
            case "True":
                TwoListCompareMsg = "The lists are the same.";
                break;
            case "False":
                TwoListCompareMsg = "The lists are not the same.";
                break;
            default:
                break;
        }
        return Status;
        // return ;
    }


    /// <summary>
    /// Kontrol edilecek değerlerin içinde aranacak değer varsa true döndürür.<br/>
    /// Büyük küçük ayrımı yapılacaksa true, yapılmayacaksa, UpLowControl false yapın.
    /// </summary>
    /// <br/>
    /// <param name="AranacakText">Bu değerin içinde arama yapılacak.</param>
    /// <param name="kontrolEdilecekDeger">Bu kelime aranacak.</param>
    /// <param name="UpLowControl">Büyük küçük kontrolü yapılsın mı?</param>
    /// <returns>AraVeKontrolEt(Bunun içinde : "merhaba bu bir haberdir.", bunlar varsa :  "Haber,tv,gazete", Büyük küçük harf kontrolü.);</returns>
    public static bool AraVeKontrolEt(
        string AranacakText,
        string kontrolEdilecekDeger,
        bool UpLowControl)
    {
        bool status = false;
        if (!string.IsNullOrEmpty(kontrolEdilecekDeger))
        {
            kontrolEdilecekDeger = kontrolEdilecekDeger.Replace(" ", "");
            //if string upper and lower control
            string[] str = !UpLowControl ? kontrolEdilecekDeger.ToLower().Split(',') : kontrolEdilecekDeger.Split(',');

            foreach (string aranan in str)
            {
                status = AranacakText.Contains(aranan.ToString());
                if (status)
                    return true;//  break;
            }

        }
        else { status = false; }


        return status;


    }


    public static bool SayiMi(this string text)
    {
        foreach (char chr in text)
        {
            if (!Char.IsNumber(chr)) return false;
        }
        return true;
    }

    public static byte[] HexToBytes(string hex)
    {
        return Enumerable.Range(0, hex.Length / 2)
            .Select(x => Convert.ToByte(hex.Substring(x * 2, 2), 16))
            .ToArray();
    }

    public static class File
    {
        public static bool FileExits(string path)
        {
            try
            {
                if (System.IO.File.Exists(path))
                {
                    return true;
                }
                else { return false; }
            }
            catch
            {

                return false;
            }
        }
    }
    public static class String
    {
        public static string DecodeFromUtf8(string Text)
        { 
            return Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(Text));
        }
        public static DateTime GetTimeNow(string Time)
        {
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(double.Parse(Time, System.Globalization.CultureInfo.InvariantCulture)).ToLocalTime();
            return dtDateTime;
        }
       
       
        public static bool IsUrlControl(string source) => Uri.TryCreate(source, UriKind.Absolute, out Uri uriResult) && uriResult.Scheme == Uri.UriSchemeHttps;

    }


}

