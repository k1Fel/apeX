# apeX — інформаційна система автосалону

Курсова робота з дисципліни «Організація баз даних та знань».
REST API на ASP.NET Core 9 + EF Core + MS SQL Server, розгортання через Docker Compose.

## Структура

```
apeX/
├── docker-compose.yml        # db (MSSQL 2022) + api
├── db/
│   ├── schema.sql            # DDL (генерується з міграцій, див. нижче)
│   └── queries.sql           # інформаційно-пошукові запити + представлення
└── api/
    ├── Models/               # сутності БД
    ├── Enums/                # BodyType, EngineType, CarStatus, ... + Roles
    ├── Data/                 # ApplicationDbContext (обмеження, індекси), DbSeeder
    ├── DTO/                  # запити/відповіді API
    ├── Mappers/              # Model ↔ DTO
    ├── Repository/           # IRepository<T> + Include-набори
    ├── Services/             # бізнес-логіка
    ├── Controllers/          # REST-ендпоінти
    ├── Middleware/           # глобальна обробка помилок
    └── Exceptions/
```

## Модель даних

| Таблиця | Призначення |
|---|---|
| Brands | Марки авто |
| CarModels | Моделі (марка + тип кузова) |
| Cars | Конкретні авто в салоні (VIN, рік, ціна, статус) |
| Customers | Клієнти (можуть мати акаунт) |
| Employees | Працівники / менеджери |
| Sales | Продажі (одне авто — один продаж) |
| TestDrives | Записи на тест-драйв |
| Favorites | Обрані авто користувача |
| Accounts, RefreshTokens | Автентифікація (JWT) |

Бізнес-правила:
- VIN унікальний, рівно 17 символів.
- Продаж ставить авто статус `Sold` і скасовує його заплановані тест-драйви (одна транзакція).
- Видалення продажу повертає авто в `Available`.
- Продане авто не можна видалити чи записати на тест-драйв.
- Тест-драйви одного авто чи менеджера не перетинаються (слот 1 год).

## Запуск

### Docker (БД + API)
```bash
docker compose up -d --build
```
Swagger: http://localhost:5000/swagger

### Локально (БД у Docker, API з IDE)
```bash
docker compose up -d db
cd api && dotnet run
```
Swagger: http://localhost:5000/swagger

### Міграції
```bash
dotnet tool install --global dotnet-ef
cd api
dotnet ef migrations add InitialCreate
dotnet ef migrations script -o ../db/schema.sql
```

## Тестові акаунти

| Роль | Email | Пароль |
|---|---|---|
| admin | admin@apex.ua | Admin123! |
| manager | manager@apex.ua | Manager123! |
| customer | customer@apex.ua | Customer123! |

У Swagger: `POST /api/account/login`, скопіювати `token`, натиснути **Authorize**.

## Ендпоінти

| Ресурс | Маршрут | Доступ |
|---|---|---|
| Акаунт | `/api/account/register, login, refresh, logout, profile` | всі / авторизовані |
| Користувачі | `/api/account/users` | admin |
| Марки | `/api/brands` | читання — всі, зміна — admin |
| Моделі | `/api/models?brandId=` | читання — всі, зміна — admin |
| Авто | `/api/cars?brandId=&priceFrom=&priceTo=&status=&search=&sortBy=price&page=1` | читання — всі, зміна — staff |
| Клієнти | `/api/customers?search=` | staff |
| Працівники | `/api/employees` | staff (зміна — admin) |
| Продажі | `/api/sales?from=&to=` | staff (видалення — admin) |
| Тест-драйви | `/api/test-drives?date=&status=`, `PATCH /{id}/status` | staff |
| Кабінет | `/api/me/favorites`, `/api/me/history`, `POST /api/me/test-drives` | авторизовані |
| Звіти | `/api/reports/...` | staff |

### Звіти (`/api/reports`)
- `stock-by-brand` — наявність авто по марках
- `sales?from=&to=` — продажі за період із підсумком
- `managers?from=&to=` — рейтинг менеджерів
- `popular-brands?top=5` — найпопулярніші марки
- `monthly-revenue?year=` — виручка по місяцях
- `stale-cars?days=60` — авто, що довго стоять на складі
- `customers/{id}/history` — історія клієнта
