# 🚗 AutoHaraj — Araç İlan Pazaryeri

> Otomobil, motosiklet ve bisiklet alım-satım platformu  
> .NET MAUI + ASP.NET Core Minimal API + EF Core + SQL Server + JWT

[![.NET](https://img.shields.io/badge/.NET-9.0-blueviolet)]()
[![C#](https://img.shields.io/badge/C%23-13-blue)]()
[![License](https://img.shields.io/badge/License-Academic-yellow)]()

---

## 📋 AutoHaraj — Kısa Tanıtım

**Pitch**: AutoHaraj yerel otomobil alım‑satımını kolaylaştıran bir ilan arayüzüdür; kullanıcılar hızlıca araç arayabilir, filtreleyebilir ve yeni ilan ekleyebilir.

Proje, **Isparta Uygulamalı Bilimler Üniversitesi** Bilgisayar Mühendisliği Bölümü **Programlama-II** dersi kapsamında geliştirilmiştir.

---

## 🛠️  My Role

Benim Rolüm: Projeyi tek başıma geliştirdim. UI tasarımı, bileşen implementasyonu, frontend mantığı, API entegrasyonu için gerekli servis çağrıları ve deploy işlemlerinin tamamı tarafımdan yapıldı.

### Öne Çıkan Özellikler
- İlan Listeleme hızlı filtreleme ve sıralama ile.
- İlan Detay Sayfası resim galerisi ve açıklamalar.
- İlan Ekleme Formu resim yükleme ve form doğrulama.
- Arama ve Filtreleme model, yıl, fiyat gibi kriterlerle.
- Responsive Tasarım mobile, tablet ve desktop uyumlu.

### Mimari
- Layered Architecture (Domain / Data / Services / Endpoints / DTOs)
- Dependency Injection
- Interface-based design (DIP)

---

## ✨ Teknoloji Yığını

### 🔐 Güvenlik
| **Katman** | **Teknolojiler** |
| **Frontend** | .NET MAUI veya React (kullandığınız çerçeveyi buraya yazın) |
| **API Entegrasyonu** | REST API çağrıları; JWT tabanlı auth (varsa) |
| **Veri** | Mock veri veya bağlı backend |
| **Araçlar** | Docker; Git; VS Code/Visual Studio |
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

Gereksinimler: .NET SDK veya Node.js sürümü (kullandığınız stack'e göre belirtin).

### Adımlar

**1. Repository'yi klonlayın:**
```bash
git clone https://github.com/KULLANICI-ADIN/AutoHaraj.git
cd AutoHaraj
```


**4. MAUI uygulamasını başlatın:**
- Visual Studio'da `AutoHaraj.App` projesini Startup olarak seçin
- Hedef olarak Windows Machine seçin → F5

---
# Depoyu klonla
git clone https://github.com/Abdullah-esmail20/AutoHaraj.git
cd AutoHaraj

# Frontend için örnek komutlar
# .NET MAUI ise
dotnet restore
dotnet build
dotnet run --project AutoHaraj.App

# React ise
npm install
npm run dev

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

Detaylı dokümantasyon için Swagger UI'a bakınız

---

## 👨‍💻 Geliştirici

**[Adınız Soyadınız]**  
Bilgisayar Mühendisliği — 4. Sınıf  
Isparta Uygulamalı Bilimler Üniversitesi

---

## 📄 Lisans

Bu proje akademik amaçlarla geliştirilmiştir. 
İletişim
Geliştirici: Abdullah
E‑posta: (isteğe bağlı e‑posta adresi ekleyin)
GitHub: https://github.com/Abdullah-esmail20/AutoHaraj (github.com in Bing)
© 2026 — Tüm hakları saklıdır.
