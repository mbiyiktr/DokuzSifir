# InstagramGraphApi

![InstagramGraphApi uygulama ekranı](githubimg.png)

[Uygulama videosunu YouTube’da izle](https://youtu.be/7QyjLXQL-7w)

DokuzSifir, Instagram hesabını Windows masaüstünden yönetmek için C#, .NET 9, Windows Forms ve WebView2 ile geliştirdiğim bir uygulamadır.

## Özellikler

- Hesapla giriş ve yerel WebView2 profili üzerinden kayıtlı oturumu yeniden açma.
- Bildirimleri görüntüleme ve seçilen kurala göre takip işlemlerini yürütme.
- Gönderi bağlantısından beğeni durumunu okuma, gönderiyi beğenme veya beğeniyi kaldırma.
- Kullanıcı adına göre profil ve takip bilgilerini sorgulama.

## Çalıştırma

Windows, .NET 9 SDK ve Microsoft Edge WebView2 Runtime gerekir. `DokuzSifir.sln` dosyasını Visual Studio’da açıp **F5** ile başlatabilir veya depo kökünde şu komutu çalıştırabilirsin.

```powershell
dotnet run --project .\DokuzSifir\DokuzSifir.csproj
```

Uygulama, oturumu yeniden açmak için WebView2 profilini yerel diskte saklar. Kullanıcı profilleri ve oturum dosyaları depoya dahil edilmez. Instagram web arayüzündeki değişiklikler bazı işlevleri etkileyebilir.
