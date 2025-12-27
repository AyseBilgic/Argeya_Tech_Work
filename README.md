# 🚀 Cyber-Interface İletişim Portalı (Teknik Ödev)

Bu proje, **Argeya Tech** kariyer sayfası başvurusu için teknik yetkinlikleri sergilemek amacıyla geliştirilmiş, fütüristik arayüz tasarımına sahip bir **ASP.NET Core 9.0 MVC** uygulamasıdır.

## 🛠️ Kullanılan Teknolojiler
- **Backend:** .NET 9.0 (C#) / ASP.NET Core MVC
- **Veritabanı:** Entity Framework Core & SQLite (Taşınabilir Veritabanı)
- **Frontend:** HTML5, CSS3, JavaScript (ES6+)
- **Kütüphaneler:**
  - **Bootstrap 5:** Modern grid sistemi.
  - **Vanilla-Tilt.js:** Fare hareketine duyarlı 3D kart efekti.
  - **SweetAlert2:** Profesyonel ve animasyonlu kullanıcı geri bildirimi.
  - **Canvas API:** Arka planda dinamik yıldız/veri akışı animasyonu.
  - **FontAwesome:** Vektörel siber ikonlar.

## ✨ Öne Çıkan Özellikler

### 1. Fütüristik "Cyber" Arayüz
Standart form tasarımlarının dışına çıkılarak, bir siber terminal veya dijital kontrol paneli hissi veren **Glassmorphism** (buzlu cam) tasarımı uygulandı. Sayfa yüklenirken formun 3D bir kapak gibi açılma animasyonu (`unfold effect`) eklenerek kullanıcı deneyimi zenginleştirildi.

### 2. SQLite ile Sıfır Konfigürasyon (Portability)
Mülakat değerlendirme sürecinde, projeyi inceleyen kişinin bilgisayarında SQL Server kurulumu veya bağlantı dizesi (connection string) ayarlarıyla vakit kaybetmemesi için **SQLite** tercih edilmiştir. 
- **Avantajı:** Uygulama çalıştırıldığı anda `iletisim.db` dosyasını otomatik oluşturur, harici bir veritabanı sunucusu gerektirmez.

### 3. Gelişmiş Validasyon ve Güvenlik
- **Data Annotations:** Model seviyesinde zorunlu alanlar, e-posta formatı ve telefon numarası doğrulaması yapılmıştır.
- **Client-Side & Server-Side Validation:** Hem tarayıcıda anlık kontrol hem de sunucu tarafında `ModelState` kontrolü ile çift katmanlı veri güvenliği sağlanmıştır.

## 🚀 Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/AyseBilgic/Argeya_Tech_Work.git