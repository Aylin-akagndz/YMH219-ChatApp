# YMH219-ChatApp

Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirilen, TCP üzerinden çalışan istemci-sunucu sohbet uygulaması (Windows Forms).

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- System.Net.Sockets (TcpListener, TcpClient)
- StreamReader / StreamWriter, async/await
- Visual Studio 2026

## Kurulum ve Çalıştırma
1. `git clone https://github.com/Aylin-akagndz/YMH219-ChatApp.git`
2. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile açın.
3. `ChatServer` projesini çalıştırıp **Başlat**'a basın (varsayılan port 5000).
4. `ChatClient` projesine sağ tık → Hata Ayıkla → Yeni Örnek Başlat ile istemci(ler) açın.
5. Kullanıcı adı girip **Bağlan** deyin, mesaj yazıp **Mesaj Gönder**'e basın.
6. Aynı ağdaki başka bir bilgisayardan bağlanmak için istemcide sunucu adresi olarak sunucunun IP adresi girilir.

## Temel Özellikler
- Sunucu birden fazla istemciyi eşzamanlı kabul eder ve mesajları herkese dağıtır
- İstemci kullanıcı adı ile bağlanır, aynı ad ikinci kez kullanılamaz
- Gönderilen ve alınan mesajlar zaman bilgisiyle gösterilir
- Bağlan, Mesaj Gönder ve Bağlantıyı Kes işlevleri
- Sunucuda bağlı istemciler (ad, adres, bağlanma saati) listelenir
- Bağlantı hataları uygulama kapanmadan kullanıcıya bildirilir
- Birden fazla istemci aynı odada sohbet eder

## Sınıf Yapısı
- `ServerHost`: dinleme, istemci yönetimi, mesaj dağıtımı
- `ClientConnection`: sunucu tarafında tek istemci bağlantısı
- `ChatConnection`: istemci tarafında bağlantı ve alma döngüsü
- `ChatMessage`: mesaj protokolünü çözümleme
- `Form1` (her iki projede): arayüz

## Ekran Görüntüleri
![Sunucu ve iki istemci](screenshots/chat1.png)
![İstemci](screenshots/chat2.png)
![Sunucu durdurulunca bağlantı kopma hatası](screenshots/chat3.png)

## Bilinen Sınırlamalar
- Özel mesaj ve mesaj geçmişi dosyası yok
- Mesajlar şifrelenmez

## Öğrenci
Aylin Akagündüz — 250541011