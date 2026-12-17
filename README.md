# Kütüphane Yönetim Sistemi

C# Windows Forms masaüstü uygulaması. MVC katmanları `Views`, `Controllers`, `Models` ve `Data` klasörlerine ayrılmıştır. MySQL kullanır.

## Çalıştırma
1. MySQL Workbench'te `database.sql` dosyasını açıp çalıştırın.
2. `Data/Database.cs` içindeki sunucu, kullanıcı ve parola bilgilerini kendi MySQL kurulumunuza göre düzenleyin.
3. Visual Studio'da `KutuphaneYonetim.csproj` dosyasını açın; MySqlConnector paketinin geri yüklenmesini bekleyin, sonra F5'e basın.
4. İlk açılışta veritabanında hiç kullanıcı yoksa demo yönetici oluşturulur: kullanıcı adı `admin`, şifre `Admin123!`. İlk girişten sonra uygulamanın veri tabanından oluşturduğu normal kullanıcı hesabını kullanabilirsiniz. Demo şifresini gerçek kullanımda değiştirin.

## Özellikler
- PBKDF2 ile parola özeti ve kullanıcı girişi/kaydı
- Admin rolü için kitap ekleme, güncelleme ve silme
- Kullanıcı rolü için kitapları listeleme ve arama
- Parametreli SQL sorguları ve hata mesajları
- SMTP üzerinden gerçek e-posta gönderim testi. Gmail kullanıyorsanız iki aşamalı doğrulama açıp bir Google uygulama parolası üretin; uygulama parolasını rapora/GitHub'a koymayın. SMTP alanlarını uygulamadaki E-posta testi penceresinde girin.

## Sunum akışı
1. `admin` ile giriş yapıp kitapları listeleyin, kitap ekleyin/düzenleyin/silin.
2. Arama kutusunu gösterin.
3. Kullanıcı kaydı oluşturun; kullanıcı rolüyle giriş yapıp yönetim düğmelerinin olmadığını gösterin.
4. E-posta testi penceresinden size ait bir alıcı adrese e-posta gönderin ve gelen kutusunu görüntüleyin.

Rapor ve sunumda yalnızca gerçekten çalıştırıp doğruladığınız özellikleri anlatın. E-posta göndermek için geçerli SMTP hesabı ve uygulama parolası gerekir.
