using DokuzSifir.API.User;
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DokuzSifir
{    /*
     * If one day, my words are against science, choose science. - Mustafa Kemal Atatürk
       www.mbiyik.tr
       mbiyiktr@gmail.com
      https://github.com/mbiyiktr
    */

    public partial class FrmMain : Form
    {
        // İnternet durumunu tutan field (zaten vardır muhtemelen)
        private bool EthernetConStatus_;

        int _KacinciHesapislemyapiyor = 0;
        public FrmMain() => InitializeComponent();






        private void FrmMain_Load(object sender, EventArgs e)
        {

            BtnRefreshUsers_.PerformClick();
            //thread
            CheckForIllegalCrossThreadCalls = false;
            Thread User = new Thread(new ThreadStart(FileControlAcces));
            User.Start();
            RefreshUser();

            //menu item click 
            //bulksaveuserToolStripMenuItem.Click += new System.EventHandler(this.MenuOpenBulkAccLogIn_Click);
            openusersdirectoryToolStripMenuItem.Click += new System.EventHandler(this.MenuOpenBulkAccLogIn_Click);
            exitToolStripMenuItem.Click += new System.EventHandler(this.MenuOpenBulkAccLogIn_Click);
        }
        private void MenuOpenBulkAccLogIn_Click(object sender, System.EventArgs e)
        {
            string Name = (sender as ToolStripMenuItem).Name;
            //if (Name == "bulksaveuserToolStripMenuItem")
            //{
            //    Forms.BulkAccLogIn frm = new Forms.BulkAccLogIn();
            //    frm.Show();
            //}
            /* else*/
            if (Name == "openusersdirectoryToolStripMenuItem")
            {
                System.Diagnostics.Process.Start(Environment.GetEnvironmentVariable("WINDIR") + @"\explorer.exe", Application.StartupPath + @"users");
            }
            else if (Name == "exitToolStripMenuItem")
            {
                Environment.Exit(-1);

            }


        }


        #region Buttons_
        private void RefreshUser()
        {
            if (ListRegUsers_.InvokeRequired)
            {
                ListRegUsers_.Invoke(new Action(RefreshUser));
                return;
            }

            ListRegUsers_.Items.Clear();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                DirectoryInfo di = new DirectoryInfo(path);
                DirectoryInfo[] dirs = di.GetDirectories();

                foreach (DirectoryInfo dir in dirs)
                {
                    string webViewPath = Path.Combine(dir.FullName, "WebView2", "EBWebView");
                    string tcfPath = Path.Combine(dir.FullName, dir.Name + ".tcf");

                    if (Directory.Exists(webViewPath) || File.Exists(tcfPath))
                    {
                        ListRegUsers_.Items.Add(dir.Name);
                    }
                }
            }
        }


        private int RegUserListCount = 0;


        bool _TakipStop = false;


        private async void AllLikeUnlikeToPost_Async()
        {
            BtnLikeUnLikeClick.Enabled = false;
            BtnExitUsers_.Enabled = false;

            _KacinciHesapislemyapiyor = 0;
            RegUserListCount = 0;

            string islemText = RlikeoptionPost.Checked ? "Beğeni" : "Beğenmekten vazgeç";
            if (RlikeoptionPost.Checked) IT_Post.LikeUnlike_SelectOption = 0;
            else if (RunlikeoptionPost.Checked) IT_Post.LikeUnlike_SelectOption = 1;

            ListAllLikeUnLikeLog.Items.Clear();

            try
            {
                var di = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "users"));
                DirectoryInfo[] dirs = di.Exists ? di.GetDirectories() : Array.Empty<DirectoryInfo>();

                foreach (DirectoryInfo dir in dirs)
                {
                    RegUserListCount++;

                    try
                    {
                        // Eski .tcf yerine güncel WebView2 oturum klasörü kontrolü
                        if (!Directory.Exists(Path.Combine(dir.FullName, "WebView2", "EBWebView")))
                        {
                            LblNowuserName.Text = "@null";
                            LblNowuserName.ForeColor = Color.Red;
                            ListAllLikeUnLikeLog.Items.Add($"@{dir.Name} için kayıtlı oturum yok.");
                            continue;
                        }

                        _KacinciHesapislemyapiyor++;
                        IT_Information.LogInUserName = dir.Name;

                        TSS_Lbl_.Text = $"{islemText} Başladı.. @{dir.Name} giriş yapılıyor. ({DateTime.Now})";
                        ListAllLikeUnLikeLog.Items.Add($"@{dir.Name} giriş yapılıyor.");

                        if (!await IT_LogIn.GetSaveUser_LogIn())
                        {
                            LblNowuserName.Text = "@null";
                            LblNowuserName.ForeColor = Color.Red;
                            ListAllLikeUnLikeLog.Items.Add(IT_LogIn.SaveUser_LogIn_MESSAGE);
                            continue;
                        }

                        LblNowuserName.Text = $"{_KacinciHesapislemyapiyor}. hesap @{dir.Name}";
                        LblNowuserName.ForeColor = Color.Green;

                        ListAllLikeUnLikeLog.Items.Add("____________________________________");
                        ListAllLikeUnLikeLog.Items.Add($">> @{dir.Name} giriş yapıldı.");
                        TSS_Lbl_.Text = $"{islemText} Başladı.. @{dir.Name} giriş yapıldı. ({DateTime.Now})";

                        // Beğeni / Vazgeçme isteği (Güncel AllFollowToUser_Async yapınla uyumlu)
                        if (await Task.Run(() => IT_Post.GetPostLikeUnlikeAsync()))
                        {
                            foreach (string item in IT_Post.LikeUnlike_MessageList)
                            {
                                ListAllLikeUnLikeLog.Items.Add(item);
                            }
                        }
                        else
                        {
                            ListAllLikeUnLikeLog.Items.Add(IT_Post.LikeUnlikePost_Message);
                        }

                        TSS_Lbl_.Text = $"{islemText} işleniyor.. ({RegUserListCount}/{dirs.Length}) -- ({DateTime.Now})";
                        ListAllLikeUnLikeLog.Items.Add($"<< @{dir.Name} {islemText.ToLower()} işlemi tamamlandı.");
                        ListAllLikeUnLikeLog.Items.Add("-----------------------------------");
                    }
                    catch (Exception userEx)
                    {
                        ListAllLikeUnLikeLog.Items.Add($"[HATA] @{dir.Name}: {userEx.Message}");
                    }
                    finally
                    {
                        ListeyiAsagiKaydirGulum(ListAllLikeUnLikeLog);
                    }

                    // Hesaplar arası kısa bekleme
                    if (RegUserListCount < dirs.Length)
                    {
                        await Task.Delay(Random.Shared.Next(1500, 3000));
                    }
                }

                ListAllLikeUnLikeLog.Items.Add("BİTTİ...");
                ListeyiAsagiKaydirGulum(ListAllLikeUnLikeLog);
            }
            catch (Exception ex)
            {
                ListAllLikeUnLikeLog.Items.Add($"Kritik hata: {ex.Message}");
            }
            finally
            {
                BtnFollowAllUser.Enabled = true;
                BtnLikeUnLikeClick.Enabled = true;
                BtnExitUsers_.Enabled = true;
                BtnReadNotification.Enabled = true;
            }
        }


        private async void BtnFollowAllUser_Click(object sender, EventArgs e)
        {
            if (!EthernetConStatus_)
            {
                MessageBox.Show("İnternet Bağlantını Kontrol Et.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (TxtFollowUserName.Text.Length <= 3)
            {
                MessageBox.Show("User Name Min Lenght 4!.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (TxtFollowUserName.Text.Contains("@"))
            {
                MessageBox.Show("dont write @ inside User Name!", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                MessageBox.Show("User Directory Not Found. Try Again", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (BtnFollowAllUser.Text == "işlemi Durdur")
            {
                DialogResult _YesNo = MessageBox.Show("işlemi durdurmak istiyorsan EVET butonuna bas\n", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (_YesNo == DialogResult.Yes)
                {
                    _TakipStop = true;
                }
            }
            else if (BtnFollowAllUser.Text == "Başlatmak İçin Tıkla")
            {
                _TakipStop = false;
                BtnFollowAllUser.Text = "işlemi Durdur";
                await AllFollowToUser_Async();
            }
        }

        private async Task AllFollowToUser_Async()
        {
            _KacinciHesapislemyapiyor = 0;
            RegUserListCount = 0;
            IT_User.Follow_UserName = TxtFollowUserName.Text.Trim();
            ListAllRegUserLog.Items.Clear();

            var di = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "users"));
            DirectoryInfo[] dirs = di.Exists ? di.GetDirectories() : Array.Empty<DirectoryInfo>();

            foreach (DirectoryInfo dir in dirs)
            {
                if (_TakipStop)
                {
                    _TakipStop = false;
                    TSS_Lbl_.Text = "İşlem iptal edildi (" + DateTime.Now + ")";
                    ListAllRegUserLog.Items.Add(TSS_Lbl_.Text);
                    break;
                }

                RegUserListCount++;

                if (!Directory.Exists(Path.Combine(dir.FullName, "WebView2", "EBWebView")))
                {
                    ListAllRegUserLog.Items.Add("@" + dir.Name + " için kayıtlı oturum yok.");
                    continue;
                }

                _KacinciHesapislemyapiyor++;
                IT_Information.LogInUserName = dir.Name;
                ListAllRegUserLog.Items.Add("@" + dir.Name + " giriş yapılıyor.");

                if (!await IT_LogIn.GetSaveUser_LogIn())
                {
                    LblNowuserName.Text = "@null";
                    LblNowuserName.ForeColor = Color.Red;
                    ListAllRegUserLog.Items.Add(IT_LogIn.SaveUser_LogIn_MESSAGE);
                    continue;
                }

                LblNowuserName.Text = _KacinciHesapislemyapiyor + ". hesap @" + dir.Name;
                LblNowuserName.ForeColor = Color.Green;

                if (string.Equals(IT_User.Follow_UserName, dir.Name, StringComparison.OrdinalIgnoreCase))
                {
                    ListAllRegUserLog.Items.Add("Kendini takip edemezsin.");
                    continue;
                }

                if (RoptionFollow.Checked) IT_User.Follow_SelectOption = 0;
                else if (RoptionifFollowit.Checked) IT_User.Follow_SelectOption = 1;
                else if (RoptionifFollowMeUnfollow2.Checked) IT_User.Follow_SelectOption = 2;

                bool isSuccess = await IT_User.GetFollowUserAsync();


                // Hem başarılı hem başarısız durumda FollowUserRes_MessageList içindeki tüm açıklamaları aktar
                if (IT_User.FollowUserRes_MessageList != null && IT_User.FollowUserRes_MessageList.Count > 0)
                {
                    foreach (string item in IT_User.FollowUserRes_MessageList)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                            ListAllRegUserLog.Items.Add(item);
                    }
                }
                else if (!isSuccess && !string.IsNullOrWhiteSpace(IT_User.FollowUser_Message))
                {
                    ListAllRegUserLog.Items.Add(IT_User.FollowUser_Message);
                }

                TSS_Lbl_.Text = $"Takip işleniyor.. ({RegUserListCount}/{dirs.Length}) -- ({DateTime.Now})";
                ListeyiAsagiKaydirGulum(ListAllRegUserLog);
            }

            ListAllRegUserLog.Items.Add("BİTTİ...");
            BtnFollowAllUser.Text = "Başlatmak İçin Tıkla";
            BtnFollowAllUser.Enabled = true;
            BtnLikeUnLikeClick.Enabled = true;
            BtnExitUsers_.Enabled = true;
            BtnReadNotification.Enabled = true;
        }


        private async void BtnLogInUsers__Click(object sender, EventArgs e)
        {
            string accountName = TxtUserName.Text.Trim();
            string password = TxtPassword.Text;
            string webViewKlasoru = IT_LogIn.GetWebViewFolder(accountName);

            if (accountName.Length <= 3 || webViewKlasoru == null)
            {
                MessageBox.Show(this, "Geçerli bir Instagram kullanıcı adı yazın.", "Instagram",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BtnLogInUsers_.Enabled = false;
            try
            {
                EthernetConStatus_ = await Help.CheckInternetAsync();
                if (!EthernetConStatus_)
                {
                    MessageBox.Show(this, "Ağ bağlantısını kontrol edin.", "Instagram",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                IT_Information.LogInUserName = accountName;
                IT_Information.LogInPassword = password;
                IT_Information.UsersDirectoryPath = Path.Combine(Application.StartupPath, "Users");

                if (Directory.Exists(Path.Combine(webViewKlasoru, "EBWebView")))
                {
                    var choice = DialogResult.Yes;
                    if (!string.IsNullOrEmpty(password))
                    {
                        choice = MessageBox.Show(this,
                            "Kayıtlı oturum kullanılsın mı? Hayır seçeneği parolayla yeni giriş yapar.",
                            "Instagram girişi", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    }

                    if (choice == DialogResult.Yes)
                    {
                        await Func_RegLogInUser(accountName);

                        // Oturum yoksa ya da düşmüşse tarayıcıdan giriş yaptır
                        if (!IT_Information.LogIn_Status)
                            InstagramBrowserForm.Open(accountName);
                        return;
                    }

                    if (choice != DialogResult.No)
                        return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    InstagramBrowserForm.Open(accountName);
                    return;
                }

                if (password.Length <= 3)
                {
                    MessageBox.Show(this, "Geçerli bir parola girin.", "Instagram",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await Func_LogInUser(accountName);
            }
            finally
            {
                BtnLogInUsers_.Enabled = !IT_Information.LogIn_Status;
            }
        }
        private void BtnExitUsers__Click(object sender, EventArgs e)
        {
            Lbl_Acc_Status.ForeColor = Color.Red;

            BtnLogInUsers_.Enabled = true;
            BtnExitUsers_.Enabled = false;
            IT_Information.LogInUserName = string.Empty;
            IT_Information.LogInPassword = string.Empty;
            IT_Information.LogIn_Status = false;

            IT_Information.LogInUserId = string.Empty;
            IT_Information.LogInCookie = null;

            LblNowuserName.Text = "Bekleniyor..";
            LblNowuserName.ForeColor = Color.Black;
        }
        private void BtnRefreshUsers__Click(object sender, EventArgs e)
        {
            RefreshUser();
        }
        #endregion

        #region Functions
        /// <summary>
        /// hesaba sifirdan giris yap
        /// </summary>
        private async Task Func_LogInUser(string accountName)
        {
            Lbl_Acc_Status.ForeColor = Color.Red;
            BtnLogInUsers_.Enabled = false;
            BtnExitUsers_.Enabled = false;
            #region Log_In          
            //> 1. istek cerezi cek
            if (await Task.Run(IT_LogIn.GetFirst_Get))
            {
                await Task.Delay(1000);
                //2. istek hesaba giris yap
                if (await Task.Run(IT_LogIn.GetLog_In_User))
                {
                    LblNowuserName.Text = "@" + TxtUserName.Text;
                    LblNowuserName.ForeColor = Color.Green;
                    BtnRefreshUsers_.PerformClick();
                    Lbl_Acc_Status.ForeColor = Color.Green;
                    BtnLogInUsers_.Enabled = false;
                    BtnExitUsers_.Enabled = true;
                    TabTools.Enabled = true;
                    MessageBox.Show(IT_LogIn.Log_In_User_MESSAGE, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else//hesaba girerken hata veriyorsa hata mesaji dondur
                {
                    LblNowuserName.Text = "@kullanıcıad?bo?";
                    LblNowuserName.ForeColor = Color.Red;
                    Lbl_Acc_Status.ForeColor = Color.Red;
                    BtnLogInUsers_.Enabled = true;
                    BtnExitUsers_.Enabled = false;
                    TabTools.Enabled = false;
                    ShowLoginFailure(accountName);
                }


            }
            else//1. istekte hata cikarsa hata mesaji dondur
            {
                LblNowuserName.Text = "@kullanıcıad?bo?";
                LblNowuserName.ForeColor = Color.Red;
                Lbl_Acc_Status.ForeColor = Color.Red;
                BtnLogInUsers_.Enabled = true;
                BtnExitUsers_.Enabled = false;
                TabTools.Enabled = false;
                MessageBox.Show(IT_LogIn.First_Get_MESSAGE, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            #endregion
        }
        private void ShowLoginFailure(string accountName)
        {
            if (IT_LogIn.LoginCheckpointUri == null)
            {
                MessageBox.Show(this, IT_LogIn.Log_In_User_MESSAGE, "Instagram", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            OfferInstagramBrowser(accountName, IT_LogIn.Log_In_User_MESSAGE);
        }

        private void OfferInstagramBrowser(string accountName, string message)
        {
            var answer = MessageBox.Show(this,
                message + Environment.NewLine + Environment.NewLine
                    + "Instagram uygulama içindeki tarayıcıda açılsın mı?",
                "Instagram girişi", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                InstagramBrowserForm.Open(accountName);
            }
        }

        /// <summary>
        /// kaydedilen hesaba giris yap
        /// </summary>
        private async Task Func_RegLogInUser(string accountName)
        {

            BtnLogInUsers_.Enabled = false;
            BtnExitUsers_.Enabled = false;
            #region SaveAccount_Log_In

            //> kaydedilen hesaba giris yap
            if (await IT_LogIn.GetSaveUser_LogIn())
            {
                LblNowuserName.Text = "@" + TxtUserName.Text;
                LblNowuserName.ForeColor = Color.Green;
                Lbl_Acc_Status.ForeColor = Color.Green;
                BtnLogInUsers_.Enabled = false;
                BtnExitUsers_.Enabled = true; TabTools.Enabled = true;

                MessageBox.Show(IT_LogIn.SaveUser_LogIn_MESSAGE, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else//hesaba girerken hata veriyorsa hata mesaji dondur
            {
                LblNowuserName.Text = "@null";
                LblNowuserName.ForeColor = Color.Red;
                Lbl_Acc_Status.ForeColor = Color.Red;
                BtnLogInUsers_.Enabled = true;
                BtnExitUsers_.Enabled = false; TabTools.Enabled = false;

                OfferInstagramBrowser(accountName, IT_LogIn.SaveUser_LogIn_MESSAGE);
            }

            #endregion
        }



        #endregion



        // Asıl iş yapan fonksiyon
        private bool _isChecking = false;

        private async Task ThreadCheckUpAsync()
        {
            // Zaten çalışıyorsa tekrar girme
            if (_isChecking)
                return;

            _isChecking = true;

            try
            {
                // Kayıtlı kullanıcı sayısı label'ı
                LblinforRegList.Text = "Kayıtlı Kullanıcı Sayısı: " + IT_User.RegUserCount;

                // Kullanıcı klasörü yolu - path düzgün olsun
                IT_Information.UsersDirectoryPath = Path.Combine(Application.StartupPath, "Users");

                // Directory.Exists kontrolü şart değil ama okunaklı
                if (!Directory.Exists(IT_Information.UsersDirectoryPath))
                {
                    Directory.CreateDirectory(IT_Information.UsersDirectoryPath);
                }

                try
                {
                    // İnternet kontrolü (Help.CheckInternetAsync => Task<bool> olmalı)
                    EthernetConStatus_ = await Help.CheckInternetAsync();

                    if (!EthernetConStatus_)
                    {
                        TSS_Lbl_.Text = "İnternet bağlantınız bulunamadı.";
                    }
                    else
                    {
                        TSS_Lbl_.Text = "İnternet bağlantısı mevcut.";
                    }
                }
                catch (Exception ex)
                {
                    // Olası hatalarda bar'a bilgi bas
                    TSS_Lbl_.Text = "Bağlantı kontrolünde hata: " + ex.Message;
                }
            }
            finally
            {
                _isChecking = false;
            }
        }


        private async void Timer_Tick(object sender, EventArgs e)
        {
            await ThreadCheckUpAsync();

        }

        private void CHPassword_CheckedChanged(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = CHPassword.Checked ? true : false;
        }

        private void ListeyiAsagiKaydirGulum(ListBox List)
        {
            int nItems = (int)(List.Height / List.ItemHeight);
            List.TopIndex = List.Items.Count - nItems;
        }

        int _BildirimislemSirasi = 0;
        bool _BildirimStop = false;

        private async Task _Bildirim2(string dirName)
        {
            if (await IT_Notification.Notification_GET())
            {
                if (IT_Notification.Notification.Count == 0)
                {
                    ListFollowed.Items.Add($"@{dirName} için yeni bildirim bulunamadı.");
                    return;
                }

                for (int i = 0; i < IT_Notification.Notification.Count; i++)
                {
                    _BildirimislemSirasi++;
                    if (_BildirimStop)
                    {
                        return;
                    }

                    string UserName_ = IT_Notification.Notification.username[i];
                    int Minutes_ = (int)Math.Round((DateTime.Now - IT_Notification.Notification.timestamp[i]).TotalMinutes);
                    ListFollowed.Items.Add("Bildirim: " + Minutes_.ToString() + " dakika önce");
                    ListFollowed.Items.Add("kullanıcı adı @" + UserName_);
                    ListFollowed.Items.Add("kullanıcı ismi " + IT_Notification.Notification.full_name[i]);
                    ListeyiAsagiKaydirGulum(ListFollowed);

                    IT_User.Follow_UserName = UserName_;

                    // Kendini takip etme
                    if (string.Equals(dirName, UserName_, StringComparison.OrdinalIgnoreCase))
                    {
                        ListFollowed.Items.Add("Kendine işlem yapamazsın.");
                    }
                    else
                    {
                        if (RoptionFollow2.Checked) { IT_User.Follow_SelectOption = 0; }
                        else if (RoptionifFollowit2.Checked) { IT_User.Follow_SelectOption = 1; }
                        else if (RoptionifFollowMeUnfollow.Checked) { IT_User.Follow_SelectOption = 2; }

                        // Doğrudan await ile UI thread güvenliğini koruyarak çalıştır
                        bool followOk = await IT_User.GetFollowUserAsync();
                        if (followOk)
                        {
                            foreach (string item in IT_User.FollowUserRes_MessageList)
                            {
                                ListFollowed.Items.Add(item);
                            }
                        }
                        else
                        {
                            if (IT_User.FollowUserRes_MessageList.Count > 0)
                            {
                                foreach (string item in IT_User.FollowUserRes_MessageList)
                                {
                                    ListFollowed.Items.Add(item);
                                }
                            }
                            else
                            {
                                ListFollowed.Items.Add(IT_User.FollowUser_Message);
                            }
                        }

                        if (_BildirimislemSirasi != IT_Notification.Notification.Count)
                        {
                            TSS_Lbl_.Text = $"Bildirimler Yükleniyor.. ({_BildirimislemSirasi}/{IT_Notification.Notification.Count}) -- ({DateTime.Now})";
                        }
                        else
                        {
                            TSS_Lbl_.Text = $"Bildirimler Yüklendi.. ({_BildirimislemSirasi}/{IT_Notification.Notification.Count}) -- ({DateTime.Now})";
                        }

                        ListFollowed.Items.Add("____________________________________");
                        ListeyiAsagiKaydirGulum(ListFollowed);
                    }
                }

                ListFollowed.Items.Add("BİTTİ...");
            }
            else
            {
                BtnExitUsers_.Enabled = true;
                BtnReadNotification.Text = "Başlatmak İçin Tıkla";
                ListFollowed.Items.Add(IT_Notification.Notification_GET_MESSAGE);
            }
        }

        private async Task _BildirimTakipEdenleriTakipEtAsync()
        {
            _KacinciHesapislemyapiyor = 0;
            RegUserListCount = 0;
            BtnExitUsers_.Enabled = false;
            ListFollowed.Items.Clear();

            string path = Path.Combine(AppContext.BaseDirectory, "users");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                ListFollowed.Items.Add("Kayıtlı kullanıcı klasörü bulunamadı.");
                BtnFollowAllUser.Enabled = true;
                BtnLikeUnLikeClick.Enabled = true;
                BtnExitUsers_.Enabled = true;
                BtnReadNotification.Text = "Başlatmak İçin Tıkla";
                return;
            }

            _BildirimislemSirasi = 0;
            TSS_Lbl_.Text = $"Bildirimler Okunmaya Başlandı.. ({DateTime.Now})";

            DirectoryInfo di = new DirectoryInfo(path);
            DirectoryInfo[] dirs = di.GetDirectories();

            foreach (DirectoryInfo dir in dirs)
            {
                if (_BildirimStop)
                {
                    _BildirimStop = false;
                    TSS_Lbl_.Text = $"işlem iptal edildi ({DateTime.Now})";
                    ListFollowed.Items.Add($"işlem iptal edildi ({DateTime.Now})");
                    break;
                }

                RegUserListCount++;
                string webViewPath = Path.Combine(dir.FullName, "WebView2", "EBWebView");
                string legacyTcfPath = Path.Combine(dir.FullName, dir.Name + ".tcf");

                if (Directory.Exists(webViewPath) || File.Exists(legacyTcfPath) || dir.GetFileSystemInfos().Length > 0)
                {
                    _BildirimislemSirasi = 0;

                    TSS_Lbl_.Text = $"Hesaba.. @{dir.Name} giriş yapılıyor. ({DateTime.Now})";
                    ListFollowed.Items.Add($"@{dir.Name} giriş yapılıyor.");
                    ListeyiAsagiKaydirGulum(ListFollowed);

                    _KacinciHesapislemyapiyor++;

                    // Önceki hesabın oturum bilgilerini temizle
                    IT_Information.LogIn_Status = false;
                    IT_Information.LogInCookie = null;
                    IT_Information.LogInCookieContainer = null;
                    IT_Information.CSRFToken = string.Empty;
                    IT_Information.LogInUserId = string.Empty;
                    IT_Information.fbDtsg = string.Empty;
                    IT_Information.LogInUserName = dir.Name;

 

                    if (await IT_LogIn.GetSaveUser_LogIn())
                    {
                        LblNowuserName.Text = $"{_KacinciHesapislemyapiyor}. hesap @{dir.Name}";
                        LblNowuserName.ForeColor = Color.Green;

                        ListFollowed.Items.Add("____________________________________");
                        ListFollowed.Items.Add("____________________________________");
                        ListFollowed.Items.Add($">> @{dir.Name} giriş yapıldı.");
                        TSS_Lbl_.Text = $"Hesaba.. @{dir.Name} giriş yapıldı. ({DateTime.Now})";

                        if (_BildirimStop)
                        {
                            _BildirimStop = false;
                            TSS_Lbl_.Text = $"işlem iptal edildi ({DateTime.Now})";
                            ListFollowed.Items.Add($"işlem iptal edildi ({DateTime.Now})");
                            break;
                        }

                        // Bildirimler çekiliyor ve işlem yapılıyor
                        await _Bildirim2(dir.Name);

                        ListeyiAsagiKaydirGulum(ListFollowed);
                        ListFollowed.Items.Add($"<< @{dir.Name} takip yapıldı.");
                        ListFollowed.Items.Add("-----------------------------------");
                    }
                    else
                    {
                        LblNowuserName.Text = "@null";
                        LblNowuserName.ForeColor = Color.Red;
                        ListFollowed.Items.Add(IT_LogIn.SaveUser_LogIn_MESSAGE);
                    }
                }
                else
                {
                    LblNowuserName.Text = "@kullanıcıadıboş";
                    LblNowuserName.ForeColor = Color.Red;
                    ListFollowed.Items.Add($@"\{dir.Name} kullanıcı bilgileri okunamadı.");
                }

                ListFollowed.Items.Add("____________________________________");
                ListeyiAsagiKaydirGulum(ListFollowed);
            }

            BtnFollowAllUser.Enabled = true;
            BtnLikeUnLikeClick.Enabled = true;
            TSS_Lbl_.Text = $"Bütün hesapların bildirimleri işlendi ({DateTime.Now})";
            BtnReadNotification.Text = "Başlatmak İçin Tıkla";
            BtnExitUsers_.Enabled = true;
            BtnReadNotification.Enabled = true;
        }

        private async void BtnReadNotification_Click(object sender, EventArgs e)
        {
            // İnternet var mı kontrolü yap
            if (!EthernetConStatus_)
            {
                MessageBox.Show("İnternet Bağlantını Kontrol Et.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.Equals(BtnReadNotification.Text, "işlemi Durdur", StringComparison.OrdinalIgnoreCase))
            {
                string Msg = "İşlemi durdurmak istiyorsan EVET butonuna bas\n";
                DialogResult _YesNo = MessageBox.Show(Msg, "", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (_YesNo == DialogResult.Yes)
                {
                    _BildirimStop = true;
                }
            }
            else if (string.Equals(BtnReadNotification.Text, "Başlatmak İçin Tıkla", StringComparison.OrdinalIgnoreCase))
            {
                if (!IT_Information.LogIn_Status)
                {
                    MessageBox.Show("Lütfen bir hesaba giriş yap.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _BildirimStop = false;
                ListFollowed.Items.Clear();
                BtnFollowAllUser.Enabled = false;
                BtnLikeUnLikeClick.Enabled = false;
                BtnReadNotification.Text = "işlemi Durdur";

                await _BildirimTakipEdenleriTakipEtAsync();
            }
        }


        #region File_Change_Controller
        private void FileControlAcces()
        {
            string path = System.AppDomain.CurrentDomain.BaseDirectory + "\\users";

            // Create a new FileSystemWatcher and set its properties.
            FileSystemWatcher watcher = new FileSystemWatcher();

            watcher.SynchronizingObject = this;

            watcher.Path = path;
            /* Watch for changes in LastAccess and LastWrite times, and 
               the renaming of files or directories. */
            watcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite
               | NotifyFilters.FileName | NotifyFilters.DirectoryName;
            // Only watch text files.
            watcher.Filter = "*.*";

            // Add event handlers.
            watcher.Changed += new FileSystemEventHandler(OnChanged);
            watcher.Created += new FileSystemEventHandler(OnChanged);
            watcher.Deleted += new FileSystemEventHandler(OnChanged);
            watcher.Renamed += new RenamedEventHandler(OnRenamed);

            // Begin watching.
            watcher.EnableRaisingEvents = true;
        }

        // Define the event handlers.
        private void OnChanged(object source, FileSystemEventArgs e)
        {
            BtnRefreshUsers_.PerformClick();
            // Specify what is done when a file is changed, created, or deleted.
            //MessageBox.Show("File: " + e.FullPath + " " + e.ChangeType);
        }

        private void OnRenamed(object source, RenamedEventArgs e)
        {
            BtnRefreshUsers_.PerformClick();
            // Specify what is done when a file is renamed.
            //MessageBox.Show("File: {0} renamed to {1}"+ " -- "+ e.OldFullPath+  " -- "+ e.FullPath);
        }
        #endregion

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(-1);
        }



        private void LinkLBLDC_DoubleClick(object sender, EventArgs e)
        {
            var LinkLBL = (sender as LinkLabel);
            switch (LinkLBL.Name)
            {
                case "LinkLBLgithub":
                    Help.RunWebPage("https://https://github.com/mbiyiktr");
                    break;
                case "LinkLBLweb":
                    Help.RunWebPage("https://mbiyik.tr/");
                    break;
                default:
                    break;
            }
        }

        private async void BtnLikeUnLikeClick_Click(object sender, EventArgs e)
        {
            IT_Post.PostUrl = txtPostURL.Text;

            //internet var mi kontrolu yap
            if (!EthernetConStatus_)//if ethernet connection
            {
                MessageBox.Show("internet Bağlantını Kontrol Et.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Help.String.IsUrlControl(IT_Post.PostUrl) && !IT_Post.PostUrl.Contains("www.instagram.com") && IT_Post.PostUrl.Length <= 35)
            {
                MessageBox.Show("Bağlantı doğru değil!", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string path = System.AppDomain.CurrentDomain.BaseDirectory + "\\users";

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path).Create();
                MessageBox.Show("kullanıcı klasörü bulunamadı. Tekrar dene", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                Thread _Thread = new Thread(new ThreadStart(AllLikeUnlikeToPost_Async));
                _Thread.Start();

            }
        }

        private void TabTools_SelectedIndexChanged(object sender, EventArgs e)
        {
            //0. tab
            if (TabTools.SelectedIndex == 0 && _BildirimStop)
            {
                BtnFollowAllUser.Enabled = false;
                BtnLikeUnLikeClick.Enabled = false;
            }
            else
            {

            }
        }




        /// <summary>
        /// Butona basınca:
        /// - butonu kilitler
        /// - asenkron isteği başlatır
        /// - sonucu bekler (True/False)
        /// - sonra butonu geri açar
        /// </summary>
        private async void BtnGraphTest_Click(object sender, EventArgs e)
        {

            if (Graph_User_Function._isBusy)
                return;

            Graph_User_Function._isBusy = true;
            BtnGraphTest.Enabled = false;

            try
            {
                string userName = txtGraphUserName.Text?.Trim();

                bool result = await Graph_User_Function.FetchInstagramFollowInfoAsync(userName);

                if (result)
                {
                    //takip isteği göndermişmiym
                    bool fs_outgoing_request = Graph_User_Info.fs_outgoing_request;
                    //takip isteği bana göndermiş mi
                    bool fs_incoming_request = Graph_User_Info.fs_incoming_request;

                    bool followedBy = Graph_User_Info.fs_followed_by;
                    bool following = Graph_User_Info.fs_following;

                    if (followedBy && following)
                    {
                        MessageBox.Show("Birbiriniz takip ediyorsunuz.");
                    }
                    else if (followedBy && !following)
                    {
                        MessageBox.Show("Bu kullanıcı seni takip ediyor. Sen onu takip etmiyorsun.");
                    }
                    else if (!followedBy && following)
                    {
                        MessageBox.Show("Bu kullanıcı seni takip etmiyor. Sen onu takip ediyorsun.");
                    }
                    else if (!fs_outgoing_request && fs_incoming_request)
                    {
                        MessageBox.Show("Bu kullanıcı sana takip isteği göndermiş.");
                    }
                    else if (!fs_incoming_request && fs_outgoing_request)
                    {
                        MessageBox.Show("Sen bu kullanıcıya takip isteği göndermişsin.");
                    }
                    else
                    {
                        MessageBox.Show("Birbirinizi takip etmiyorsunuz.");
                    }
                }
                else
                {
                    // başarısızsa ekstra bir şey yapacaksan buraya
                }
            }
            finally
            {
                Graph_User_Function._isBusy = false;
                BtnGraphTest.Enabled = true;
            }



        }



        HttpWebResponse response;
        string ResponseHTML = string.Empty;

        private bool Request_www_instagram_com(out HttpWebResponse response)
        {
            response = null;

            try
            {
#pragma warning disable SYSLIB0014 // Tür veya üye artık kullanılmıyor
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://www.instagram.com/?flo=true");
#pragma warning restore SYSLIB0014 // Tür veya üye artık kullanılmıyor

                request.KeepAlive = true;
                request.Headers.Set(HttpRequestHeader.Pragma, "no-cache");
                request.Headers.Set(HttpRequestHeader.CacheControl, "no-cache");
                request.Headers.Add("dpr", @"1");
                request.Headers.Add("viewport-width", @"1270");
                request.Headers.Add("sec-ch-ua", @"""Microsoft Edge"";v=""159"", ""Not/A)Brand"";v=""8"", ""Chromium"";v=""159""");
                request.Headers.Add("sec-ch-ua-mobile", @"?0");
                request.Headers.Add("sec-ch-ua-platform", @"""Windows""");
                request.Headers.Add("sec-ch-ua-platform-version", @"""19.0.0""");
                request.Headers.Add("sec-ch-ua-model", @"""""");
                request.Headers.Add("sec-ch-ua-full-version-list", @"""Microsoft Edge"";v=""159.0.4402.72"", ""Not/A)Brand"";v=""8.0.0.0"", ""Chromium"";v=""159.0.8154.113""");
                request.Headers.Add("sec-ch-prefers-color-scheme", @"light");
                request.Headers.Add("Upgrade-Insecure-Requests", @"1");
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36 Edg/159.0.0.0";
                request.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7";
                request.Headers.Add("Sec-Fetch-Site", @"same-origin");
                request.Headers.Add("Sec-Fetch-Mode", @"navigate");
                request.Headers.Add("Sec-Fetch-User", @"?1");
                request.Headers.Add("Sec-Fetch-Dest", @"document");
                request.Referer = "https://www.instagram.com/";
                request.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br, zstd");
                request.Headers.Set(HttpRequestHeader.AcceptLanguage, "tr,en;q=0.9,en-GB;q=0.8,en-US;q=0.7,tr-TR;q=0.6");

                response = (HttpWebResponse)request.GetResponse();
                ResponseHTML = response.GetResponseStream() != null ? new StreamReader(response.GetResponseStream()).ReadToEnd() : string.Empty;

            }
            catch (WebException e)
            {
                if (e.Status == WebExceptionStatus.ProtocolError) response = (HttpWebResponse)e.Response;
                else return false;
            }
            catch (Exception)
            {
                if (response != null) response.Close();
                return false;
            }

            return true;
        }

        private void checkTopmost_CheckedChanged(object sender, EventArgs e) => TopMost = checkTopmost.Checked ? true : false;
 
        
    }
}
