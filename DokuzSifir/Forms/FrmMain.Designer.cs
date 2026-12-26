
namespace DokuzSifir
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            BtnFollowAllUser = new System.Windows.Forms.Button();
            ListRegUsers_ = new System.Windows.Forms.ListBox();
            BtnRefreshUsers_ = new System.Windows.Forms.Button();
            Lbl_Acc_Status = new System.Windows.Forms.Label();
            TxtUserName = new System.Windows.Forms.TextBox();
            LblUserName = new System.Windows.Forms.Label();
            LblPassword = new System.Windows.Forms.Label();
            TxtPassword = new System.Windows.Forms.TextBox();
            BtnLogInUsers_ = new System.Windows.Forms.Button();
            Timer = new System.Windows.Forms.Timer(components);
            CHPassword = new System.Windows.Forms.CheckBox();
            BtnExitUsers_ = new System.Windows.Forms.Button();
            StatusStrip_ = new System.Windows.Forms.StatusStrip();
            TSS_Lbl_ = new System.Windows.Forms.ToolStripStatusLabel();
            LblinforRegList = new System.Windows.Forms.Label();
            TabTools = new System.Windows.Forms.TabControl();
            tabPage1 = new System.Windows.Forms.TabPage();
            RoptionifFollowMeUnfollow = new System.Windows.Forms.RadioButton();
            label1 = new System.Windows.Forms.Label();
            RoptionifFollowit2 = new System.Windows.Forms.RadioButton();
            RoptionFollow2 = new System.Windows.Forms.RadioButton();
            ListFollowed = new System.Windows.Forms.ListBox();
            BtnReadNotification = new System.Windows.Forms.Button();
            tabPage2 = new System.Windows.Forms.TabPage();
            RoptionifFollowMeUnfollow2 = new System.Windows.Forms.RadioButton();
            TxtFollowUserName = new System.Windows.Forms.TextBox();
            ListAllRegUserLog = new System.Windows.Forms.ListBox();
            Lblinformation1 = new System.Windows.Forms.Label();
            RoptionifFollowit = new System.Windows.Forms.RadioButton();
            RoptionFollow = new System.Windows.Forms.RadioButton();
            LblFollowUserName = new System.Windows.Forms.Label();
            tabPage3 = new System.Windows.Forms.TabPage();
            txtPostURL = new System.Windows.Forms.TextBox();
            LblPostUrl = new System.Windows.Forms.Label();
            BtnLikeUnLikeClick = new System.Windows.Forms.Button();
            ListAllLikeUnLikeLog = new System.Windows.Forms.ListBox();
            RunlikeoptionPost = new System.Windows.Forms.RadioButton();
            RlikeoptionPost = new System.Windows.Forms.RadioButton();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            LblNowuserName = new System.Windows.Forms.Label();
            LinkLBLgithub = new System.Windows.Forms.LinkLabel();
            LinkLBLweb = new System.Windows.Forms.LinkLabel();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            openusersdirectoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            BtnGraphTest = new System.Windows.Forms.Button();
            txtGraphUserName = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            checkTopmost = new System.Windows.Forms.CheckBox();
            StatusStrip_.SuspendLayout();
            TabTools.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // BtnFollowAllUser
            // 
            BtnFollowAllUser.Cursor = System.Windows.Forms.Cursors.Hand;
            BtnFollowAllUser.Location = new System.Drawing.Point(257, 51);
            BtnFollowAllUser.Name = "BtnFollowAllUser";
            BtnFollowAllUser.Size = new System.Drawing.Size(133, 51);
            BtnFollowAllUser.TabIndex = 2;
            BtnFollowAllUser.Text = "Başlatmak İçin Tıkla";
            BtnFollowAllUser.UseVisualStyleBackColor = true;
            BtnFollowAllUser.Click += BtnFollowAllUser_Click;
            // 
            // ListRegUsers_
            // 
            ListRegUsers_.FormattingEnabled = true;
            ListRegUsers_.Location = new System.Drawing.Point(12, 27);
            ListRegUsers_.Name = "ListRegUsers_";
            ListRegUsers_.Size = new System.Drawing.Size(236, 139);
            ListRegUsers_.TabIndex = 3;
            // 
            // BtnRefreshUsers_
            // 
            BtnRefreshUsers_.Cursor = System.Windows.Forms.Cursors.Hand;
            BtnRefreshUsers_.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            BtnRefreshUsers_.Location = new System.Drawing.Point(162, 169);
            BtnRefreshUsers_.Name = "BtnRefreshUsers_";
            BtnRefreshUsers_.Size = new System.Drawing.Size(86, 23);
            BtnRefreshUsers_.TabIndex = 4;
            BtnRefreshUsers_.Text = "Yenile";
            BtnRefreshUsers_.UseVisualStyleBackColor = true;
            BtnRefreshUsers_.Click += BtnRefreshUsers__Click;
            // 
            // Lbl_Acc_Status
            // 
            Lbl_Acc_Status.AutoSize = true;
            Lbl_Acc_Status.Font = new System.Drawing.Font("Segoe UI", 65F);
            Lbl_Acc_Status.ForeColor = System.Drawing.Color.Red;
            Lbl_Acc_Status.Location = new System.Drawing.Point(233, 18);
            Lbl_Acc_Status.Name = "Lbl_Acc_Status";
            Lbl_Acc_Status.Size = new System.Drawing.Size(75, 116);
            Lbl_Acc_Status.TabIndex = 6;
            Lbl_Acc_Status.Text = "{";
            // 
            // TxtUserName
            // 
            TxtUserName.Location = new System.Drawing.Point(279, 48);
            TxtUserName.Name = "TxtUserName";
            TxtUserName.Size = new System.Drawing.Size(117, 23);
            TxtUserName.TabIndex = 7;
            TxtUserName.Text = "acilindennet";
            // 
            // LblUserName
            // 
            LblUserName.AutoSize = true;
            LblUserName.Location = new System.Drawing.Point(279, 30);
            LblUserName.Name = "LblUserName";
            LblUserName.Size = new System.Drawing.Size(73, 15);
            LblUserName.TabIndex = 8;
            LblUserName.Text = "Kullanıcı Adı";
            // 
            // LblPassword
            // 
            LblPassword.AutoSize = true;
            LblPassword.Location = new System.Drawing.Point(279, 82);
            LblPassword.Name = "LblPassword";
            LblPassword.Size = new System.Drawing.Size(40, 15);
            LblPassword.TabIndex = 9;
            LblPassword.Text = "Parola";
            // 
            // TxtPassword
            // 
            TxtPassword.Location = new System.Drawing.Point(279, 103);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.Size = new System.Drawing.Size(117, 23);
            TxtPassword.TabIndex = 10;
            TxtPassword.UseSystemPasswordChar = true;
            // 
            // BtnLogInUsers_
            // 
            BtnLogInUsers_.Cursor = System.Windows.Forms.Cursors.Hand;
            BtnLogInUsers_.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            BtnLogInUsers_.Location = new System.Drawing.Point(279, 132);
            BtnLogInUsers_.Name = "BtnLogInUsers_";
            BtnLogInUsers_.Size = new System.Drawing.Size(117, 23);
            BtnLogInUsers_.TabIndex = 11;
            BtnLogInUsers_.Text = "Giriş Yap";
            BtnLogInUsers_.UseVisualStyleBackColor = true;
            BtnLogInUsers_.Click += BtnLogInUsers__Click;
            // 
            // Timer
            // 
            Timer.Enabled = true;
            Timer.Interval = 500;
            Timer.Tick += Timer_Tick;
            // 
            // CHPassword
            // 
            CHPassword.AutoSize = true;
            CHPassword.Checked = true;
            CHPassword.CheckState = System.Windows.Forms.CheckState.Checked;
            CHPassword.Location = new System.Drawing.Point(401, 108);
            CHPassword.Name = "CHPassword";
            CHPassword.Size = new System.Drawing.Size(15, 14);
            CHPassword.TabIndex = 12;
            CHPassword.UseVisualStyleBackColor = true;
            CHPassword.CheckedChanged += CHPassword_CheckedChanged;
            // 
            // BtnExitUsers_
            // 
            BtnExitUsers_.Cursor = System.Windows.Forms.Cursors.Hand;
            BtnExitUsers_.Enabled = false;
            BtnExitUsers_.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            BtnExitUsers_.Location = new System.Drawing.Point(279, 169);
            BtnExitUsers_.Name = "BtnExitUsers_";
            BtnExitUsers_.Size = new System.Drawing.Size(117, 23);
            BtnExitUsers_.TabIndex = 13;
            BtnExitUsers_.Text = "Hesaptan Çıkış Yap";
            BtnExitUsers_.UseVisualStyleBackColor = true;
            BtnExitUsers_.Click += BtnExitUsers__Click;
            // 
            // StatusStrip_
            // 
            StatusStrip_.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            StatusStrip_.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { TSS_Lbl_ });
            StatusStrip_.Location = new System.Drawing.Point(0, 776);
            StatusStrip_.Name = "StatusStrip_";
            StatusStrip_.Size = new System.Drawing.Size(864, 22);
            StatusStrip_.TabIndex = 14;
            // 
            // TSS_Lbl_
            // 
            TSS_Lbl_.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            TSS_Lbl_.Name = "TSS_Lbl_";
            TSS_Lbl_.Size = new System.Drawing.Size(139, 17);
            TSS_Lbl_.Text = "Waiting for operation..";
            TSS_Lbl_.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // LblinforRegList
            // 
            LblinforRegList.AutoSize = true;
            LblinforRegList.Location = new System.Drawing.Point(12, 173);
            LblinforRegList.Name = "LblinforRegList";
            LblinforRegList.Size = new System.Drawing.Size(131, 15);
            LblinforRegList.TabIndex = 17;
            LblinforRegList.Text = "Kayıtlı Kullanıcı Sayısı: 0";
            // 
            // TabTools
            // 
            TabTools.Controls.Add(tabPage1);
            TabTools.Controls.Add(tabPage2);
            TabTools.Controls.Add(tabPage3);
            TabTools.Enabled = false;
            TabTools.Location = new System.Drawing.Point(12, 231);
            TabTools.Name = "TabTools";
            TabTools.SelectedIndex = 0;
            TabTools.Size = new System.Drawing.Size(404, 514);
            TabTools.TabIndex = 18;
            TabTools.SelectedIndexChanged += TabTools_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(RoptionifFollowMeUnfollow);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(RoptionifFollowit2);
            tabPage1.Controls.Add(RoptionFollow2);
            tabPage1.Controls.Add(ListFollowed);
            tabPage1.Controls.Add(BtnReadNotification);
            tabPage1.Location = new System.Drawing.Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new System.Windows.Forms.Padding(3);
            tabPage1.Size = new System.Drawing.Size(396, 486);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Bildirimler";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // RoptionifFollowMeUnfollow
            // 
            RoptionifFollowMeUnfollow.AutoSize = true;
            RoptionifFollowMeUnfollow.Location = new System.Drawing.Point(12, 79);
            RoptionifFollowMeUnfollow.Name = "RoptionifFollowMeUnfollow";
            RoptionifFollowMeUnfollow.Size = new System.Drawing.Size(176, 19);
            RoptionifFollowMeUnfollow.TabIndex = 32;
            RoptionifFollowMeUnfollow.TabStop = true;
            RoptionifFollowMeUnfollow.Text = "Takip Etmiyorsa Takipten Çık";
            RoptionifFollowMeUnfollow.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            label1.Location = new System.Drawing.Point(119, 15);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(142, 20);
            label1.TabIndex = 31;
            label1.Text = "All Registered User :";
            // 
            // RoptionifFollowit2
            // 
            RoptionifFollowit2.AutoSize = true;
            RoptionifFollowit2.Location = new System.Drawing.Point(85, 54);
            RoptionifFollowit2.Name = "RoptionifFollowit2";
            RoptionifFollowit2.Size = new System.Drawing.Size(144, 19);
            RoptionifFollowit2.TabIndex = 29;
            RoptionifFollowit2.TabStop = true;
            RoptionifFollowit2.Text = "Takip Ediyorsa Takip Et";
            RoptionifFollowit2.UseVisualStyleBackColor = true;
            // 
            // RoptionFollow2
            // 
            RoptionFollow2.AutoSize = true;
            RoptionFollow2.Checked = true;
            RoptionFollow2.Location = new System.Drawing.Point(12, 54);
            RoptionFollow2.Name = "RoptionFollow2";
            RoptionFollow2.Size = new System.Drawing.Size(66, 19);
            RoptionFollow2.TabIndex = 28;
            RoptionFollow2.TabStop = true;
            RoptionFollow2.Text = "Takip Et";
            RoptionFollow2.UseVisualStyleBackColor = true;
            // 
            // ListFollowed
            // 
            ListFollowed.FormattingEnabled = true;
            ListFollowed.Location = new System.Drawing.Point(4, 108);
            ListFollowed.Name = "ListFollowed";
            ListFollowed.Size = new System.Drawing.Size(387, 364);
            ListFollowed.TabIndex = 23;
            // 
            // BtnReadNotification
            // 
            BtnReadNotification.Cursor = System.Windows.Forms.Cursors.Hand;
            BtnReadNotification.Location = new System.Drawing.Point(257, 51);
            BtnReadNotification.Name = "BtnReadNotification";
            BtnReadNotification.Size = new System.Drawing.Size(122, 51);
            BtnReadNotification.TabIndex = 22;
            BtnReadNotification.Text = "Başlatmak İçin Tıkla";
            BtnReadNotification.UseVisualStyleBackColor = true;
            BtnReadNotification.Click += BtnReadNotification_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(RoptionifFollowMeUnfollow2);
            tabPage2.Controls.Add(TxtFollowUserName);
            tabPage2.Controls.Add(ListAllRegUserLog);
            tabPage2.Controls.Add(Lblinformation1);
            tabPage2.Controls.Add(RoptionifFollowit);
            tabPage2.Controls.Add(RoptionFollow);
            tabPage2.Controls.Add(LblFollowUserName);
            tabPage2.Controls.Add(BtnFollowAllUser);
            tabPage2.Location = new System.Drawing.Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new System.Windows.Forms.Padding(3);
            tabPage2.Size = new System.Drawing.Size(396, 486);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Takip Et";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // RoptionifFollowMeUnfollow2
            // 
            RoptionifFollowMeUnfollow2.AutoSize = true;
            RoptionifFollowMeUnfollow2.Location = new System.Drawing.Point(12, 79);
            RoptionifFollowMeUnfollow2.Name = "RoptionifFollowMeUnfollow2";
            RoptionifFollowMeUnfollow2.Size = new System.Drawing.Size(169, 19);
            RoptionifFollowMeUnfollow2.TabIndex = 33;
            RoptionifFollowMeUnfollow2.TabStop = true;
            RoptionifFollowMeUnfollow2.Text = "If dont follow me, unfollow";
            RoptionifFollowMeUnfollow2.UseVisualStyleBackColor = true;
            // 
            // TxtFollowUserName
            // 
            TxtFollowUserName.Location = new System.Drawing.Point(278, 22);
            TxtFollowUserName.Name = "TxtFollowUserName";
            TxtFollowUserName.Size = new System.Drawing.Size(101, 23);
            TxtFollowUserName.TabIndex = 26;
            // 
            // ListAllRegUserLog
            // 
            ListAllRegUserLog.FormattingEnabled = true;
            ListAllRegUserLog.Location = new System.Drawing.Point(4, 108);
            ListAllRegUserLog.Name = "ListAllRegUserLog";
            ListAllRegUserLog.Size = new System.Drawing.Size(387, 364);
            ListAllRegUserLog.TabIndex = 24;
            // 
            // Lblinformation1
            // 
            Lblinformation1.AutoSize = true;
            Lblinformation1.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            Lblinformation1.Location = new System.Drawing.Point(119, 15);
            Lblinformation1.Name = "Lblinformation1";
            Lblinformation1.Size = new System.Drawing.Size(142, 20);
            Lblinformation1.TabIndex = 0;
            Lblinformation1.Text = "All Registered User :";
            // 
            // RoptionifFollowit
            // 
            RoptionifFollowit.AutoSize = true;
            RoptionifFollowit.Location = new System.Drawing.Point(85, 54);
            RoptionifFollowit.Name = "RoptionifFollowit";
            RoptionifFollowit.Size = new System.Drawing.Size(147, 19);
            RoptionifFollowit.TabIndex = 6;
            RoptionifFollowit.TabStop = true;
            RoptionifFollowit.Text = "If it follow me, follow it";
            RoptionifFollowit.UseVisualStyleBackColor = true;
            // 
            // RoptionFollow
            // 
            RoptionFollow.AutoSize = true;
            RoptionFollow.Checked = true;
            RoptionFollow.Location = new System.Drawing.Point(12, 54);
            RoptionFollow.Name = "RoptionFollow";
            RoptionFollow.Size = new System.Drawing.Size(60, 19);
            RoptionFollow.TabIndex = 5;
            RoptionFollow.TabStop = true;
            RoptionFollow.Text = "Follow";
            RoptionFollow.UseVisualStyleBackColor = true;
            // 
            // LblFollowUserName
            // 
            LblFollowUserName.AutoSize = true;
            LblFollowUserName.Location = new System.Drawing.Point(278, 4);
            LblFollowUserName.Name = "LblFollowUserName";
            LblFollowUserName.Size = new System.Drawing.Size(68, 15);
            LblFollowUserName.TabIndex = 3;
            LblFollowUserName.Text = "User Name:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(txtPostURL);
            tabPage3.Controls.Add(LblPostUrl);
            tabPage3.Controls.Add(BtnLikeUnLikeClick);
            tabPage3.Controls.Add(ListAllLikeUnLikeLog);
            tabPage3.Controls.Add(RunlikeoptionPost);
            tabPage3.Controls.Add(RlikeoptionPost);
            tabPage3.Controls.Add(label3);
            tabPage3.Location = new System.Drawing.Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new System.Windows.Forms.Padding(3);
            tabPage3.Size = new System.Drawing.Size(396, 486);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Beğen";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // txtPostURL
            // 
            txtPostURL.Location = new System.Drawing.Point(68, 69);
            txtPostURL.Name = "txtPostURL";
            txtPostURL.Size = new System.Drawing.Size(193, 23);
            txtPostURL.TabIndex = 39;
            // 
            // LblPostUrl
            // 
            LblPostUrl.AutoSize = true;
            LblPostUrl.Location = new System.Drawing.Point(80, 51);
            LblPostUrl.Name = "LblPostUrl";
            LblPostUrl.Size = new System.Drawing.Size(57, 15);
            LblPostUrl.TabIndex = 38;
            LblPostUrl.Text = "Post URL:";
            // 
            // BtnLikeUnLikeClick
            // 
            BtnLikeUnLikeClick.Cursor = System.Windows.Forms.Cursors.Hand;
            BtnLikeUnLikeClick.Location = new System.Drawing.Point(263, 34);
            BtnLikeUnLikeClick.Name = "BtnLikeUnLikeClick";
            BtnLikeUnLikeClick.Size = new System.Drawing.Size(130, 71);
            BtnLikeUnLikeClick.TabIndex = 37;
            BtnLikeUnLikeClick.Text = "Başlatmak İçin Tıkla";
            BtnLikeUnLikeClick.UseVisualStyleBackColor = true;
            BtnLikeUnLikeClick.Click += BtnLikeUnLikeClick_Click;
            // 
            // ListAllLikeUnLikeLog
            // 
            ListAllLikeUnLikeLog.FormattingEnabled = true;
            ListAllLikeUnLikeLog.Location = new System.Drawing.Point(4, 108);
            ListAllLikeUnLikeLog.Name = "ListAllLikeUnLikeLog";
            ListAllLikeUnLikeLog.Size = new System.Drawing.Size(387, 364);
            ListAllLikeUnLikeLog.TabIndex = 36;
            // 
            // RunlikeoptionPost
            // 
            RunlikeoptionPost.AutoSize = true;
            RunlikeoptionPost.Location = new System.Drawing.Point(12, 79);
            RunlikeoptionPost.Name = "RunlikeoptionPost";
            RunlikeoptionPost.Size = new System.Drawing.Size(58, 19);
            RunlikeoptionPost.TabIndex = 35;
            RunlikeoptionPost.TabStop = true;
            RunlikeoptionPost.Text = "Unlike";
            RunlikeoptionPost.UseVisualStyleBackColor = true;
            // 
            // RlikeoptionPost
            // 
            RlikeoptionPost.AutoSize = true;
            RlikeoptionPost.Checked = true;
            RlikeoptionPost.Location = new System.Drawing.Point(12, 54);
            RlikeoptionPost.Name = "RlikeoptionPost";
            RlikeoptionPost.Size = new System.Drawing.Size(46, 19);
            RlikeoptionPost.TabIndex = 34;
            RlikeoptionPost.TabStop = true;
            RlikeoptionPost.Text = "Like";
            RlikeoptionPost.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            label3.Location = new System.Drawing.Point(119, 15);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(142, 20);
            label3.TabIndex = 32;
            label3.Text = "All Registered User :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            label2.Location = new System.Drawing.Point(12, 209);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(166, 14);
            label2.TabIndex = 19;
            label2.Text = "Şimdi - Giriş Yapılan Hesap";
            // 
            // LblNowuserName
            // 
            LblNowuserName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            LblNowuserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            LblNowuserName.Location = new System.Drawing.Point(180, 205);
            LblNowuserName.Name = "LblNowuserName";
            LblNowuserName.Size = new System.Drawing.Size(215, 23);
            LblNowuserName.TabIndex = 20;
            LblNowuserName.Text = "Bekleniyor..";
            LblNowuserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LinkLBLgithub
            // 
            LinkLBLgithub.AutoSize = true;
            LinkLBLgithub.Location = new System.Drawing.Point(157, 748);
            LinkLBLgithub.Name = "LinkLBLgithub";
            LinkLBLgithub.Size = new System.Drawing.Size(158, 15);
            LinkLBLgithub.TabIndex = 21;
            LinkLBLgithub.TabStop = true;
            LinkLBLgithub.Text = "https://github.com/mbiyiktr";
            LinkLBLgithub.DoubleClick += LinkLBLDC_DoubleClick;
            // 
            // LinkLBLweb
            // 
            LinkLBLweb.AutoSize = true;
            LinkLBLweb.Location = new System.Drawing.Point(13, 748);
            LinkLBLweb.Name = "LinkLBLweb";
            LinkLBLweb.Size = new System.Drawing.Size(99, 15);
            LinkLBLweb.TabIndex = 23;
            LinkLBLweb.TabStop = true;
            LinkLBLweb.Text = "https://mbiyik.tr/";
            LinkLBLweb.DoubleClick += LinkLBLDC_DoubleClick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, toolsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(864, 24);
            menuStrip1.TabIndex = 24;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { openusersdirectoryToolStripMenuItem, toolStripSeparator, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            fileToolStripMenuItem.Text = "&Dosya";
            // 
            // openusersdirectoryToolStripMenuItem
            // 
            openusersdirectoryToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("openusersdirectoryToolStripMenuItem.Image");
            openusersdirectoryToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
            openusersdirectoryToolStripMenuItem.Name = "openusersdirectoryToolStripMenuItem";
            openusersdirectoryToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            openusersdirectoryToolStripMenuItem.Text = "&Open Users Directory";
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new System.Drawing.Size(182, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            exitToolStripMenuItem.Text = "E&xit";
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            toolsToolStripMenuItem.Text = "&Araçlar";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { updateToolStripMenuItem, toolStripSeparator5, aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            helpToolStripMenuItem.Text = "&Yardım";
            // 
            // updateToolStripMenuItem
            // 
            updateToolStripMenuItem.Enabled = false;
            updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            updateToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            updateToolStripMenuItem.Text = "&Check Update";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new System.Drawing.Size(148, 6);
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Checked = true;
            aboutToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Indeterminate;
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            aboutToolStripMenuItem.Text = "& Version 0.0.0.1";
            // 
            // BtnGraphTest
            // 
            BtnGraphTest.Location = new System.Drawing.Point(455, 302);
            BtnGraphTest.Name = "BtnGraphTest";
            BtnGraphTest.Size = new System.Drawing.Size(232, 72);
            BtnGraphTest.TabIndex = 25;
            BtnGraphTest.Text = "Graph API Kullanıcı Bilgilerini Çekme HTML";
            BtnGraphTest.UseVisualStyleBackColor = true;
            BtnGraphTest.Click += BtnGraphTest_Click;
            // 
            // txtGraphUserName
            // 
            txtGraphUserName.Location = new System.Drawing.Point(467, 273);
            txtGraphUserName.Name = "txtGraphUserName";
            txtGraphUserName.Size = new System.Drawing.Size(191, 23);
            txtGraphUserName.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(523, 255);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(73, 15);
            label4.TabIndex = 27;
            label4.Text = "Kullanıcı Adı";
            // 
            // checkTopmost
            // 
            checkTopmost.AutoSize = true;
            checkTopmost.Checked = true;
            checkTopmost.CheckState = System.Windows.Forms.CheckState.Checked;
            checkTopmost.Location = new System.Drawing.Point(537, 30);
            checkTopmost.Name = "checkTopmost";
            checkTopmost.Size = new System.Drawing.Size(74, 19);
            checkTopmost.TabIndex = 28;
            checkTopmost.Text = "Üstte Tut";
            checkTopmost.UseVisualStyleBackColor = true;
            checkTopmost.CheckedChanged += checkTopmost_CheckedChanged;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(864, 798);
            Controls.Add(checkTopmost);
            Controls.Add(label4);
            Controls.Add(txtGraphUserName);
            Controls.Add(BtnGraphTest);
            Controls.Add(LinkLBLweb);
            Controls.Add(LblNowuserName);
            Controls.Add(label2);
            Controls.Add(LinkLBLgithub);
            Controls.Add(TabTools);
            Controls.Add(LblinforRegList);
            Controls.Add(StatusStrip_);
            Controls.Add(menuStrip1);
            Controls.Add(BtnExitUsers_);
            Controls.Add(CHPassword);
            Controls.Add(BtnLogInUsers_);
            Controls.Add(TxtPassword);
            Controls.Add(LblPassword);
            Controls.Add(LblUserName);
            Controls.Add(TxtUserName);
            Controls.Add(BtnRefreshUsers_);
            Controls.Add(ListRegUsers_);
            Controls.Add(Lbl_Acc_Status);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FrmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Instagram Panel 0.0.0.1";
            TopMost = true;
            FormClosing += FrmMain_FormClosing;
            Load += FrmMain_Load;
            StatusStrip_.ResumeLayout(false);
            StatusStrip_.PerformLayout();
            TabTools.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button BtnFollowAllUser;
        private System.Windows.Forms.ListBox ListRegUsers_;
        private System.Windows.Forms.Button BtnRefreshUsers_;
        private System.Windows.Forms.Label Lbl_Acc_Status;
        private System.Windows.Forms.TextBox TxtUserName;
        private System.Windows.Forms.Label LblUserName;
        private System.Windows.Forms.Label LblPassword;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.Button BtnLogInUsers_;
        private System.Windows.Forms.Timer Timer;
        private System.Windows.Forms.CheckBox CHPassword;
        private System.Windows.Forms.Button BtnExitUsers_;
        private System.Windows.Forms.StatusStrip StatusStrip_;
        private System.Windows.Forms.ToolStripStatusLabel TSSLbl_;
        private System.Windows.Forms.ToolStripStatusLabel TSS_Lbl_;
        private System.Windows.Forms.Label LblinforRegList;
        private System.Windows.Forms.TabControl TabTools;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label LblFollowUserName;
        private System.Windows.Forms.RadioButton RoptionifFollowit;
        private System.Windows.Forms.RadioButton RoptionFollow;
        private System.Windows.Forms.Button BtnReadNotification;
        private System.Windows.Forms.ListBox ListFollowed;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label Lblinformation1;
        private System.Windows.Forms.ListBox ListAllRegUserLog;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblNowuserName;
        private System.Windows.Forms.TextBox TxtFollowUserName;
        private System.Windows.Forms.RadioButton RoptionifFollowit2;
        private System.Windows.Forms.RadioButton RoptionFollow2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton RoptionifFollowMeUnfollow;
        private System.Windows.Forms.RadioButton RoptionifFollowMeUnfollow2;
        private System.Windows.Forms.LinkLabel LinkLBLgithub;
        private System.Windows.Forms.LinkLabel LinkLBLweb;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton RunlikeoptionPost;
        private System.Windows.Forms.RadioButton RlikeoptionPost;
        private System.Windows.Forms.Button BtnLikeUnLikeClick;
        private System.Windows.Forms.ListBox ListAllLikeUnLikeLog;
        private System.Windows.Forms.TextBox txtPostURL;
        private System.Windows.Forms.Label LblPostUrl;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openusersdirectoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Button BtnGraphTest;
        private System.Windows.Forms.TextBox txtGraphUserName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkTopmost;
    }
}

