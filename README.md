# Sipariş Yönetim Sistemi

Bu proje, ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilmiş bir sipariş yönetim sistemidir.

## 🚀 Özellikler

### 👥 Müşteri Yönetimi
- ✅ Müşteri CRUD operasyonları (Ekleme, Düzenleme, Silme, Listeleme)
- ✅ Müşteri detay sayfası (sipariş geçmişi ile)
- ✅ Aktif/Pasif durum yönetimi

### 📍 Adres Yönetimi
- ✅ Müşteri adresleri CRUD operasyonları
- ✅ Fatura ve Teslimat adresi ayrımı
- ✅ Her müşteri için çoklu adres desteği
- ✅ Adres bazlı raporlama

### 🏷️ Ürün Yönetimi
- ✅ Ürün CRUD operasyonları (Ekleme, Düzenleme, Silme, Listeleme)
- ✅ Ürün detay sayfası (satış istatistikleri ile)
- ✅ Barkod benzersizlik kontrolü
- ✅ Fiyat ve KDV yönetimi
- ✅ Birim seçimi (Adet, Kg, Litre, Metre, Paket, Kutu)
- ✅ Sipariş geçmişi görüntüleme
- ✅ Satış istatistikleri (toplam satış, ciro, müşteri sayısı)

### 📦 Sipariş Yönetimi
- ✅ Sipariş CRUD operasyonları
- ✅ Dinamik sipariş formu (JavaScript ile)
- ✅ Müşteri seçimi ile otomatik adres yükleme
- ✅ Çoklu ürün kalemleri ekleme
- ✅ Otomatik fiyat ve KDV hesaplama
- ✅ Teslimat ve fatura adresi seçimi

### 📊 Gelişmiş Raporlama Sistemi
- ✅ Belirli ürünü alan müşteriler listesi
- ✅ Miktarı 1'den fazla olan siparişler
- ✅ Fatura ve teslimat adresi farklı müşteriler
- ✅ Müşteri adına göre sipariş arama
- ✅ Şehir bazlı sipariş istatistikleri
- ✅ Genel sistem istatistikleri
- ✅ En çok satan ürünler (Top 10)
- ✅ En iyi müşteriler (Top 10)

### 🔐 Güvenlik
- ✅ Session tabanlı authentication
- ✅ Giriş kontrolü (tüm sayfalar korumalı)
- ✅ Otomatik login yönlendirme

### 🎨 UI/UX
- ✅ Responsive tasarım (Bootstrap 5)
- ✅ Modern ve kullanıcı dostu arayüz
- ✅ Dinamik form işlemleri
- ✅ İstatistik kartları ve grafikler
- ✅ Renkli durum göstergeleri

## 🛠️ Teknolojiler

- **.NET 9.0**
- **ASP.NET Core MVC**
- **Entity Framework Core 9.0**
- **SQL Server LocalDB**
- **Bootstrap 5**
- **jQuery**

## 📋 Veritabanı Modelleri

### Customer (Müşteri)
- CustomerId (Primary Key)
- CustomerName
- Email
- Phone
- IsActive

### CustomerAddress (Müşteri Adresi)
- AddressId (Primary Key)
- CustomerId (Foreign Key)
- Country
- City
- Town
- Address
- PostalCode
- AddressType (Invoice/Delivery)
- IsActive

### Stock (Stok)
- StockId (Primary Key)
- StockName
- Barcode (Unique)
- Unit
- Price
- Tax
- IsActive

### Order (Sipariş)
- OrderId (Primary Key)
- CustomerId (Foreign Key)
- OrderNo
- OrderDate
- DeliveryAddressId (Foreign Key)
- InvoiceAddressId (Foreign Key)
- TotalPrice
- IsActive

### OrderDetail (Sipariş Detayı)
- OrderDetailId (Primary Key)
- OrderId (Foreign Key)
- StockId (Foreign Key)
- Amount
- UnitPrice
- Tax
- Total
- IsActive

## 🚀 Kurulum

### Gereksinimler
- .NET 9.0 SDK veya üzeri
- SQL Server LocalDB
- Visual Studio 2022 veya VS Code (opsiyonel)

### Adım Adım Kurulum

1. **Projeyi klonlayın**
   ```bash
   git clone <repository-url>
   cd OrderManagementSystem
   ```

2. **Bağımlılıkları yükleyin**
   ```bash
   dotnet restore
   ```

3. **Veritabanı migration'larını oluşturun (ilk kurulumda)**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef migrations add AddCustomerAddress
   ```

4. **Veritabanını oluşturun ve seed data'yı yükleyin**
   ```bash
   dotnet ef database update
   ```
   Bu komut:
   - OrderManagementDB veritabanını oluşturur
   - Tüm tabloları oluşturur
   - 20 müşteri, 40 adres, 20 ürün, 20 sipariş ekler

5. **Projeyi çalıştırın**
   ```bash
   cd OrderManagementSystem
   dotnet run
   ```

6. **Tarayıcıda açın**
   ```
   https://localhost:7000
   veya
   http://localhost:5000
   ```

7. **Giriş yapın**
   - Kullanıcı Adı: `admin`
   - Şifre: `123456`

### Hızlı Test
Kurulumdan sonra şu adımları takip edin:
1. ✅ Login sayfasına gidin ve giriş yapın
2. ✅ Ana sayfadan "Müşteriler"e tıklayın → Müşteri listesini görün
3. ✅ Bir müşteriye tıklayın → Detay sayfasını ve adreslerini görün
4. ✅ "Yeni Adres Ekle" butonuna tıklayın → Adres formu çalıştığını test edin
5. ✅ "Ürünler"e gidin → Ürün listesini görün
6. ✅ Bir ürüne tıklayın → Satış istatistiklerini ve sipariş geçmişini görün
7. ✅ "Siparişler"e gidin → Sipariş listesini görün
8. ✅ "Yeni Sipariş" butonuna tıklayın → Sipariş formu çalıştığını test edin
9. ✅ "Raporlar"a gidin → Tüm raporları test edin

## 🔐 Giriş Bilgileri

- **Kullanıcı Adı**: `admin`
- **Şifre**: `123456`

## 📊 Seed Data

Proje otomatik olarak aşağıdaki örnek verileri yükler:

- **20 Müşteri**: Müşteri 1 - Müşteri 20
- **40 Adres**: Her müşteri için 2 adres (Invoice ve Delivery)
- **20 Ürün**: Laptop, Mouse, Klavye, Monitör, vb.
- **20 Sipariş**: Her müşteri için 1 sipariş
- **60 Sipariş Detayı**: Her siparişte 3 kalem

## 🔗 API Endpoints

### Genel İstatistikler
```
GET /api/api/statistics
```

### Belirli Ürünü Alan Müşteriler
```
GET /api/api/customers-by-product/{stockId}
```

### Miktarı 1'den Fazla Siparişler
```
GET /api/api/orders-quantity-greater-than-one
```

### Müşteri Siparişleri
```
GET /api/api/customer-orders/{customerName}
```

### Şehir Bazlı Sipariş Sayısı
```
GET /api/api/orders-count-by-city/{cityName}
```

## 📁 Proje Yapısı

```
OrderManagementSystem/
├── Controllers/
│   ├── HomeController.cs           # Ana sayfa ve giriş/çıkış
│   ├── OrderController.cs          # Sipariş CRUD
│   ├── CustomerController.cs       # Müşteri CRUD
│   ├── CustomerAddressController.cs # Adres CRUD
│   ├── StockController.cs          # Ürün CRUD
│   ├── ReportsController.cs        # Raporlar ve sorgular
│   └── ApiController.cs            # REST API endpoints
├── Models/
│   ├── Customer.cs                 # Müşteri modeli
│   ├── CustomerAddress.cs          # Adres modeli
│   ├── Stock.cs                    # Ürün modeli
│   ├── Order.cs                    # Sipariş modeli
│   └── OrderDetail.cs              # Sipariş detay modeli
├── Data/
│   ├── AppDbContext.cs             # EF Core Context + Seed Data
│   └── AppDbContextFactory.cs      # Design-time factory
├── Views/
│   ├── Home/                       # Ana sayfa, Login
│   ├── Order/                      # Sipariş CRUD views
│   ├── Customer/                   # Müşteri CRUD views
│   ├── CustomerAddress/            # Adres CRUD views
│   ├── Stock/                      # Ürün CRUD views
│   ├── Reports/                    # Rapor views
│   └── Shared/                     # Layout ve partial views
├── Attributes/
│   └── RequireLoginAttribute.cs    # Authentication attribute
├── Services/
│   └── AuthenticationService.cs    # Session yönetimi
└── Migrations/                     # EF Core migrations
```

## 🎯 Detaylı Özellikler

### 📦 Sipariş Oluşturma
- Müşteri seçimi (dropdown)
- Müşteri seçimine göre dinamik adres yükleme
- Teslimat ve fatura adresi seçimi
- Dinamik ürün kalemleri ekleme/çıkarma
- Otomatik birim fiyat yükleme
- Otomatik KDV hesaplama
- Otomatik toplam tutar hesaplama
- Gerçek zamanlı fiyat güncellemeleri

### 👥 Müşteri Detay Sayfası
- Temel müşteri bilgileri
- Tüm adreslerin listesi (Fatura/Teslimat ayrımı ile)
- Her adres için Düzenle/Sil butonları
- Yeni adres ekleme butonu
- Sipariş geçmişi tablosu
- Müşterinin toplam sipariş sayısı
- Sipariş detaylarına hızlı erişim

### 📍 Adres Yönetimi
- Müşteriye özel adres ekleme
- Adres düzenleme (tüm alanlar)
- Adres silme (soft delete - IsActive)
- Adres tipi seçimi (Invoice/Delivery)
- Ülke, Şehir, İlçe, Posta Kodu bilgileri
- Detaylı adres bilgisi

### 🏷️ Ürün Detay Sayfası
- Temel ürün bilgileri (ad, barkod, birim, fiyat, KDV)
- **Satış İstatistikleri Kartları:**
  - Toplam satış adedi
  - Toplam ciro (TL)
  - Sipariş sayısı
  - Müşteri sayısı
- Sipariş geçmişi tablosu
- Siparişlere direkt erişim
- Barkod benzersizlik kontrolü
- KDV dahil/hariç fiyat gösterimi

### 📊 Raporlama Modülü
1. **Ürüne Göre Müşteriler**
   - Ürün seçimi
   - Müşteri listesi ve istatistikleri
   - Toplam sipariş sayısı
   - Toplam miktar ve harcama

2. **Toplu Siparişler**
   - Miktarı 1'den fazla siparişler
   - Ürün bazında miktar gösterimi
   - Toplam ciro hesaplama

3. **Farklı Adreslere Gönderim**
   - Fatura ve teslimat adresi farklı müşteriler
   - Yan yana adres karşılaştırması
   - Müşteri kartları ile görselleştirme

4. **Müşteri Bazlı Sipariş Arama**
   - Müşteri adına göre arama (kısmi eşleşme)
   - Tüm siparişlerin listesi
   - Sipariş detayları kartları
   - Toplam sipariş ve ciro bilgisi

5. **Şehir Bazlı Analiz**
   - Şehir seçimi veya tüm şehirleri listeleme
   - Teslimat ve fatura adresi bazlı filtreleme
   - İstatistik kartları (toplam sipariş, ciro)
   - Detaylı sipariş listesi

6. **Genel İstatistikler**
   - Toplam müşteri, sipariş, ürün sayıları
   - Toplam ciro
   - En çok satan ürünler (Top 10)
   - En iyi müşteriler (Top 10)
   - Görsel istatistik kartları

## 🔧 Geliştirme

### Yeni Migration Ekleme
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Veritabanını Sıfırlama
```bash
dotnet ef database drop
dotnet ef database update
```

## 📝 Notlar

### ✅ Tamamlanan Özellikler
- CustomerAddress modeli tam olarak entegre edilmiştir
- Her müşteri için çoklu Invoice ve Delivery adresleri tanımlanabilir
- Session tabanlı authentication sistemi (RequireLoginAttribute)
- Tüm sayfalar giriş kontrolü ile korunmaktadır
- API endpoints tam fonksiyonel implementasyonlardır
- Gelişmiş raporlama sistemi eklenmiştir
- Müşteri adres yönetimi CRUD operasyonları
- Ürün yönetimi CRUD operasyonları
- Ürün satış istatistikleri
- Barkod benzersizlik kontrolü
- Dinamik form işlemleri (JavaScript)
- JSON circular reference sorunları çözülmüştür
- Tip dönüşüm hataları düzeltilmiştir

### 🔒 Güvenlik Notları
- Production ortamında:
  - Güçlü şifre politikası uygulanmalıdır
  - HTTPS zorunlu olmalıdır
  - SQL Injection koruması vardır (EF Core parametrized queries)
  - XSS koruması için input validation eklenmelidir
  - Rate limiting eklenebilir

### 🎯 Kullanım Senaryoları
1. **Yeni Sipariş Oluşturma**
   - Giriş yap → Siparişler → Yeni Sipariş
   - Müşteri seç → Adresler otomatik yüklenir
   - Ürün ekle → Fiyatlar otomatik hesaplanır
   - Kaydet

2. **Müşteri Yönetimi**
   - Giriş yap → Müşteriler → Müşteri seç
   - Detay sayfasında tüm bilgiler görünür
   - Yeni adres ekle veya mevcut adresleri düzenle
   - Sipariş geçmişini görüntüle

3. **Ürün Yönetimi**
   - Giriş yap → Ürünler
   - Yeni ürün ekle veya mevcut ürünleri düzenle
   - Ürün detayında satış istatistiklerini gör
   - Sipariş geçmişini görüntüle

4. **Raporlama ve Analiz**
   - Giriş yap → Raporlar
   - İstediğin rapor türünü seç
   - Filtreleme parametrelerini gir
   - Detaylı sonuçları görüntüle

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Push edin (`git push origin feature/AmazingFeature`)
5. Pull Request açın

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

