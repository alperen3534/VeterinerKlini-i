# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## 1. Proje Bilgileri

- Geliştirici: Yusuf Alperen Sekitaş
- Üniversite: Sakarya Üniversitesi
- Bölüm: Bilişim Sistemleri Mühendisliği
- Ders: Web Programlama
- Öğrenci Numarası: B241200050
- Ders Grubu: A
- GitHub: https://github.com/alperen3534/VeterinerKlini-i

## 2. Projenin Amacı

Bu proje, veteriner kliniklerinin günlük iş süreçlerini dijital
ortamda yönetebilmesi amacıyla geliştirilmiştir.

Sistem; evcil hayvan sahiplerinin randevu oluşturmasını,
veterinerlerin hasta kayıtlarını takip etmesini ve yöneticilerin
klinik işlemlerini merkezi bir sistem üzerinden yönetmesini sağlar.

## 3. Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- LINQ
- Razor View Engine
- HTML, CSS ve JavaScript
- Bootstrap 5
- REST API
- Model Context Protocol (MCP)
- Git ve GitHub

## 4. Projenin Temel Özellikleri

- Kullanıcı kayıt ve giriş işlemleri
- Rol bazlı kimlik doğrulama ve yetkilendirme
- Veteriner yönetimi
- Hizmet yönetimi
- Klinik çalışma saatlerinin yönetimi
- Veteriner müsaitlik planlaması
- Evcil hayvan kayıtları ve kilo bilgisi
- Randevu oluşturma ve takip
- Randevu çakışma kontrolü
- Randevu onay işlemleri
- Randevu ücretlerinin takibi
- Aşı geçmişinin yönetimi
- Muayene kayıtlarının yönetimi
- REST API üzerinden veri erişimi
- LINQ ile hizmet bazlı raporlama
- MCP araçları üzerinden klinik işlemleri

## 5. Kullanıcı Rolleri

### Admin

Klinik yönetimi, veteriner ve hizmet kayıtları ile yönetimsel
işlemlerden sorumludur.

### Veteriner

Veteriner hesabı üzerinden çalışma planı, randevu ve hasta
takibiyle ilgili işlemleri gerçekleştirir.

### Üye

Evcil hayvanlarını sisteme kaydedebilir, randevu oluşturabilir
ve yetkisi dahilindeki hayvan kayıtlarını görüntüleyebilir.

Kimlik doğrulama ve rol bazlı yetkilendirme işlemlerinde
ASP.NET Core Identity kullanılmıştır.

## 6. Proje Mimarisi

Proje MVC (Model-View-Controller) mimarisine uygun olarak
geliştirilmiştir.

| Klasör | Görevi |
| --- | --- |
| Models | Veri modelleri, ViewModel ve DTO sınıfları |
| Views | Kullanıcı arayüzleri ve Razor sayfaları |
| Controllers | Kullanıcı istekleri ve uygulama işlemleri |
| Data | Veritabanı bağlantısı ve rol tanımlamaları |
| Services | Ortak iş mantığı ve sorgu işlemleri |
| Mcp | Model Context Protocol araçları |
| Migrations | Veritabanı şema değişiklikleri |
| wwwroot | CSS, JavaScript ve statik dosyalar |

### Servis Katmanı

Tekrarlanan kodları azaltmak ve uygulamanın bakımını
kolaylaştırmak amacıyla ortak servis katmanı oluşturulmuştur.

- KlinikSorguServisi: Hizmet, müsaitlik ve aşı geçmişi sorguları.
- RandevuServisi: Randevu oluşturma işlemlerindeki ortak iş mantığı.

DTO sınıfları kullanılarak API üzerinden döndürülen veriler
düzenlenmiş ve gereksiz model verilerinin aktarılması azaltılmıştır.

## 7. Veritabanı Tasarımı

Veritabanı işlemleri Entity Framework Core ve SQLite
kullanılarak gerçekleştirilmiştir.

ApplicationDbContext sınıfı IdentityDbContext üzerinden
türetilmiştir.

Temel veri modelleri:

| Model | Açıklama |
| --- | --- |
| EvcilHayvan | Evcil hayvan bilgileri |
| Veteriner | Veteriner bilgileri |
| Hizmet | Klinik tarafından sunulan hizmetler |
| VeterinerHizmet | Veteriner ve hizmet eşleştirmeleri |
| VeterinerMusaitlik | Veteriner çalışma planları |
| KlinikCalismaSaati | Kliniğin haftalık çalışma saatleri |
| Randevu | Randevu bilgileri ve durumları |
| AsiKaydi | Hayvanların aşı kayıtları |
| MuayeneKaydi | Hayvanların muayene kayıtları |

Veritabanı şeması migration dosyaları aracılığıyla yönetilmektedir.

Klinik çalışma saatleri başlangıç verisi olarak hafta içi
09.00-18.00 şeklinde tanımlanmıştır.

## 8. REST API

KlinikApiController sınıfı üzerinden REST API servisleri
sunulmaktadır.

| HTTP | Endpoint | Açıklama |
| --- | --- | --- |
| GET | /api/hizmetler | Klinik hizmetlerini listeler |
| GET | /api/veterinerler | Veterinerleri listeler ve hizmete göre filtreler |
| GET | /api/musaitlik | Hizmet ve tarihe göre müsaitlik sorgular |
| GET | /api/hayvanlar/{id}/asilar | Yetki dahilinde aşı geçmişini getirir |
| GET | /api/raporlar/hizmetler | Admin için hizmet bazlı rapor oluşturur |

### LINQ Kullanımı

Verilerin filtrelenmesi, sıralanması, gruplandırılması
ve raporlanmasında LINQ kullanılmıştır.

Kullanılan temel LINQ metotları:

- Where
- Any
- Select
- OrderBy
- GroupBy
- Count
- Sum

Hizmet bazlı raporlarda toplam randevu sayısı,
tamamlanan randevu sayısı, tamamlanan randevuların toplam
ücreti ve ücret bilgisi eksik tamamlanmış kayıtlar hesaplanmaktadır.

## 9. MCP Entegrasyonu

Model Context Protocol entegrasyonu ile klinik işlemlerinin
MCP uyumlu istemciler tarafından kullanılabilmesi sağlanmıştır.

KlinikMcpTools sınıfında dört araç tanımlanmıştır.

| MCP Aracı | Görevi |
| --- | --- |
| hizmetleri_listele | Klinik hizmetlerini listeler |
| uygun_saatleri_listele | Hizmet ve tarihe göre uygun saatleri listeler |
| asi_takvimi | Yetkili kullanıcının hayvan aşı geçmişini gösterir |
| randevu_olustur | Üyenin kendi hayvanı için randevu oluşturmasını sağlar |

Aşı geçmişi sorgulamasında kullanıcı kimliği kontrol edilir.

Randevu oluşturma aracında üye rolü, kullanıcı kimliği,
tarih formatı ve kullanıcı onayı kontrol edilmektedir.

REST API ve MCP tarafında ortak servislerin kullanılmasıyla
kod tekrarı azaltılmıştır.

## 10. Kurulum ve Çalıştırma

Projenin çalıştırılması için .NET 10 SDK gereklidir.

Proje klasöründe aşağıdaki komutlar çalıştırılır:

    dotnet restore
    dotnet build
    dotnet ef database update
    dotnet run

Migration komutu için dotnet-ef aracının kurulu olması gerekir.

Uygulamanın erişim adresi terminal çıktısında gösterilir.
Yerel geliştirme ortamında kullanılan adres:

    http://localhost:5149

## 11. Güvenlik

- ASP.NET Core Identity ile kimlik doğrulama
- Rol bazlı erişim kontrolü
- Yetki gerektiren API işlemlerinin korunması
- MCP araçlarında kullanıcı ve rol kontrolleri
- Randevu oluşturma işleminde kullanıcı onayı
- Form ve tarih bilgilerinin doğrulanması

## 12. Sonuç

Veteriner kliniğinin randevu, hasta takibi, hizmet yönetimi
ve veteriner planlaması gibi temel süreçlerini tek bir
uygulama üzerinden yönetebilen bir sistem geliştirilmiştir.

MVC mimarisi, Entity Framework Core, Identity, REST API
ve MCP teknolojileri bir arada kullanılmıştır.

Ortak servis katmanı ve DTO yapıları ile kod tekrarının
azaltılması ve sürdürülebilir bir uygulama yapısı
oluşturulmuştur.


## 13. ER Diyagramı

Aşağıdaki diyagram, uygulamanın temel veritabanı tablolarını,
birincil anahtarlarını, yabancı anahtarlarını ve ilişkilerini göstermektedir.

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvan : sahip
    AspNetUsers |o--o| Veteriner : kullanici
    EvcilHayvan ||--o{ Randevu : randevular
    Veteriner ||--o{ Randevu : randevular
    Hizmet ||--o{ Randevu : hizmet
    EvcilHayvan ||--o{ AsiKaydi : asilar
    EvcilHayvan ||--o{ MuayeneKaydi : muayeneler
    Veteriner ||--o{ MuayeneKaydi : muayeneler
    Randevu |o--o| MuayeneKaydi : muayene
    Veteriner ||--o{ VeterinerHizmet : sunar
    Hizmet ||--o{ VeterinerHizmet : eslesir
    Veteriner ||--o{ VeterinerMusaitlik : plan

    AspNetUsers {
        string Id PK
        string UserName
        string Email
    }

    EvcilHayvan {
        int Id PK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        double Kilo
        string Cinsiyet
        string SahipId FK
    }

    Veteriner {
        int Id PK
        string Ad
        string Soyad
        string Uzmanlik
        string Telefon
        string Email
        string KullaniciId FK,UK
    }

    Hizmet {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
        string Aciklama
    }

    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime BaslangicTarihi
        datetime BitisTarihi
        decimal Ucret
        string Durum
        string Not
    }

    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        datetime UygulamaTarihi
        datetime SonrakiAsiTarihi
        string Aciklama
    }

    MuayeneKaydi {
        int Id PK
        int RandevuId FK,UK
        int EvcilHayvanId FK
        int VeterinerId FK
        datetime MuayeneTarihi
        string Teshis
        string Tedavi
        string Not
    }

    VeterinerHizmet {
        int VeterinerId PK,FK
        int HizmetId PK,FK
    }

    VeterinerMusaitlik {
        int Id PK
        int VeterinerId FK
        DayOfWeek Gun
        TimeOnly BaslangicSaati
        TimeOnly BitisSaati
    }

    KlinikCalismaSaati {
        int Id PK
        DayOfWeek Gun UK
        bool Acik
        TimeOnly BaslangicSaati
        TimeOnly BitisSaati
    }
```

### Veritabanı İlişkileri

- Bir kullanıcı birden fazla evcil hayvana sahip olabilir.
- Bir evcil hayvanın birden fazla randevu, aşı ve muayene kaydı olabilir.
- Bir veteriner birden fazla hizmet sunabilir.
- Veteriner ve hizmet arasındaki çoktan çoğa ilişki VeterinerHizmet tablosu ile yönetilmektedir.
- Veterinerlerin haftalık müsaitlik bilgileri ayrı bir tabloda tutulmaktadır.
- Bir randevu en fazla bir muayene kaydı ile ilişkilendirilebilir.
- Klinik çalışma saatleri merkezi olarak yönetilmektedir.
- Birleşik anahtarlar ve benzersiz indeksler ile veri bütünlüğü desteklenmektedir.



## 14. REST API İstek ve Cevap Örneği

Örnek istek:

    GET http://localhost:5149/api/hizmetler

Örnek cevap (HTTP 200):

    [{"id":3,"ad":"genel muayene","sureDakika":30,"ucret":500}]

Müsaitlik sorgusu:

    GET /api/musaitlik?hizmetId=3&tarih=2026-12-24

## 15. Yönetici Hesabı ve MCP Bağlantısı

- Yönetici: B241200050@sakarya.edu.tr
- Şifre: Ödev yönergesinde belirtilen şifre
- MCP adresi: http://localhost:5149/mcp
- Bağlantı türü: Streamable HTTP
- Test istemcisi: MCP Inspector


## 16. Uygulama ve Test Ekran Görüntüleri


![Screenshot 2026-12-18 133007](docs/screenshots/Screenshot%202026-12-18%20133007.png)


![Screenshot 2026-12-18 133036](docs/screenshots/Screenshot%202026-12-18%20133036.png)


![Screenshot 2026-12-18 133053](docs/screenshots/Screenshot%202026-12-18%20133053.png)


![Screenshot 2026-12-18 133137](docs/screenshots/Screenshot%202026-12-18%20133137.png)


![Screenshot 2026-12-18 133153](docs/screenshots/Screenshot%202026-12-18%20133153.png)


![Screenshot 2026-12-18 133210](docs/screenshots/Screenshot%202026-12-18%20133210.png)


![Screenshot 2026-12-18 133225](docs/screenshots/Screenshot%202026-12-18%20133225.png)


![Screenshot 2026-12-18 133243](docs/screenshots/Screenshot%202026-12-18%20133243.png)


![Screenshot 2026-12-18 133302](docs/screenshots/Screenshot%202026-12-18%20133302.png)


![Screenshot 2026-12-18 133404](docs/screenshots/Screenshot%202026-12-18%20133404.png)


![Screenshot 2026-12-18 133427](docs/screenshots/Screenshot%202026-12-18%20133427.png)


![Screenshot 2026-12-18 140443](docs/screenshots/Screenshot%202026-12-18%20140443.png)


![Screenshot 2026-12-18 140839](docs/screenshots/Screenshot%202026-12-18%20140839.png)


![Screenshot 2026-12-18 141059](docs/screenshots/Screenshot%202026-12-18%20141059.png)


![Screenshot 2026-12-18 141240](docs/screenshots/Screenshot%202026-12-18%20141240.png)

