# Kütüphane Yönetim Sistemi API

Bu proje, staj kapsamında geliştirilen katmanlı mimariye sahip bir ASP.NET Core Web API uygulamasıdır. Proje; kitap, yazar ve kategori yönetimini sağlamakta olup CRUD işlemleri, Entity Framework Core, AutoMapper ve Hangfire teknolojilerini kullanmaktadır.

---

#  Kullanılan Teknolojiler

- ASP.NET Core 8.0
- Entity Framework Core
- SQL Server (LocalDB)
- AutoMapper
- Hangfire
- Swagger (OpenAPI)

---

#  Proje Mimarisi

```
LibraryManagement.API
│
├── Controllers
├── Data
├── DTOs
├── Entities
├── Mapping
├── Middleware
├── Repositories
│   ├── Interfaces
│   └── Implementations
├── Services
│   ├── Interfaces
│   └── Implementations
└── Migrations
```

---

#  Proje Özellikleri

- Kitap yönetimi
- Yazar yönetimi
- Kategori yönetimi
- CRUD işlemleri
- Katmanlı mimari
- Repository Pattern
- Service Layer
- AutoMapper kullanımı
- Global Exception Middleware
- Entity Framework Core Code First
- Hangfire ile zamanlanmış arka plan görevleri
- Swagger API dokümantasyonu

---

#  Veritabanı

Projede Entity Framework Core Code First** yaklaşımı kullanılmıştır.


Migration oluşturmak için:

```bash
Add-Migration InitialCreate
```

Veritabanını oluşturmak/güncellemek için:

```bash
Update-Database
```

---

#  Projeyi Çalıştırma

1. Projeyi klonlayın.

```bash
git clone <repo-linki>
```

2. Proje klasörüne girin.

```bash
cd LibraryManagement.API
```

3. Paketleri yükleyin.

```bash
dotnet restore
```

4. Migration'ları uygulayın.

```bash
Update-Database
```

5. Projeyi çalıştırın.

```bash
dotnet run
```

---

#  Swagger

API dokümantasyonuna aşağıdaki adresten erişebilirsiniz.

```
https://localhost:7073/swagger
```

---

#  Hangfire

Hangfire Dashboard'a aşağıdaki adresten erişebilirsiniz.

```
https://localhost:7073/hangfire
```

Projede, belirli aralıklarla çalışan bir **stok kontrol görevi** bulunmaktadır.

Görev çalıştığında;

- Stoğu **5'in altında** olan kitapları kontrol eder.
- Düşük stoklu kitapları konsola yazar.
- Eğer düşük stoklu kitap yoksa sistem bilgi mesajı verir.

---

#  API Endpointleri

## Books

- GET /api/Books
- GET /api/Books/{id}
- POST /api/Books
- PUT /api/Books/{id}
- DELETE /api/Books/{id}

## Authors

- GET /api/Authors
- GET /api/Authors/{id}
- POST /api/Authors
- PUT /api/Authors/{id}
- DELETE /api/Authors/{id}

## Categories

- GET /api/Categories
- GET /api/Categories/{id}
- POST /api/Categories
- PUT /api/Categories/{id}
- DELETE /api/Categories/{id}

---

# Geliştiriciler

- Sıla Naide ASLAN
- Berat KAYAR

---

#  Not

Bu proje, staj sürecinde katmanlı mimari, Entity Framework Core ve Hangfire teknolojilerini uygulamalı olarak öğrenmek amacıyla geliştirilmiştir.