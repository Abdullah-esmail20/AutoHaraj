# 🚗 AutoHaraj — Araç İlan Pazaryeri

> Otomobil, motosiklet ve bisiklet alım-satım platformu  
> .NET MAUI + ASP.NET Core Minimal API + EF Core + SQL Server + JWT

[![.NET](https://img.shields.io/badge/.NET-9.0-blueviolet)]()
[![C#](https://img.shields.io/badge/C%23-13-blue)]()
[![License](https://img.shields.io/badge/License-Academic-yellow)]()

---

## 📋 Proje Hakkında

**AutoHaraj**, ikinci el araç alım-satım sürecini dijital ortama taşıyan kapsamlı bir pazaryeri uygulamasıdır. Üç ana kategoride (Otomobil, Motosiklet, Bisiklet) ilan oluşturma, filtreleme, detay görüntüleme ve iletişim kurma özellikleri sunar.

Proje, **Isparta Uygulamalı Bilimler Üniversitesi** Bilgisayar Mühendisliği Bölümü **Programlama-II** dersi kapsamında geliştirilmiştir.

---

## 🛠️ Kullanılan Teknolojiler

### Backend
- ASP.NET Core 9.0 (Minimal API)
- Entity Framework Core (Code-First)
- MS SQL Server LocalDB
- JWT (JSON Web Token) — HMAC SHA-256
- PBKDF2 password hashing (100,000 iterations)
- Swagger / OpenAPI 3.0

### Frontend
- .NET MAUI (Multi-platform App UI)
- XAML
- Shell Navigation
- CollectionView, Picker, DatePicker, SearchBar

### Mimari
- Layered Architecture (Domain / Data / Services / Endpoints / DTOs)
- Dependency Injection
- Interface-based design (DIP)

---

## ✨ Özellikler

### 🔐 Güvenlik
- JWT tabanlı kimlik doğrulama (12 saat geçerli token)
- PBKDF2 ile parola özetleme (one-way hashing)
- Ownership-based authorization
- 404 Not Found yerine 403 Forbidden ile information disclosure prevention

### 📋 İlan Yönetimi
- Tam CRUD desteği (Create, Read, Update, Delete)
- Satıldı işaretleme (PATCH)
- Gelişmiş filtreleme (10+ parametre)
- Kategori-Marka bağımlı seçim (Cascading Picker)
- Cihazdan görsel yükleme (Base64)

### 🎨 Kullanıcı Arayüzü
- 2 sütunlu responsive layout
- Liste / Izgara görünüm değiştirici
- Pull-to-refresh
- ActivityIndicator ile yükleme animasyonları
- Boş durum (Empty View) yönetimi

### 💰 Otomatik Fiyat Hesaplama
- KDV (%20) ayrıştırma
- ÖTV (%10, sadece otomobil) hesaplaması
- İlan ücreti (250 ₺)
- Satıcı/alıcı net tutarları

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- Visual Studio 2022 (17.8+)
- .NET 9.0 SDK
- MS SQL Server LocalDB
- .NET MAUI workload (`dotnet workload install maui`)

### Adımlar

**1. Repository'yi klonlayın:**
```bash
git clone https://github.com/KULLANICI-ADIN/AutoHaraj.git
cd AutoHaraj
```

**2. Veritabanını oluşturun:**
```bash
cd AutoHaraj.Api
dotnet ef database update
```

**3. Backend'i çalıştırın:**
```bash
dotnet run --project AutoHaraj.Api
```
Backend `https://localhost:7182` adresinde çalışacaktır.

**4. MAUI uygulamasını başlatın:**
- Visual Studio'da `AutoHaraj.App` projesini Startup olarak seçin
- Hedef olarak Windows Machine seçin → F5

---

## 🧪 Test Bilgileri

### Varsayılan Admin Hesabı
| Alan | Değer |
|---|---|
| Kullanıcı Adı | `admin` |
| Parola | `Admin123!` |
| Rol | `Admin` |

### Swagger UI
Backend çalışırken: [https://localhost:7182/swagger](https://localhost:7182/swagger)

---

## 📁 Proje Yapısı

```
AutoHaraj/
├── AutoHaraj.Api/              # Backend (ASP.NET Core)
│   ├── Domain/                 # Entity sınıfları
│   ├── Data/                   # AppDbContext + DbSeeder
│   ├── DTOs/                   # Veri transfer nesneleri
│   ├── Services/               # İş mantığı
│   ├── Endpoints/              # API endpoint tanımları
│   └── Migrations/             # EF Core migrations
│
└── AutoHaraj.App/              # Frontend (.NET MAUI)
    ├── Pages/                  # XAML sayfalar
    ├── Services/               # ApiClient, AuthState
    ├── Models/                 # İstemci tarafı modeller
    ├── Converters/             # XAML value converter'lar
    └── Resources/              # Stiller, renkler, fontlar
```

---

## 📊 API Endpoint'leri

API toplam **13 endpoint** sunar, 5 mantıksal gruba ayrılmıştır:

| Grup | Endpoint Sayısı | Örnek |
|---|---|---|
| Authentication | 4 | `POST /api/auth/login` |
| Listings | 6 | `GET /api/listings` |
| Categories | 2 | `GET /api/categories` |
| Brands | 1 | `GET /api/brands` |
| Root | 1 | `GET /` |

Detaylı dokümantasyon için Swagger UI'a bakınız.

---

## 🎯 Karşılanan Ders Gereksinimleri

Proje, Programlama-II dersinin **26 zorunlu gereksinimini** eksiksiz karşılar:

- ✅ .NET MAUI ile çapraz platform uygulama
- ✅ ASP.NET Core Minimal API
- ✅ EF Core Code-First + Migrations
- ✅ MS SQL Server entegrasyonu
- ✅ JWT tabanlı Login / Logout / ChangePassword
- ✅ Tam CRUD (4+ veri işlemi)
- ✅ Filtreli listeleme
- ✅ Audit bilgileri (CreatedAt, UpdatedAt, ByUser)
- ✅ CollectionView, Picker, DatePicker, CheckBox
- ✅ Ekstra kontroller (SearchBar, RefreshView, Editor)
- ✅ Service Interface + Concrete Class
- ✅ OOP prensiplerinin tam uygulanması
- ✅ Validation (client + server)
- ✅ LINQ aktif kullanımı
- ✅ C# Naming Conventions

---

## 👨‍💻 Geliştirici

**[Adınız Soyadınız]**  
Bilgisayar Mühendisliği — 4. Sınıf  
Isparta Uygulamalı Bilimler Üniversitesi

---

## 📄 Lisans

Bu proje akademik amaçlarla geliştirilmiştir.  
© 2026 — Tüm hakları saklıdır.
