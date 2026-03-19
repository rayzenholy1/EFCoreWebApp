# EFCore WebApp

ASP.NET Core 8 Web API з Entity Framework Core та SQL Server.

## Структура проекту

```
EFCoreWebApp/
├── Controllers/
│   ├── ProductsController.cs   — CRUD для продуктів
│   └── CategoriesController.cs — CRUD для категорій
├── Data/
│   └── AppDbContext.cs          — DbContext + конфігурація
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs
│   └── AppDbContextModelSnapshot.cs
├── Models/
│   ├── Product.cs
│   ├── Category.cs
│   └── Dtos.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
└── Program.cs
```

## Запуск

### 1. Передумови
- .NET 8 SDK
- SQL Server або SQL Server Express / LocalDB

### 2. Connection String
У `appsettings.json` за замовчуванням налаштовано LocalDB:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EFCoreWebAppDb;Trusted_Connection=True"
```

Для SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=EFCoreWebAppDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### 3. Застосування міграцій

**Варіант A — автоматично (вже налаштовано в Program.cs):**
Міграція застосується автоматично при запуску.

**Варіант B — через CLI:**
```bash
dotnet ef database update
```

**Варіант C — через Package Manager Console у Visual Studio:**
```powershell
Update-Database
```

### 4. Запуск
```bash
dotnet run
```
або через Visual Studio — F5.

Swagger UI відкриється на `https://localhost:7000` або `http://localhost:5000`.

## Ендпоінти

### Products — `/api/products`
| Метод  | URL                      | Опис                          |
|--------|--------------------------|-------------------------------|
| GET    | /api/products            | Список (пагінація, пошук)     |
| GET    | /api/products/{id}       | Один продукт за id            |
| POST   | /api/products            | Створити продукт              |
| PUT    | /api/products/{id}       | Оновити продукт               |
| DELETE | /api/products/{id}       | Видалити продукт              |

**Query параметри для GET /api/products:**
- `page` (default: 1)
- `pageSize` (default: 10)
- `search` — пошук по Name/Description
- `categoryId` — фільтр за категорією

### Categories — `/api/categories`
| Метод  | URL                      | Опис                          |
|--------|--------------------------|-------------------------------|
| GET    | /api/categories          | Список категорій              |
| GET    | /api/categories/{id}     | Категорія з продуктами        |
| POST   | /api/categories          | Створити категорію            |
| DELETE | /api/categories/{id}     | Видалити (якщо без продуктів) |

## Команди EF Core

```bash
# Додати нову міграцію
dotnet ef migrations add <MigrationName>

# Застосувати міграції
dotnet ef database update

# Відкотити до конкретної міграції
dotnet ef database update <MigrationName>

# Переглянути всі міграції
dotnet ef migrations list

# Видалити останню міграцію (якщо ще не застосована)
dotnet ef migrations remove

# Скрипт SQL для міграцій
dotnet ef migrations script
```
