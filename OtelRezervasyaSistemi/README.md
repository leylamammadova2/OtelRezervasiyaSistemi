# Otel Rezervasiya Sistemi

## Layihə Strukturu

```
OtelRezervasyaSistemi/
├── OtelRezervasyaSistemi.sln       ← Visual Studio solution faylı
├── Backend/                        ← C# ASP.NET Core Web API
│   ├── Backend.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Controllers/
│   │   ├── OtelController.cs       ← CRUD: Otellər
│   │   ├── OtaqController.cs       ← CRUD: Otaqlar
│   │   ├── RezervasyaController.cs ← Rezervasiya yaratma, ləğvetmə
│   │   └── MusteriController.cs    ← Qeydiyyat, siyahı
│   ├── Models/
│   │   ├── Otel.cs
│   │   ├── Otaq.cs
│   │   ├── Musteri.cs
│   │   └── Rezervasiya.cs
│   ├── Data/
│   │   └── AppDbContext.cs         ← Entity Framework DbContext
│   ├── DTOs/
│   │   └── RezervasyaDto.cs
│   ├── Services/
│   │   └── RezervasyaService.cs    ← Biznes məntiqi
│   └── Migrations/                 ← EF Core migration-ları
│
├── Frontend/                       ← Vanilla HTML/CSS/JS
│   ├── index.html                  ← Otellər səhifəsi
│   ├── css/
│   │   └── styles.css              ← Bütün stillər (dark, gold theme)
│   ├── js/
│   │   └── main.js                 ← API helper + utility-lər
│   └── pages/
│       ├── otaqlar.html            ← Otaqlar
│       ├── rezervasiyalar.html     ← Rezervasiyalar (cədvəl + statistika)
│       └── musteriler.html         ← Müştərilər (axtarış + qeydiyyat)
│
└── Database/
    └── schema.sql                  ← SQL Server cədvəlləri + nümunə data
```

## Başlatmaq

### 1. Veritabanı
SQL Server Management Studio-da `schema.sql` faylını icra edin.

### 2. Backend
```bash
cd Backend
dotnet restore
dotnet run
```
API: `http://localhost:5000`
Swagger: `http://localhost:5000/swagger`

### 3. Frontend
`Frontend/index.html` faylını brauzerdə açın.

## API Endpoints

| Method | Endpoint | Açıqlama |
|--------|----------|----------|
| GET | /api/otel | Bütün otellər |
| POST | /api/otel | Yeni otel |
| DELETE | /api/otel/{id} | Otel sil |
| GET | /api/otaq | Bütün otaqlar |
| GET | /api/otaq/movcud | Boş otaqlar |
| POST | /api/otaq | Yeni otaq |
| GET | /api/rezervasiya | Bütün rezervasiyalar |
| POST | /api/rezervasiya | Yeni rezervasiya |
| PATCH | /api/rezervasiya/{id}/legvet | Rezervasiya ləğv et |
| GET | /api/musteri | Müştərilər |
| POST | /api/musteri/qeydiyyat | Yeni müştəri |

## Texnologiyalar
- **Backend:** C# ASP.NET Core 8, Entity Framework Core, SQL Server, Swagger
- **Frontend:** HTML5, CSS3, Vanilla JS (fetch API)
- **DB:** Microsoft SQL Server
