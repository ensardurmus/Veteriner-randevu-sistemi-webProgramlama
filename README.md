# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| | |
|---|---|
| **Öğrenci No** | G231210064 |
| **Ad Soyad** | Muhammet Ensar DURMUŞ |
| **Ders Grubu** | 2.Öğretim A |
| **GitHub** | https://github.com/ensardurmus/Veteriner-randevu-sistemi-webProgramlama , ensardurmus|

> Sakarya Üniversitesi, Web Programlama 2026-2027 Güz dönemi proje ödevi

---

## İçindekiler
1. [Proje Hakkında](#proje-hakkında)
2. [Özellikler](#özellikler)
3. [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
4. [Mimari](#mimari)
5. [Veritabanı Modeli (ER Diyagramı)](#veritabanı-modeli-er-diyagramı)
6. [Ekran Görüntüleri](#ekran-görüntüleri)
7. [REST API](#rest-api)
8. [MCP Sunucusu (Yapay Zekâ Entegrasyonu)](#mcp-sunucusu-yapay-zekâ-entegrasyonu)
9. [Güvenlik ve Yetkilendirme](#güvenlik-ve-yetkilendirme)
10. [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)

---

## Proje Hakkında
Bu proje, ASP.NET Core MVC ile geliştirilmiş bir **veteriner kliniği randevu ve hasta takip sistemidir**. Sistem birden fazla kliniği, kliniklerin sunduğu hizmetleri, veteriner hekimlerin uzmanlık alanlarını ve çalışma saatlerini, evcil hayvanların aşı geçmişini ve hayvan sahiplerinin randevularını yönetir.

Hayvan sahipleri sisteme üye olup evcil hayvanlarını kaydeder, seçtikleri hizmet ve tarih için sistemin hesapladığı **uygun saatlerden** randevu alır. Randevular "Bekliyor" durumunda oluşur, **ilgili veteriner veya admin** tarafından onaylanır ya da reddedilir. Veteriner, tamamlanan randevuya muayene notu girer.

Uygulama ayrıca bir **MCP (Model Context Protocol) sunucusu** içerir. Böylece hayvan sahibi bir yapay zekâ asistanına *"Carlos'un bir sonraki aşısı ne zaman?"* diye sorduğunda asistan cevabı doğrudan bu uygulamadan alır, hatta kullanıcı adına randevu oluşturabilir.

---

## Özellikler

### Admin
- Klinik, hizmet ve veteriner yönetimi (tam CRUD)
- Veteriner eklerken giriş hesabının ve verdiği hizmetlerin birlikte oluşturulması
- Veterinerlerin haftalık çalışma saatlerinin (müsaitlik) tanımlanması
- Tüm randevuları görüntüleme, duruma göre filtreleme, onaylama, reddetme ve silme
- Hizmet bazında randevu sayısı ve ciro raporu (REST API)

### Veteriner
- Yalnızca kendi randevularını görüntüleme ve filtreleme
- Bekleyen randevuları onaylama veya reddetme
- Onaylanmış ve saati gelmiş randevuya muayene notu girme (randevu "Tamamlandı" olur)
- Randevusu olan hayvana aşı kaydı ekleme (bu kayıt "Veteriner" olarak işaretlenir, sahibi değiştiremez)

### Üye (Hayvan Sahibi)
- Kayıt olma ve giriş yapma
- Birden fazla evcil hayvan kaydı (tür, ırk, doğum tarihi, kilo)
- Aşı kayıtları (aşı adı, yapıldığı tarih, sonraki doz) ve yaklaşan/geciken aşı uyarıları
- Hizmet ve tarihe göre uygun saatleri görüp randevu alma
- Kendi randevularını görüntüleme, bekleyen randevuyu iptal etme
- Yapay zekâ asistanını hesaba bağlamak için kişisel MCP anahtarı oluşturma

---

## Kullanılan Teknolojiler
| Alan | Teknoloji |
|---|---|
| Çatı | ASP.NET Core MVC (.NET 10), C# |
| Veritabanı | PostgreSQL |
| ORM | Entity Framework Core (Code First, Migration), LINQ, Npgsql |
| Kimlik | ASP.NET Core Identity (rol bazlı yetkilendirme) |
| API | ASP.NET Core Web API, DTO'lar, Swagger (Swashbuckle) |
| Yapay zekâ | ModelContextProtocol.AspNetCore (MCP C# SDK) |
| Ön yüz | Razor, Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery, jQuery Validation |

---

## Mimari
İş kuralları (randevu çakışması, müsaitlik kontrolü, sahiplik kontrolü, aşı takvimi) **tek bir yerde, servis katmanında** yazılmıştır. MVC sayfaları, REST API ve MCP araçları aynı servisleri çağırır.

```mermaid
flowchart LR
    MVC["MVC Controller'ları<br/>(Razor sayfaları)"] --> S
    API["REST API<br/>Controller'ları"] --> S
    MCP["MCP Araçları"] --> S
    S["Servis Katmanı<br/>RandevuService<br/>EvcilHayvanService"] --> DB[("PostgreSQL<br/>EF Core")]
```

| Klasör | İçerik |
|---|---|
| `Models` | Entity sınıfları ve `RandevuDurumu` enum'u |
| `Data` | `ApplicationDbContext`, `SeedData` (roller ve admin kullanıcısı) |
| `Services` | `RandevuService`, `EvcilHayvanService` (iş kuralları) |
| `Controllers` | Üye, veteriner ve hesap sayfaları |
| `Controllers/Api` | REST API uçları |
| `Areas/Admin` | Admin paneli (controller ve view'lar) |
| `DTOs` | API'nin döndürdüğü veri şekilleri |
| `ViewModels` | Formlara özel modeller |
| `Mcp` | MCP araçları ve MCP anahtarıyla kimlik doğrulama |

---

## Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    ASPNETUSERS ||--o{ EVCILHAYVAN : "sahibidir"
    ASPNETUSERS |o--o| VETERINER : "giriş hesabı"
    KLINIK ||--o{ HIZMET : "sunar"
    KLINIK ||--o{ VETERINER : "çalıştırır"
    VETERINER ||--o{ VETERINERHIZMET : "verir"
    HIZMET ||--o{ VETERINERHIZMET : "verilir"
    VETERINER ||--o{ MUSAITLIK : "çalışma saatleri"
    EVCILHAYVAN ||--o{ ASIKAYDI : "aşı geçmişi"
    VETERINER |o--o{ ASIKAYDI : "kaydeder"
    EVCILHAYVAN ||--o{ RANDEVU : "alır"
    HIZMET ||--o{ RANDEVU : "için"
    VETERINER ||--o{ RANDEVU : "yürütür"

    ASPNETUSERS {
        string Id PK
        string Email
        string AdSoyad
        string TelefonNo
        string McpAnahtarHash
    }
    KLINIK {
        int KlinikId PK
        string KlinikAdi
        string Adres
        string Telefon
        TimeOnly AcilisSaati
        TimeOnly KapanisSaati
    }
    HIZMET {
        int HizmetId PK
        string HizmetAdi
        int SureDakika
        decimal Ucret
        int KlinikId FK
    }
    VETERINER {
        int VeterinerId PK
        string VeterinerAdi
        string UzmanlikAlani
        int KlinikId FK
        string UserId FK
    }
    VETERINERHIZMET {
        int VeterinerHizmetId PK
        int VeterinerId FK
        int HizmetId FK
    }
    MUSAITLIK {
        int MusaitlikId PK
        int VeterinerId FK
        DayOfWeek Gun
        TimeOnly BaslangicSaati
        TimeOnly BitisSaati
    }
    EVCILHAYVAN {
        int HayvanId PK
        string HayvanAdi
        string HayvanTuru
        string HayvanIrki
        DateOnly DogumTarihi
        float Kilo
        string FotoYolu
        string SahipId FK
    }
    ASIKAYDI {
        int AsiKaydiId PK
        int EvcilHayvanId FK
        string AsiAdi
        DateOnly YapildigiTarih
        DateOnly SonrakiDozTarihi
        int VeterinerId FK
    }
    RANDEVU {
        int RandevuId PK
        int EvcilHayvanId FK
        int HizmetId FK
        int VeterinerId FK
        DateOnly Tarih
        TimeOnly BaslangicSaati
        int SureDakika
        decimal Ucret
        RandevuDurumu Durum
        string MuayeneNotu
        DateTime OlusturmaTarihi
    }
```

### Tablolar ve önemli tasarım kararları
| Tablo | Açıklama |
|---|---|
| **AspNetUsers** | Identity kullanıcıları. Üye, veteriner ve admin hesapları burada. Roller `AspNetRoles` ve `AspNetUserRoles` tablolarında. |
| **Klinik** | Kliniğin adı, adresi, telefonu ve çalışma saatleri. |
| **Hizmet** | Kliniğe ait hizmet, süresi (dakika) ve ücreti. |
| **Veteriner** | Hekimin adı, uzmanlık alanı, bağlı olduğu klinik ve giriş hesabı (`UserId`). |
| **VeterinerHizmet** | Veteriner ile hizmet arasındaki **çoktan çoğa** ilişkinin ara tablosu. |
| **Musaitlik** | Veterinerin haftanın hangi günü hangi saatler arasında çalıştığı. |
| **EvcilHayvan** | Hayvanın bilgileri ve sahibi (`SahipId`). |
| **AsiKaydi** | Aşı kayıtları. `VeterinerId` doluysa kaydı veteriner girmiştir. |
| **Randevu** | Randevu ve durumu (`Bekliyor`, `Onaylandı`, `Reddedildi`, `Tamamlandı`). |

- **Randevuda süre ve ücret ayrıca saklanır.** Randevu oluşturulurken hizmetten kopyalanır, hizmetin ücreti sonradan değişse bile geçmiş randevuların bilgisi bozulmaz.
- **Silme davranışı (`Restrict`):** Randevusu olan hayvan, hizmet veya veteriner silinemez. Aşı kaydı girmiş veteriner silinemez. Böylece geçmiş kayıtlar korunur.
- **Para alanları `decimal(10,2)`** olarak tutulur, ciro toplamlarında yuvarlama hatası olmaz.
- **Tarih ve saatler `DateOnly` ve `TimeOnly`** olarak tutulur, PostgreSQL'de `date` ve `time` sütunlarına karşılık gelir.

---

## Ekran Görüntüleri

### Ana sayfa
![Ana sayfa](docs/images/anasayfa.png)

### Admin paneli
![Admin paneli](docs/images/admin-paneli.png)

### Veteriner ekleme (giriş hesabı ve hizmet seçimiyle)
![Veteriner ekleme](docs/images/admin-veteriner-ekle.png)

### Üye: hayvan detayı ve aşı kayıtları
Sonraki dozu 30 gün içinde olan aşılar "Yaklaşıyor", tarihi geçmiş olanlar "Gecikti" olarak işaretlenir. Veterinerin girdiği kayıtlar sahibi tarafından değiştirilemez.

![Hayvan detayı](docs/images/uye-hayvan-detay.png)

### Üye: randevu alma
Sistem, seçilen hizmetin süresini, veterinerin çalışma saatlerini ve mevcut randevuları dikkate alarak yalnızca uygun saatleri gösterir.

![Randevu alma](docs/images/uye-randevu-al.png)

### Üye: randevularım
![Randevularım](docs/images/uye-randevularim.png)

### Veteriner paneli
![Veteriner paneli](docs/images/veteriner-paneli.png)

---

## REST API
Geliştirme ortamında tüm uçlar Swagger arayüzünden denenebilir: `https://localhost:7288/swagger`

### Uçlar
| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/veterinerler?klinikId=&uzmanlik=` | Veterinerleri listeler, kliniğe ve uzmanlığa göre filtreler | Herkes |
| GET | `/api/veterinerler/{id}` | Tek veteriner | Herkes |
| GET | `/api/uygun-saatler?hizmetId=&tarih=` | Belirli tarihte, seçilen hizmet için uygun hekimler ve saatler | Herkes |
| GET | `/api/hayvanlar` | Kullanıcının hayvanları | Üye |
| GET | `/api/hayvanlar/{id}/asilar` | Hayvanın aşı geçmişi ve yaklaşan aşıları | Üye (sadece kendi hayvanı) |
| GET | `/api/randevular?durum=` | Kullanıcının randevuları, duruma göre filtre | Üye |
| GET | `/api/randevular/{id}` | Tek randevu | Üye (sadece kendi randevusu) |
| POST | `/api/randevular` | Randevu oluşturur | Üye |
| GET | `/api/raporlar/hizmet-ciro?baslangic=&bitis=` | Hizmet türüne göre randevu sayısı ve ciro | Admin |

### Tasarım
- API entity yerine **DTO** döndürür (`DTOs/ApiDtolari.cs`). Böylece sahibin e-posta ve telefonu gibi gereksiz alanlar dışarı açılmaz, ilişkilerden kaynaklanan döngüsel JSON sorunları oluşmaz.
- Filtreleme ve raporlama **LINQ** ile veritabanında yapılır. Ciro raporu `GroupBy`, koşullu `Count` ve `Sum` kullanır. Ciro yalnızca "Tamamlandı" durumundaki randevulardan hesaplanır.
- Durum kodları: **200** (başarılı), **201** (oluşturuldu, `Location` başlığıyla), **400** (eksik/hatalı parametre, geçmiş tarih, çakışma), **401** (giriş yapılmamış), **403** (rol yetkisiz), **404** (bulunamadı veya başka kullanıcıya ait).

### Örnek istek ve cevap: randevu oluşturma

**İstek**
```http
POST /api/randevular
Content-Type: application/json

{
  "hayvanId": 1,
  "hizmetId": 1,
  "veterinerId": 2,
  "tarih": "2026-12-18",
  "saat": "15:00:00"
}
```

**Cevap: 201 Created**
```http
Location: https://localhost:7288/api/randevular/5
```
```json
{
  "randevuId": 5,
  "hayvan": "Carlos",
  "hizmet": "hizmet1",
  "veteriner": "Dilara Kaplan",
  "tarih": "2026-12-18",
  "saat": "15:00",
  "sureDakika": 45,
  "ucret": 987.18,
  "durum": "Bekliyor"
}
```
![POST 201](docs/images/api-randevu-201.png)

**Aynı veterinerin dolu saatine istek: 400 Bad Request**
```json
{
  "mesaj": "Dilara Kaplan'in 11:00-11:45 arasında başka bir randevusu var."
}
```
![POST 400](docs/images/api-randevu-400.png)

### Diğer örnekler

**Veterinerleri uzmanlık alanına göre filtreleme (LINQ)**

![Veterinerler](docs/images/api-veterinerler.png)

**Belirli tarihte, seçilen hizmet için uygun hekimler ve saatler**

![Uygun saatler](docs/images/api-uygun-saatler.png)

**Aşı geçmişi ve yaklaşan aşılar**

![Aşı takvimi](docs/images/api-asi-takvimi.png)

**Hizmet türüne göre randevu sayısı ve ciro raporu**

![Ciro raporu](docs/images/api-ciro-raporu.png)

---

## MCP Sunucusu (Yapay Zekâ Entegrasyonu)
Uygulama, `/mcp` adresinde **Streamable HTTP** üzerinden çalışan bir MCP sunucusu içerir. Bir yapay zekâ asistanı ya da MCP istemcisi bu adrese bağlanarak aşağıdaki araçları çağırabilir. Araçlar **MCP Inspector** ile test edilmiştir.

### Araçlar
| Araç | Parametreler | Açıklama | Tür |
|---|---|---|---|
| `hizmetleri_listele` | - | Hizmetleri Id, klinik, süre ve ücretleriyle listeler | Okuma |
| `hayvanlarim` | - | Kullanıcının evcil hayvanlarını listeler | Okuma |
| `uygun_saatler` | `hizmetId`, `tarih` | O gün boş olan hekimleri ve saatleri listeler | Okuma |
| `asi_takvimi` | `hayvanAdi` | Hayvanın geçmiş ve yaklaşan aşılarını döner | Okuma |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `tarih`, `saat` | "Bekliyor" durumunda randevu oluşturur, çakışma varsa nedenini açıklar | **Yazma** |

Araçlar hiçbir iş kuralını kendisi yazmaz. `uygun_saatler` ve `randevu_olustur` MVC sayfaları ve REST API ile **aynı** `RandevuService` metotlarını, `asi_takvimi` aynı `EvcilHayvanService` metodunu çağırır. Bu yüzden çakışma mesajı web sitesinde, API'de ve MCP'de birebir aynıdır.

### Yetkilendirme
1. Üye, sitede **Yapay Zekâ Asistanı** sayfasından kişisel bir anahtar oluşturur. Anahtar yalnızca bir kez gösterilir.
2. Veritabanında anahtarın kendisi değil, **SHA-256 özeti** saklanır.
3. İstemci her istekte `Authorization: Bearer <anahtar>` başlığını gönderir.
4. Özel kimlik doğrulama şeması (`McpAnahtarKimlikDogrulama`) anahtarı doğrular ve isteği o kullanıcı adına çalıştırır.
5. Anahtarsız veya geçersiz anahtarla yapılan istekler **401** ile reddedilir. Araçlar yalnızca anahtar sahibinin verisini döndürür.

### MCP Inspector ile bağlanma
1. Uygulama çalışırken sitede **Üye** hesabıyla giriş yapıp **Yapay Zekâ Asistanı** sayfasından anahtar oluşturun.
2. MCP Inspector'ı başlatın (Node.js gerekir):
   ```
   npx @modelcontextprotocol/inspector
   ```
   > Yerel geliştirme sertifikası Node.js tarafından tanınmazsa PowerShell'de komutun başına `$env:NODE_TLS_REJECT_UNAUTHORIZED="0";` eklenebilir. Bu ayar yalnızca yerel test içindir.
3. Inspector'da yeni bir sunucu ekleyin:
   - **Transport:** Streamable HTTP
   - **URL:** `https://localhost:7288/mcp`
   - **Settings → Custom Headers:** `Authorization` = `Bearer <anahtarınız>`
4. Sunucuya bağlanın, **Tools** sekmesinde beş araç listelenir.

### MCP istemcisinden çağrılma (MCP Inspector)

**Araç listesi ve `asi_takvimi`**

![MCP aşı takvimi](docs/images/mcp-asi-takvimi.png)

**`uygun_saatler`**

![MCP uygun saatler](docs/images/mcp-uygun-saatler.png)

**`randevu_olustur`: başarılı**

![MCP randevu oluştur](docs/images/mcp-randevu-olustur.png)

**`randevu_olustur`: dolu saat, nedeniyle birlikte reddediliyor**

![MCP çakışma](docs/images/mcp-cakisma.png)

**Anahtarsız bağlantı denemesi: 401**

![MCP 401](docs/images/mcp-anahtarsiz-401.png)

---

## Güvenlik ve Yetkilendirme
- **Üç rol:** Admin, Veteriner, Üye. Kayıt sayfasından gelen herkes otomatik olarak Üye olur. Veteriner hesaplarını yalnızca admin oluşturur.
- **Controller seviyesinde koruma:** `[Authorize(Roles = "...")]` ile her bölüm yalnızca ilgili role açıktır.
- **Id değiştirerek erişim engeli:** Üyeye ait her sorgu servis katmanında `SahipId == girişYapanKullanıcı` şartıyla çalışır. Adres çubuğunda başka bir hayvanın veya randevunun Id'si yazılırsa **404** döner. Veteriner yalnızca kendi randevularına erişebilir.
- **Aşı kayıtları:** Veterinerin girdiği kayıt, sahibi tarafından düzenlenemez veya silinemez. Bu kural görünümde (düğmeler gizli), controller'da (sayfa açılmaz) ve serviste (işlem reddedilir) olmak üzere üç katmanda uygulanır.
- **Doğrulama:** Data annotation'lar ve `IValidatableObject` ile sunucu tarafında, jQuery Validation ile istemci tarafında yapılır.
- **CSRF koruması:** Tüm POST formlarında `[ValidateAntiForgeryToken]`.
- **Gizli bilgiler:** Veritabanı bağlantı dizesi depoda değil, **User Secrets** içinde tutulur.

---

## Kurulum ve Çalıştırma

### Gereksinimler
- .NET 10 SDK
- PostgreSQL
- Visual Studio 2026 

### Adımlar
1. Depoyu klonlayın.
2. Projeye sağ tıklayıp **Manage User Secrets** ile bağlantı dizesini ekleyin:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=veteriner;Username=postgres;Password=PAROLANIZ"
     }
   }
   ```
3. Package Manager Console'da veritabanını oluşturun:
   ```
   Update-Database
   ```
4. Uygulamayı çalıştırın. İlk açılışta roller ve admin kullanıcısı otomatik oluşturulur.

### Varsayılan admin hesabı
| E-posta | Şifre |
|---|---|
| `g231210064@sakarya.edu.tr` | `sau` |
