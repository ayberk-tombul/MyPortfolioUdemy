# MyPortfolio - ASP.NET Core MVC Projesi

Bu proje, ASP.NET Core MVC kullanılarak geliştirilmiş dinamik bir kişisel portfolyo web sitesidir. Proje, modern bir tasarım ile temel portfolyo bileşenlerini (Hakkımda, Yetenekler, Deneyimler, Projeler vb.) içermektedir.

---

## 📜 Proje Hakkında

Bu portfolyo sitesi, bir yazılımcının veya herhangi bir profesyonelin çalışmalarını, yeteneklerini ve deneyimlerini sergilemesi için tasarlanmıştır. Veritabanı destekli yapısı sayesinde tüm içerikler (hakkımda yazıları, proje detayları, yetenek listeleri) dinamik olarak yönetilebilmektedir.

---

## 🚀 Kullanılan Teknolojiler

### Backend
*   **.NET Core / ASP.NET Core MVC:** Projenin ana çatısı ve mimarisi.
*   **C#:** Uygulama geliştirme dili.
*   **Entity Framework Core:** Veritabanı işlemleri için kullanılan ORM aracı.
*   **Code-First Yaklaşımı:** Veritabanı şeması, C# sınıfları (Entity'ler) üzerinden yönetilmiştir.

### Frontend
*   **HTML5 & CSS3:** Modern web standartları.
*   **JavaScript & jQuery:** İstemci tarafı etkileşimleri için.
*   **Bootstrap:** Duyarlı (responsive) tasarım için kullanılan CSS framework'ü.
*   **Hola Master Template:** Projenin genel görünümü için kullanılan hazır web teması.

### Mimari
*   **Katmanlı Mimari (Layered Architecture):** Sunum (Presentation) ve Veri Erişim (Data Access) katmanları belirgin bir şekilde ayrılmıştır.
*   **MVC (Model-View-Controller):** Kodun organize ve yönetilebilir olmasını sağlayan tasarım deseni.
*   **ViewComponents:** Tekrar kullanılabilir ve modüler arayüz bileşenleri oluşturmak için kullanılmıştır.

---

## ✨ Özellikler

*   **Dinamik İçerik Yönetimi:** Sitedeki tüm metinler ve listeler veritabanından gelmektedir.
*   **Hakkımda Bölümü:** Kendinizi tanıtabileceğiniz bir alan.
*   **Öne Çıkan Özellikler:** Sunduğunuz hizmetleri veya temel yetkinliklerinizi sergileyin.
*   **Yetenekler:** Sahip olduğunuz yetenekleri listeleyin.
*   **Deneyimler:** Eğitim ve iş geçmişinizi zaman çizelgesi formatında gösterin.
*   **Portfolyo:** Tamamladığınız projeleri görselleriyle birlikte sergileyin.
*   **İstatistikler:** Başarılarınızı sayılarla ifade edin (Tamamlanan Projeler, Müşteri Memnuniyeti vb.).
*   **Referanslar:** Müşteri veya iş arkadaşlarınızın hakkınızdaki yorumları.
*   **İletişim Formu:** Ziyaretçilerin sizinle kolayca iletişime geçmesini sağlar.

---

## 🔧 Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1.  **Depoyu Klonlayın:**
    ```bash
    git clone https://github.com/kullanici-adiniz/proje-adiniz.git
    ```

2.  **Visual Studio ile Açın:**
    `MyPortolioUdemy.sln` dosyasını Visual Studio 2022 veya üzeri bir sürümle açın.

3.  **Veritabanı Bağlantısını Yapılandırın:**
    `appsettings.json` dosyasındaki `ConnectionStrings` bölümünü kendi yerel veritabanı bilgilerinize göre güncelleyin.
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=KENDI_SUNUCU_ADINIZ;Database=MyPortfolioDb;Integrated Security=True;TrustServerCertificate=True;"
    }
    ```

4.  **Veritabanını Oluşturun:**
    Package Manager Console (PMC) üzerinden aşağıdaki komutu çalıştırarak veritabanını ve tabloları oluşturun:
    ```powershell
    Update-Database
    ```

5.  **Projeyi Başlatın:**
    Visual Studio'da `F5` tuşuna basarak veya `IIS Express` profilini seçerek projeyi başlatın.
