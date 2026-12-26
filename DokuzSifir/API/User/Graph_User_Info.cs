namespace DokuzSifir.API.User
{
    public static class Graph_User_Info
    {   // ortak bool parser
        private static bool ParseBool(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var v = value.Trim().ToLowerInvariant();
            if (v == "true") return true;
            if (v == "false") return false;
            return false;
        }


        //1) Kullanıcı (data.user) ile ilgili alanlar

        /// <summary>
        /// Kullanıcının benzersiz Instagram ID'si (profil sahibi için primary key)
        /// </summary>
        public static string user_pk;

        /// <summary>
        /// Kullanıcının kullanıcı adı (profilde görünen @kısım)
        /// </summary>
        public static string user_username;

        /// <summary>
        /// Kullanıcının profil adı / görünen isim (bio'nun üstünde görünen isim)
        /// </summary>
        public static string user_full_name;

        /// <summary>
        /// Kullanıcının profil biyografisi (çok satırlı açıklama kısmı)
        /// </summary>
        public static string user_biography;

        /// <summary>
        /// Kullanıcının takipçi sayısı
        /// </summary>
        public static string user_follower_count;

        /// <summary>
        /// Kullanıcının takip ettiği hesap sayısı
        /// </summary>
        public static string user_following_count;

        /// <summary>
        /// Kullanıcının gönderi (post) sayısı
        /// </summary>
        public static string user_media_count;

        /// <summary>
        /// Kullanıcının Reels/Clips toplam sayısı
        /// </summary>
        public static string user_total_clips_count;

        /// <summary>
        /// Kullanıcının hesabı gizli mi (true = gizli, false = herkese açık)
        /// </summary>
        public static string user_is_private;

        /// <summary>
        /// Kullanıcının hesabı işletme/creator hesabı mı
        /// </summary>
        public static string user_is_business;

        /// <summary>
        /// Kullanıcının hesabında mavi tik var mı
        /// </summary>
        public static string user_is_verified;

        /// <summary>
        /// Hesap tipi (0: normal, 1/2: business/creator vs. iç tip)
        /// </summary>
        public static string user_account_type;

        /// <summary>
        /// Kullanıcının hesap kategorisi (örn: "Digital creator")
        /// </summary>
        public static string user_category;

        /// <summary>
        /// Kullanıcının küçük profil fotoğrafı URL'si
        /// </summary>
        public static string user_profile_pic_url;

        /// <summary>
        /// Kullanıcının yüksek çözünürlüklü profil fotoğrafı URL'si
        /// </summary>
        public static string user_hd_profile_pic_url;

        /// <summary>
        /// Kullanıcının son story/reels paylaşımının timestamp değeri
        /// </summary>
        public static string user_latest_reel_media;

        /// <summary>
        /// Kullanıcının bio kısmına girdiği ana website (ör: wa.me linki)
        /// </summary>
        public static string user_external_url;

        /// <summary>
        /// Instagram'ın takip/redirect için kullandığı, external_url'ün lynx üzerinden geçen URL'si
        /// </summary>
        public static string user_external_lynx_url;

        /// <summary>
        /// Bio linkleri (WhatsApp / Shopier / Letgo gibi tıklanabilir linkler – ham string)
        /// </summary>
        public static string user_bio_links_raw;

        /// <summary>
        /// Bağlı Facebook profilinin adı (Instagram hesabına bağlı FB profili)
        /// </summary>
        public static string user_linked_fb_name;

        /// <summary>
        /// Bağlı Facebook profilinin URL'si
        /// </summary>
        public static string user_linked_fb_profile_url;

        /// <summary>
        /// Hesabın Instagram tarafından "şeffaflık detayları" gösterip göstermediği
        /// </summary>
        public static string user_show_account_transparency_details;

        /// <summary>
        /// Hesap embed edilmesine izin veriyor mu (false = başka sitelere gömülebilir)
        /// </summary>
        public static string user_is_embeds_disabled;

        /// <summary>
        /// Hesaba ait şehir bilgisi (işletme profillerinde kullanılabiliyor)
        /// </summary>
        public static string user_city_name;

        /// <summary>
        /// Adres satırı (işletme profili için, şu an boş geliyor)
        /// </summary>
        public static string user_address_street;

        /// <summary>
        /// Hesabın işaretlenmiş kategori bilgisinin gösterilip gösterilmeyeceği
        /// </summary>
        public static string user_should_show_category;

        /// <summary>
        /// Instagram, bu hesabı "ring creator" olarak işaretlemiş mi (özel programlar vs.)
        /// </summary>
        public static string user_is_ring_creator;

        /// <summary>
        /// Hesapta ring/award rozeti gösteriliyor mu
        /// </summary>
        public static string user_show_ring_award;

        /// <summary>
        /// Hesabın profesyonel hesap olarak işaretlenip işaretlenmediği (null da olabiliyor)
        /// </summary>
        public static string user_is_professional_account;

        /// <summary>
        /// Profilde zincir öneriler (benzer hesaplar) açık mı (has_chaining)
        /// </summary>
        public static string user_has_chaining;




        // 2) İlişki durumu(friendship_status – senin açından)

        private static string _fs_following;
        /// <summary>
        /// SEN bu hesabı takip ediyor musun? (true/false)
        /// </summary>
        public static bool fs_following => ParseBool(_fs_following);

        private static string _fs_followed_by;
        /// <summary>
        /// BU hesap seni takip ediyor mu? (true/false)
        /// </summary>
        public static bool fs_followed_by => ParseBool(_fs_followed_by);

        private static string _fs_outgoing_request;
        /// <summary>
        /// Senden bu hesaba giden bekleyen takip isteği var mı?
        /// </summary>
        public static bool fs_outgoing_request => ParseBool(_fs_outgoing_request);

        private static string _fs_incoming_request;
        /// <summary>
        /// Bu hesaptan sana gelen bekleyen takip isteği var mı?
        /// </summary>
        public static bool fs_incoming_request => ParseBool(_fs_incoming_request);

        private static string _fs_blocking;
        /// <summary>
        /// Bu hesabı engelledin mi? (true = engelli)
        /// </summary>
        public static bool fs_blocking => ParseBool(_fs_blocking);

        private static string _fs_is_restricted;
        /// <summary>
        /// Bu hesabı "restrict"e aldın mı? (true = kısıtlı)
        /// </summary>
        public static bool fs_is_restricted => ParseBool(_fs_is_restricted);

        private static string _fs_is_bestie;
        /// <summary>
        /// Bu hesap seni yakın arkadaşlar listesinde mi tutuyor?
        /// </summary>
        public static bool fs_is_bestie => ParseBool(_fs_is_bestie);

        private static string _fs_muting;
        /// <summary>
        /// Bu hesabın gönderilerini sessize aldın mı?
        /// </summary>
        public static bool fs_muting => ParseBool(_fs_muting);

        private static string _fs_is_muting_reel;
        /// <summary>
        /// Bu hesabın reels'lerini sessize aldın mı?
        /// </summary>
        public static bool fs_is_muting_reel => ParseBool(_fs_is_muting_reel);

        private static string _fs_is_feed_favorite;
        /// <summary>
        /// Bu hesabı feed favorilerine ekledin mi?
        /// </summary>
        public static bool fs_is_feed_favorite => ParseBool(_fs_is_feed_favorite);


        //3) Viewer (isteği yapan kullanıcı – yani sen) ile ilgili alanlar

        /// <summary>
        /// İsteği yapan hesabın (senin) Instagram pk değeri
        /// </summary>
        public static string viewer_pk;

        /// <summary>
        /// İsteği yapan hesabın (senin) id değeri (pk ile aynı)
        /// </summary>
        public static string viewer_id;

        /// <summary>
        /// Sen bu context'te organik içgörüleri görebiliyor musun (business analytics vs.)
        /// </summary>
        public static string viewer_can_see_organic_insights;


        // 4) Extensions / status ile ilgili alanlar

        /// <summary>
        /// Sunucu bu GraphQL isteğini final cevap olarak işaretlemiş mi (is_final)
        /// </summary>
        public static string ext_is_final;

        /// <summary>
        /// Sunucu isteği almaya başladığı zaman (ms cinsinden timestamp)
        /// </summary>
        public static string ext_request_start_time_ms;

        /// <summary>
        /// Sunucu cevabı flush etmeye başladığı zaman (ms cinsinden timestamp)
        /// </summary>
        public static string ext_time_at_flush_ms;

        /// <summary>
        /// Ana JSON'un status alanı (örn: "ok")
        /// </summary>
        public static string root_status;


        /// <summary>
        /// Verileri temizle
        /// </summary>
        public static void Clear_Graph_User_Info()
        {
            //1) Kullanıcı (data.user) ile ilgili alanlar
            user_pk = null;
            user_username = null;
            user_full_name = null;
            user_biography = null;
            user_follower_count = null;
            user_following_count = null;
            user_media_count = null;
            user_total_clips_count = null;
            user_is_private = null;
            user_is_business = null;
            user_is_verified = null;
            user_account_type = null;
            user_category = null;
            user_profile_pic_url = null;
            user_hd_profile_pic_url = null;
            user_latest_reel_media = null;
            user_external_url = null;
            user_external_lynx_url = null;
            user_bio_links_raw = null;
            user_linked_fb_name = null;
            user_linked_fb_profile_url = null;
        }
        /// <summary>
        /// GraphQL'den dönen kullanıcı verilerini ayrıştırır ve ilgili değişkenlere atar
        /// </summary>
        public static void Get_Graph_User(string Data)
        {
            // --- data.user --- 
            /// <summary>
            /// Kullanıcının benzersiz Instagram ID'si (profil sahibi için primary key)
            /// </summary>
            user_pk = Help.GetText(Data, "\"pk\":\"", "\",\"friendship_status\"");

            /// <summary>
            // Kullanıcının kullanıcı adı (profilde görünen @kısım)
            /// </summary>
            user_username = Help.GetText(Data, "\"username\":\"", "\",\"live_broadcast_visibility\"");

            /// <summary>
            // Kullanıcının profil adı / görünen isim (bio'nun üstünde görünen isim)
            /// </summary>
            user_full_name = Help.GetText(Data, "\"full_name\":\"", "\",\"is_verified\"");

            /// <summary>
            // Kullanıcının profil biyografisi (çok satırlı açıklama kısmı)
            /// </summary>
            user_biography = Help.GetText(Data, "\"biography\":\"", "\",\"full_name\"");

            /// <summary>
            // Kullanıcının takipçi sayısı
            /// </summary>
            user_follower_count = Help.GetText(Data, "\"follower_count\":", ",\"mutual_followers_count\"");

            /// <summary>
            // Kullanıcının takip ettiği hesap sayısı
            /// </summary>
            user_following_count = Help.GetText(Data, "\"following_count\":", ",\"media_count\"");

            /// <summary>
            // Kullanıcının gönderi (post) sayısı
            /// </summary>
            user_media_count = Help.GetText(Data, "\"media_count\":", ",\"total_clips_count\"");

            /// <summary>
            // Kullanıcının Reels/Clips toplam sayısı
            /// </summary>
            user_total_clips_count = Help.GetText(Data, "\"total_clips_count\":", ",\"latest_besties_reel_media\"");

            /// <summary>
            // Kullanıcının hesabı gizli mi (true = gizli, false = herkese açık)
            /// </summary>
            user_is_private = Help.GetText(Data, "\"is_private\":", ",\"has_story_archive\"");

            /// <summary>
            // Kullanıcının hesabı işletme/creator hesabı mı
            /// </summary>
            user_is_business = Help.GetText(Data, "\"is_business\":", ",\"zip\"");

            /// <summary>
            // Kullanıcının hesabında mavi tik var mı
            /// </summary>
            user_is_verified = Help.GetText(Data, "\"is_verified\":", ",\"show_account_transparency_details\"");

            /// <summary>
            // Hesap tipi (0: normal, 1/2: business/creator vs. iç tip)
            /// </summary>
            user_account_type = Help.GetText(Data, "\"account_type\":", ",\"follower_count\"");

            /// <summary>
            // Kullanıcının hesap kategorisi (örn: \"Digital creator\")
            /// </summary>
            user_category = Help.GetText(Data, "\"category\":\"", "\",\"should_show_category\"");

            /// <summary>
            // Kullanıcının küçük profil fotoğrafı URL'si
            /// </summary>
            user_profile_pic_url = Help.GetText(Data, "\"profile_pic_url\":\"", "\",\"hd_profile_pic_url_info\"");

            /// <summary>
            // Kullanıcının yüksek çözünürlüklü profil fotoğrafı URL'si
            /// </summary>
            user_hd_profile_pic_url = Help.GetText(Data, "\"hd_profile_pic_url_info\":{\"url\":\"", "\"},\"is_unpublished\"");

            /// <summary>
            // Kullanıcının son story/reels paylaşımının timestamp değeri
            /// </summary>
            user_latest_reel_media = Help.GetText(Data, "\"latest_reel_media\":", ",\"has_profile_pic\"");

            /// <summary>
            // Kullanıcının bio kısmına girdiği ana website (ör: wa.me linki)
            /// </summary>
            user_external_url = Help.GetText(Data, "\"external_url\":\"", "\",\"pronouns\"");

            /// <summary>
            // Instagram'ın takip/redirect için kullandığı, external_url'ün lynx üzerinden geçen URL'si
            /// </summary>
            user_external_lynx_url = Help.GetText(Data, "\"external_lynx_url\":\"", "\",\"external_url\"");

            /// <summary>
            // Bio linkleri (WhatsApp / Shopier / Letgo gibi tıklanabilir linkler – ham string)
            /// </summary>
            user_bio_links_raw = Help.GetText(Data, "\"bio_links\":[", "],\"linked_fb_info\"");

            /// <summary>
            // Bağlı Facebook profilinin adı (Instagram hesabına bağlı FB profili)
            /// </summary>
            user_linked_fb_name = Help.GetText(Data, "\"linked_fb_user\":{\"name\":\"", "\",\"profile_url\"");

            /// <summary>
            // Bağlı Facebook profilinin URL'si
            /// </summary>
            user_linked_fb_profile_url = Help.GetText(Data, "\"profile_url\":\"", "\"}},\"text_post_app_badge_label\"");

            /// <summary>
            // Hesabın Instagram tarafından \"şeffaflık detayları\" gösterip göstermediği
            /// </summary>
            user_show_account_transparency_details = Help.GetText(Data, "\"show_account_transparency_details\":", ",\"account_type\"");

            /// <summary>
            // Hesap embed edilmesine izin veriyor mu (false = başka sitelere gömülebilir)
            /// </summary>
            user_is_embeds_disabled = Help.GetText(Data, "\"is_embeds_disabled\":", ",\"is_professional_account\"");

            /// <summary>
            // Hesaba ait şehir bilgisi (işletme profillerinde kullanılabiliyor)
            /// </summary>
            user_city_name = Help.GetText(Data, "\"city_name\":\"", "\",\"is_business\"");

            /// <summary>
            // Adres satırı (işletme profili için, şu an boş geliyor)
            /// </summary>
            user_address_street = Help.GetText(Data, "\"address_street\":\"", "\",\"city_name\"");

            /// <summary>
            // Hesabın işaretlenmiş kategori bilgisinin gösterilip gösterilmeyeceği
            /// </summary>
            user_should_show_category = Help.GetText(Data, "\"should_show_category\":", ",\"is_ring_creator\"");

            /// <summary>
            // Instagram, bu hesabı \"ring creator\" olarak işaretlemiş mi (özel programlar vs.)
            /// </summary>
            user_is_ring_creator = Help.GetText(Data, "\"is_ring_creator\":", ",\"show_ring_award\"");

            /// <summary>
            // Hesapta ring/award rozeti gösteriliyor mu
            /// </summary>
            user_show_ring_award = Help.GetText(Data, "\"show_ring_award\":", ",\"ring_creator_metadata\"");

            /// <summary>
            // Hesabın profesyonel hesap olarak işaretlenip işaretlenmediği (null da olabiliyor)
            /// </summary>
            user_is_professional_account = Help.GetText(Data, "\"is_professional_account\":", ",\"following_count\"");

            /// <summary>
            // Profilde zincir öneriler (benzer hesaplar) açık mı (has_chaining)
            /// </summary>
            user_has_chaining = Help.GetText(Data, "\"has_chaining\":", ",\"remove_message_entrypoint\"");


            // 2) İlişki durumu(friendship_status – senin açından)

            /// <summary>
            // SEN bu hesabı takip ediyor musun? (true/false)
            /// </summary>
            _fs_following = Help.GetText(Data, "\"friendship_status\":{\"following\":", ",");

            /// <summary>
            // BU hesap seni takip ediyor mu? (true/false)
            /// </summary>
            _fs_followed_by = Help.GetText(Data, "\"followed_by\":", ",\"incoming_request\"");

            /// <summary>
            // Senden bu hesaba giden bekleyen takip isteği var mı?
            /// </summary>
            _fs_outgoing_request = Help.GetText(Data, "\"outgoing_request\":", ",\"followed_by\"");

            /// <summary>
            // Bu hesaptan sana gelen bekleyen takip isteği var mı?
            /// </summary>
            _fs_incoming_request = Help.GetText(Data, "\"incoming_request\":", ",\"is_restricted\"");

            /// <summary>
            // Bu hesabı engelledin mi? (true = engelli)
            /// </summary>
            _fs_blocking = Help.GetText(Data, "\"blocking\":", ",\"is_feed_favorite\"");

            /// <summary>
            // Bu hesabı \"restrict\"e aldın mı? (true = kısıtlı)
            /// </summary>
            _fs_is_restricted = Help.GetText(Data, "\"is_restricted\":", ",\"is_bestie\"");

            /// <summary>
            // Bu hesap seni yakın arkadaşlar listesinde mi tutuyor?
            /// </summary>
            _fs_is_bestie = Help.GetText(Data, "\"is_bestie\":", ",\"muting\"");

            /// <summary>
            // Bu hesabın gönderilerini sessize aldın mı?
            /// </summary>
            _fs_muting = Help.GetText(Data, "\"muting\":", ",\"is_muting_reel\"");

            /// <summary>
            // Bu hesabın reels'lerini sessize aldın mı?
            /// </summary>
            _fs_is_muting_reel = Help.GetText(Data, "\"is_muting_reel\":", "}");

            /// <summary>
            // Bu hesabı feed favorilerine ekledin mi?
            /// </summary>
            _fs_is_feed_favorite = Help.GetText(Data, "\"is_feed_favorite\":", ",\"outgoing_request\"");


            //3) Viewer (isteği yapan kullanıcı – yani sen) ile ilgili alanlar

            /// <summary>
            // İsteği yapan hesabın (senin) Instagram pk değeri
            /// </summary>
            viewer_pk = Help.GetText(Data, "\"viewer\":{\"user\":{\"pk\":\"", "\",\"id\"");

            /// <summary>
            // İsteği yapan hesabın (senin) id değeri (pk ile aynı)
            /// </summary>
            viewer_id = Help.GetText(Data, "\"viewer\":{\"user\":{\"pk\":\"" + viewer_pk + "\",\"id\":\"", "\"");

            /// <summary>
            // Sen bu context'te organik içgörüleri görebiliyor musun (business analytics vs.)
            /// </summary>
            viewer_can_see_organic_insights = Help.GetText(Data, "\"can_see_organic_insights\":", ",\"supervision_info\"");

            /// <summary>
            // Sunucu bu GraphQL isteğini final cevap olarak işaretlemiş mi (is_final)
            /// </summary>
            ext_is_final = Help.GetText(Data, "\"extensions\":{\"is_final\":", ",\"server_metadata\"");

            /// <summary>
            // Sunucu isteği almaya başladığı zaman (ms cinsinden timestamp)
            /// </summary>
            ext_request_start_time_ms = Help.GetText(Data, "\"request_start_time_ms\":", ",\"time_at_flush_ms\"");

            /// <summary>
            // Sunucu cevabı flush etmeye başladığı zaman (ms cinsinden timestamp)
            /// </summary>
            ext_time_at_flush_ms = Help.GetText(Data, "\"time_at_flush_ms\":", "}}");




            /// <summary>
            /// Ana JSON'un status alanı (örn: \"ok\")
            /// </summary>

            root_status = Help.GetText(Data, "\"status\":\"", "\"}");
       
    }
    }
}
