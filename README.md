# Ürün Sipariş Yönetim Otomasyonu

Windows Forms ile yazılmış ürün, stok ve sipariş yönetim uygulamasıdır. Yönetici kategori, marka, ürün, kullanıcı, müşteri ve sipariş kayıtlarını yönetir. Müşteri ürünleri inceler, bakiye yükler ve sipariş verir.

## Özellikler

- 3 katmanlı mimari: `Entities`, `DAL`, `BL`, `UrunSiparisYonetim`
- Entity Framework 6 ve SQL Server
- DevExpress grid ekranları
- Gemini API ile doğal dilde ürün arama ve açıklama özetleme
- Ürün görseli ekleme ve müşteri tarafında görüntüleme
- Kurulum paketi: `Setup1`

## Gereksinimler

- Windows
- Visual Studio 2022
- .NET Framework 4.8
- SQL Server Express
- DevExpress WinForms (liste ekranları için)
- Visual Studio Installer Projects eklentisi (setup derlemek için)

## Projeyi açma

Klasörü değil, solution dosyasını açın:

`UrunSiparisYonetim.sln`

Başlangıç projesi `UrunSiparisYonetim` olmalıdır. `dotnet run` bu proje için kullanılmaz. Visual Studio içinde **Start** ile çalıştırmalıdır.

## Veritabanı

`UrunSiparisYonetim/App.config` içindeki bağlantı cümlesini kendi SQL sunucunuza göre düzenleyin:

```xml
<add name="DatabaseContext"
     connectionString="data source=SUNUCU_ADI\SQLEXPRESS;initial catalog=UrunSiparisYonetim2;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework"
     providerName="System.Data.SqlClient" />
```

Veritabanı adı: `UrunSiparisYonetim2`

Tablolar: `Kategori`, `Marka`, `Urun`, `Kullanici`, `Musteri`, `Siparis`

## Giriş bilgileri

- Yönetici: kullanıcı adı `Admin`, şifre `123456`
- Müşteri: kayıtlı e-posta ile giriş yapılır. Müşteri girişinde şifre sorulmaz.

## Yapay zeka ayarı

`UrunSiparisYonetim/App.config` dosyasına kendi Gemini anahtarınızı yazın:

```xml
<appSettings>
  <add key="GeminiApiKey" value="BURAYA_ANAHTAR" />
</appSettings>
```

Anahtarı kaynak koda veya README içine yazmayın.

Yapay zeka şu ekranlarda kullanılır:

- Ürün Yönetimi: doğal dille ara, açıklamayı özetle
- Ürünleri Görüntüle: yapay zeka ile ara

## Ürün görselleri

Yönetici, Ürün Yönetimi ekranında **Görsel Seç** ile ürüne resim ekler. Dosyalar uygulamanın çalıştığı klasördeki `UrunResimleri` klasörüne kaydedilir. Veritabanında yalnızca `Urun.ResimYolu` tutulur.

Müşteri görseli Ürünleri Görüntüle detayında ve Sipariş Ver ekranında görür.

## Kurulum paketi

1. Visual Studio’da yapılandırmayı **Release** seçin.
2. **Build Solution** ile projeyi derleyin.
3. `Setup1` projesini derleyin.

Kurulum dosyaları:

- `Setup1\Release\setup.exe`
- `Setup1\Release\Setup1.msi`

Kurulumdan sonra program varsayılan olarak şuraya yüklenir:

`C:\Program Files (x86)\SILA\Setup1\UrunSiparisYonetim.exe`

`setup.exe` kurulum içindir. Programı açmak için kurulan `UrunSiparisYonetim.exe` kullanılır.

Kurulumun çalışması için hedef bilgisayarda .NET Framework 4.8, SQL Server Express ve `UrunSiparisYonetim2` veritabanı bulunmalıdır. Ürün görsellerinin görünmesi için `UrunResimleri` klasörünün de kurulum klasöründe olması gerekir.

## DevExpress uyarısı

Deneme lisansında program açılırken DevExpress bilgilendirme penceresi çıkabilir. Bu uyarı kapatılarak devam edilir. DevExpress kurulu olmayan bir bilgisayarda grid ekranları açılmayabilir.
