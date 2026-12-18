# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci numarası:** B251200350  
**Adı soyadı:** Buse Aydın  
**Ders grubu:** 1. Öğretim A Grubu  
**GitHub bağlantısı:** https://github.com/aydinbuse/VeterinerKlinigi

## 1. Projenin amacı

Bu projede tek bir veteriner kliniğinin hizmetlerini, veteriner hekimlerini, evcil hayvan kayıtlarını ve randevularını yönetebilen bir web uygulaması geliştirilmiştir. Hayvan sahipleri sisteme kayıt olup birden fazla evcil hayvan ekleyebilir ve uygun hekimden randevu alabilir. Veterinerler kendi randevularını yönetebilir, muayene notu ve aşı kaydı oluşturabilir. Admin klinik bilgilerini ve kayıtları yönetir.

## 2. Kullanılan teknolojiler

- ASP.NET Core MVC ve .NET 10 (C#)
- SQLite, Entity Framework Core (Code First, Migration), LINQ
- ASP.NET Core Identity
- ModelContextProtocol.AspNetCore
- Bootstrap 5, HTML5, CSS3, JavaScript ve jQuery

## 3. Kurulum ve çalıştırma

Bilgisayarda .NET 10 SDK kurulu olmalıdır. MacBook M serisi için SDK'nın macOS Arm64 sürümü kullanılabilir.

Projenin kök dizininde terminal açılarak aşağıdaki komutlar çalıştırılır:

```bash
dotnet restore
dotnet run --urls http://localhost:5050
```

Tarayıcıda http://localhost:5050 adresi açılır. İlk çalıştırmada EF Core migration otomatik uygulanır, SQLite veritabanı ve gerekli roller oluşturulur. Örnek klinik ve üç hizmet de başlangıçta eklenir.

Admin giriş bilgileri ödevde belirtilen şekilde hazırlanmıştır:

- E-posta: B251200350@sakarya.edu.tr
- Şifre: sau

Admin panelindeki **Veteriner yönetimi** bölümünden bir veteriner eklenerek kendisine giriş için e-posta ve şifre atanır. Üye hesabı ana sayfadaki **Üye ol** bağlantısından oluşturulur.

## 4. Veritabanı modeli

Uygulamada tek klinik kullanıldığı için Clinic tablosunda bir kayıt tutulur. Hekimler ile hizmetler arasında çoktan çoğa ilişki vardır ve DoctorService ara tablosu EF Core tarafından oluşturulur. Bir kullanıcı birden fazla evcil hayvana, bir evcil hayvan birden fazla aşı kaydına ve randevuya sahip olabilir. Randevu kaydında hizmetin o andaki fiyatı ve süresi ayrıca saklanır.

```mermaid
erDiagram
    Clinics {
        int Id PK
        string Name
        time OpensAt
        time ClosesAt
        bool SaturdayOpen
    }
    AspNetUsers {
        string Id PK
        string Email
        string PasswordHash
    }
    AspNetRoles {
        string Id PK
        string Name
    }
    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }
    Doctors {
        int Id PK
        string UserId FK
        string Name
        string Specialty
        time StartsAt
        time EndsAt
        bool WorksSaturday
    }
    Services {
        int Id PK
        string Name
        int DurationMinutes
        decimal Price
    }
    DoctorService {
        int DoctorId PK, FK
        int ServicesId PK, FK
    }
    Pets {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        datetime BirthDate
        double Weight
    }
    Vaccines {
        int Id PK
        int PetId FK
        string Name
        datetime GivenDate
        datetime NextDate
    }
    Appointments {
        int Id PK
        int PetId FK
        int DoctorId FK
        int ServiceId FK
        datetime Start
        int DurationMinutes
        decimal Price
        string Status
        string ExamNote
    }
    AspNetUsers ||--o{ AspNetUserRoles : has
    AspNetRoles ||--o{ AspNetUserRoles : contains
    AspNetUsers ||--o| Doctors : account
    AspNetUsers ||--o{ Pets : owns
    Doctors ||--o{ DoctorService : provides
    Services ||--o{ DoctorService : assigned
    Pets ||--o{ Vaccines : receives
    Pets ||--o{ Appointments : books
    Doctors ||--o{ Appointments : handles
    Services ||--o{ Appointments : includes
```

## 5. Uygulamanın işleyişi

Admin klinik çalışma saatlerini, hizmet adını, süresini ve ücretini düzenler. Hekimlerin uzmanlıkları, hizmetleri ve çalışma saatleri admin panelinden tanımlanır. Klinik pazar günü kapalıdır; cumartesi için klinik ve hekim bazında seçim yapılabilir.

Üye kendi evcil hayvanını ve hizmeti seçerek uygun saatleri görüntüler. Randevu kaydedilirken klinik ve hekim saatleri, hekimin verdiği hizmet ve mevcut randevular kontrol edilir. Çakışma hesabında başlangıç saati ve hizmet süresi birlikte kullanılır. Randevu önce Bekliyor durumundadır. Admin veya ilgili hekim onaylar ya da reddeder. Hekim onaylanan randevuyu tamamlayabilir ve muayene notu yazabilir.

Hizmet, veteriner, evcil hayvan, aşı ve randevu kayıtları için listeleme, ekleme, düzenleme ve silme işlemleri bulunmaktadır. Bağlı randevu veya aşı kaydı olan temel kayıtlar önce ilişkili kayıtlar silinmeden silinemez. Aşıları admin veya ilgili tamamlanmış randevunun hekimi kaydeder. Üye yalnızca kendi aşı kayıtlarını okuyabilir.

Formlarda Data Annotations ve jQuery Validation ile istemci ve sunucu doğrulaması yapılır. Tarih, saat ve yetki gibi iş kuralları sunucu tarafında da kontrol edilir. Üyenin evcil hayvanları ve randevuları giriş yapan kullanıcının kimliği ile filtrelenir. Hekim yalnızca kendi randevularını yönetebilir.

## 6. Ekran görüntüleri

### 6.1 Ana sayfa

### 6.2 Üye olma ve giriş ekranı

### 6.3 Admin paneli ve hizmet yönetimi

### 6.4 Klinik çalışma saatleri ve veteriner tanımlama

### 6.5 Evcil hayvan ve aşı kayıtları

### 6.6 Randevu oluşturma ve çakışma uyarısı

### 6.7 Veteriner randevu onaylama ve muayene notu

## 7. REST API

API, Entity Framework Core ile veritabanına ulaşır. LINQ kullanılarak hizmete göre hekimler, uygun randevu saatleri, üyenin aşıları ve tamamlanan randevular filtrelenir. API, entity nesneleri yerine DTO nesneleri döndürür. Giriş yapılması gerekir.

| HTTP | Uç | Açıklama |
|---|---|---|
| GET | /api/uygun-saatler?hizmetId=1&tarih=2026-12-21 | Hizmete ve tarihe göre uygun hekim ve saatleri getirir. |
| GET | /api/asilar?hayvanAdi=Pamuk | Üyenin kendi hayvanının aşı takvimini getirir. |
| GET | /api/rapor | Admin için tamamlanan randevu sayısını ve ciroyu hizmete göre hesaplar. |

Örnek istek (giriş yapılmış üye ile):

```http
GET /api/asilar?hayvanAdi=Pamuk
```

Örnek cevap (200 OK):

```json
[
  {
    "petName": "Pamuk",
    "name": "Karma",
    "givenDate": "2026-12-18T00:00:00",
    "nextDate": "2027-12-18T00:00:00"
  }
]
```

Başarılı isteklerde 200, hatalı tarih veya parametrede 400, bulunamayan veya üyeye ait olmayan hayvanda 404 ve yetkisiz kimliklerde 401/403 durum kodları kullanılır. Admin panelindeki ciro tablosu ve randevu formundaki uygun saatler API üzerinden jQuery ile alınır.

### 7.1 API ekran görüntüsü

## 8. MCP sunucusu

MCP sunucusunun adresi http://localhost:5050/mcp şeklindedir. Streamable HTTP transport kullanılır. MCP ve MVC ile REST API aynı ClinicService sınıfında tanımlanan uygunluk, aşı ve randevu kurallarını kullanır.

| Araç | Parametreler | Açıklama |
|---|---|---|
| uygun_saatler | hizmetId, tarih | Seçilen tarihte hizmeti verebilen uygun hekimleri listeler. |
| asi_takvimi | hayvanAdi | Giriş yapan üyenin hayvanının aşılarını listeler. |
| randevu_olustur | hayvanId, hizmetId, hekimId, tarihSaat | Kurallara uygunsa Bekliyor durumunda randevu kaydeder, değilse hata nedenini döndürür. |

MCP ucu Basic Authentication ile korunmaktadır. Yalnızca Üye rolündeki hesap ile araçlar kullanılabilir. Hayvan ve randevu işlemlerinde hesap sahibinin kullanıcı kimliği kontrol edilir. Basic Authentication bu yerel ödev uygulamasında kullanılmaktadır; gerçek bir uzak sunucuda HTTPS kullanılmalıdır.

MCP Inspector ile test etmek için Node.js kurulu olmalıdır. Uygulama çalışırken ayrı bir terminalde:

```bash
npx @modelcontextprotocol/inspector
```

Inspector tarayıcı arayüzünde transport olarak Streamable HTTP, URL olarak http://localhost:5050/mcp seçilir. Üye hesabının e-posta ve şifresi kullanılarak Authorization başlığı hazırlanır. Terminalde:

```bash
printf '%s' 'uye@example.com:ornekSifre' | base64
```

Inspector Authentication/Headers bölümünde Header Name alanına Authorization, değerine Basic ve bir boşluktan sonra terminalde çıkan Base64 değer yazılır. Kendi deneme hesabının bilgileri kullanılmalıdır. Bağlantı kurulduktan sonra Tools bölümünde List Tools seçilerek üç araç görüntülenir.

Örnek araç çağrıları (kimlikler sistemde oluşturulan kayıtlara göre değiştirilir; hayvan kimliği Evcil Hayvanlar, hizmet ve hekim kimlikleri admin listelerinde görülebilir):

```json
{"hizmetId": 1, "tarih": "2026-12-21"}
```

```json
{"hayvanAdi": "Pamuk"}
```

```json
{"hayvanId": 1, "hizmetId": 1, "hekimId": 1, "tarihSaat": "2026-12-21T11:00"}
```

### 8.1 MCP Inspector araç listesi

### 8.2 uygun_saatler çağrısı

### 8.3 asi_takvimi çağrısı

### 8.4 randevu_olustur çağrısı

## 9. Sonuç

Proje ile tek bir veteriner kliniğindeki hizmet, hekim, evcil hayvan, aşı ve randevu işlemleri ortak bir sistem üzerinden yönetilebilmektedir. REST API ve MCP sunucusu sayesinde uygun saatler ve aşı bilgileri farklı istemcilerden alınabilir, MCP üzerinden de randevu oluşturulabilir.
