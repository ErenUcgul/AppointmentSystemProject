# AppointmentSystemProject
Blazor WebAssembly + ASP.NET Core Minimal API ile geliştirilmiş randevu yönetim uygulaması.
Proje Amacı
Bu proje, kullanıcıların randevu talebi oluşturmasını, yöneticilerin bu talepleri onaylaması veya reddetmesini sağlayan tam özellikli bir randevu yönetim sistemidir.
--Temel Özellikler
-Kullanıcı Özellikleri:

5 farklı şubeden randevu talebi oluşturma
Tarih ve saat aralığı seçimi
Randevu listesini görüntüleme ve filtreleme
Durum takibi (Beklemede/Onaylandı/Reddedildi)
Randevu detaylarını görüntüleme

- Yönetici Özellikleri:

Bekleyen randevuları listeleme
Randevuları onaylama
Randevuları reddetme (zorunlu açıklama ile)
Detay modalında audit trail görüntüleme

- Teknik Özellikler:

Clean Architecture prensiplerine uygun katmanlı yapı
FluentValidation ile form doğrulama
Entity Framework Core ile veritabanı yönetimi
MudBlazor ile modern ve responsive UI
Audit Trail (değişiklik geçmişi) kayıt sistemi

Tercih Edilen Mimari: Clean Architecture
Proje, Clean Architecture (Temiz Mimari) prensiplerine göre katmanlara ayrılmıştır:
│        Presentation Layer               │
│  (Blazor WebAssembly + Minimal API)     │

│        Application Layer                │
│    (Business Logic, DTOs, Services)     │

│        Domain Layer                     │
│    (Entities, Enums, Business Rules)    │

│        Infrastructure Layer             │
│   (EF Core, Database, Repositories)     │


Katmanlar ve Sorumlulukları

Domain Layer (AppointmentSystem.Domain)

Core iş mantığı ve kuralları
Entity'ler: Appointment, Branch, AppointmentHistory
Enum'lar: AppointmentStatus
Bağımlılığı yok (Pure Business Logic)


Infrastructure Layer (AppointmentSystem.Infrastructure)

Veritabanı erişimi (EF Core)
Repository Pattern implementasyonu
DbContext ve Migration'lar
Bağımlılık: Domain Layer


Application Layer (AppointmentSystem.Application)

Use Case'ler ve servisler
DTO (Data Transfer Objects)
FluentValidation ile validasyon kuralları
Bağımlılık: Domain, Infrastructure


API Layer (AppointmentSystem.Api)

Minimal API endpoints
HTTP isteklerini karşılama
CORS yapılandırması
Bağımlılık: Application Layer


Web Layer (AppointmentSystem.Web)

Blazor WebAssembly UI
MudBlazor komponentleri
Client-side logic
Bağımlılık: Application Layer (DTO'lar için)

Teknolojiler

<img width="692" height="374" alt="image" src="https://github.com/user-attachments/assets/b1199131-3006-4294-9f84-9e8c662f10dd" />

 Kurulum Adımları
Önkoşullar

.NET 8 SDK
Docker Desktop (PostgreSQL için)
Visual Studio Code (Önerilen)
C# Dev Kit Extension

1. Projeyi İndir
bashgit clone <repository-url>
cd AppointmentSystem
2. NuGet Paketlerini Yükle
bashdotnet restore
3. PostgreSQL'i Başlat
Docker ile (Önerilen):
bashdocker run --name postgres-appointment \
  -e POSTGRES_PASSWORD=admin123 \
  -e POSTGRES_DB=AppointmentDB \
  -p 5432:5432 \
  -d postgres:15
Veya Lokal PostgreSQL:

pgAdmin'de AppointmentDB adında database oluşturun
src/AppointmentSystem.Api/appsettings.json içinde connection string'i güncelleyin

4. Database Migration'ı Çalıştır
bashcd src/AppointmentSystem.Api
dotnet ef database update
cd ../..
Not: Eğer dotnet ef komutu çalışmazsa:
bashdotnet tool install --global dotnet-ef
5. Uygulamayı Çalıştır
Terminal 1 - API:
bashcd src/AppointmentSystem.Api
dotnet run
API çalışacak: http://localhost:5035
Swagger UI: http://localhost:5035/swagger/index.html
Terminal 2 - Web (Yeni terminal):
bashcd src/AppointmentSystem.Web
dotnet run
Web çalışacak: (http://localhost:5274/)
Veya VS Code Debug ile:

F5 tuşuna basın
" API + Web (Full Stack)" seçeneğini seçin

Login Bilgileri
Not: Şu anda authentication sistemi basitleştirilmiştir. Gerçek kullanıcı adı/şifre sistemi yoktur. Ancak sistem iki farklı kullanıcı rolünü simüle eder:
Simüle Edilen Kullanıcılar
RolKullanıcı AdıAçıklamaKullanıcıuser1Randevu oluşturabilir, kendi randevularını görüntülerAdminadminTüm randevuları görür, onaylar/reddeder
Kullanım:

Randevu oluştururken sistem otomatik olarak user1 kullanıcısı adına kayıt atar
Admin panelinde yapılan işlemler admin kullanıcısı adına kaydedilir

Production için: JWT Authentication veya ASP.NET Core Identity eklenmeli.

 Seed Verisi Oluşturma
Otomatik Seed 
Proje ilk çalıştırıldığında otomatik olarak şu veriler oluşturulur:
Şubeler (5 adet)

Kadıköy Şubesi - Kadıköy, İstanbul
Beşiktaş Şubesi - Beşiktaş, İstanbul
Şişli Şubesi - Şişli, İstanbul
Üsküdar Şubesi - Üsküdar, İstanbul
Bakırköy Şubesi - Bakırköy, İstanbul

Test Randevuları (3 adet)

Genel Kontrol - Kadıköy Şubesi - Status: Pending
Diş Muayenesi - Beşiktaş Şubesi - Status: Approved
Göz Kontrolü - Şişli Şubesi - Status: Pending

Manuel Seed Verisi Ekleme
Daha fazla test verisi eklemek için:
bash# API çalışırken Swagger'dan POST /api/appointments endpoint'ini kullanın
# Veya Web arayüzünden "Yeni Randevu" formu ile ekleyin
Database'i Sıfırlama
bashcd src/AppointmentSystem.Api
dotnet ef database drop --force
dotnet ef database update
Bu komut database'i siler ve seed verilerle yeniden oluşturur.

Kurallar:

Sadece Pending durumundaki randevular onaylanabilir/reddedilebilir
Red işleminde açıklama zorunludur
Her durum değişikliği audit trail tablosuna kaydedilir

API Endpoints
Appointments
MethodEndpointAçıklamaYetkiGET/api/appointmentsRandevu listesi (filtreleme, sayfalama)TümüGET/api/appointments/{id}Randevu detayı + audit trailTümüPOST/api/appointmentsYeni randevu oluşturUserPOST/api/appointments/{id}/approveRandevuyu onaylaAdminPOST/api/appointments/{id}/rejectRandevuyu reddetAdmin
Branches
MethodEndpointAçıklamaGET/api/branchesAktif şube listesi
API Dokümantasyonu: http://localhost:5000/swagger

 Test Senaryoları
1. Randevu Oluşturma Testi

Web arayüzünde "Yeni Randevu" butonuna tıklayın
Formu doldurun (şube, tarih, saat)
"Randevu Talebi Gönder" butonuna basın
 Başarı mesajı görmeli ve "Randevularım" sayfasına yönlendirilmelisiniz

2. Filtreleme Testi

"Randevularım" sayfasına gidin
Durum filtresinden "Beklemede" seçin
"Filtrele" butonuna basın
 Sadece beklemedeki randevuları görmelisiniz

3. Admin Onay Testi

"Yönetici Paneli"ne gidin
Bekleyen bir randevunun "Onayla" butonuna tıklayın
Onay dialogunda "Evet" deyin
 Randevu listeden kalkmalı, "Randevularım"da "Onaylandı" olarak görünmeli

4. Admin Red Testi

"Yönetici Paneli"nde "Reddet" butonuna tıklayın
Red nedeni yazın (zorunlu)
"Reddet" butonuna basın
 Randevu reddedilmeli, detayda red nedeni görünmeli

5. Detay Modal Testi

Herhangi bir randevunun "Detay" butonuna tıklayın
 Modal açılmalı, tüm bilgiler görünmeli
 Onaylanmış/Reddedilmiş randevularda audit trail görünmeli

6. Validation Testi

Yeni randevu formunda:

Bitiş saatini başlangıçtan önce seçin →  Hata mesajı
Geçmiş tarih seçin →  Hata mesajı
Şube seçmeyin → Hata mesajı

 Bonus Özellikler (Eklenenler)

 FluentValidation: Form ve iş mantığı validasyonu
 Global Hata Yönetimi: Try-catch blokları ve kullanıcı dostu mesajlar
 Audit Trail: Tüm durum değişiklikleri kayıt altında
 Detay Modal: Randevu detaylarını popup ile görüntüleme
 MudBlazor UI: Modern ve responsive tasarım
 Toast Bildirimleri: Başarı/hata mesajları
 Sayfalama: Performanslı liste görüntüleme
 Filtreleme ve Arama: Kullanıcı dostu veri keşfi

Ekran Görüntüleri
1. Ana Sayfa
 <img width="1915" height="921" alt="image" src="https://github.com/user-attachments/assets/3d9662c6-a35a-4417-86d9-2a495eccc72b" />

 2. Randevu Listesi
Filtreleme, arama ve sayfalama özellikleri

<img width="1899" height="927" alt="image" src="https://github.com/user-attachments/assets/8b5c5f6d-1279-47a8-9221-53d01739ed38" />

3. Yönetici Paneli
Bekleyen randevuların onay/red ekranı

<img width="1889" height="923" alt="image" src="https://github.com/user-attachments/assets/190da82f-8e4f-4030-8fec-5e9639cd9984" />

4. Detay Modal
Randevu detayları ve audit trail (değişiklik geçmişi)

Eren Üçgül

<img width="1901" height="913" alt="image" src="https://github.com/user-attachments/assets/e194deae-236d-4f63-88ca-f5f45c7d23a7" />


