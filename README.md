# Airport API

Фінальний проєкт системи управління авіарейсами, розроблений на основі лабораторних робіт №1–3 з використанням ASP.NET Core та Clean Architecture.

## Функціональність

- Створення, отримання, оновлення та видалення рейсів.
- Управління категоріями рейсів.
- Прив'язка декількох категорій до одного рейсу.
- Збереження додаткових атрибутів у форматі JSONB.
- Завантаження зображень.
- Сповіщення після створення рейсу.
- Транзакційне оновлення даних.
- Валідація запитів та обробка помилок.

## Відповідність сутностей вимогам завдання

| Роль у завданні | Сутність проєкту |
|---|---|
| Main Entity | Flight |
| Group Entity | FlightCategory |
| Link Entity | FlightCategoryLink |
| Attachment Entity | FlightImage |
| Attributes Value Object | FlightAttributes |

Між рейсами та категоріями реалізовано зв'язок many-to-many через FlightCategoryLink, а між рейсами та зображеннями — one-to-many.

## Використані технології

- .NET 10, ASP.NET Core Web API
- Entity Framework Core, PostgreSQL
- MediatR, FluentValidation
- LanguageExt (Option, Either)
- Swagger UI
- xUnit, FluentAssertions
- WebApplicationFactory, Testcontainers

## Архітектура проєкту

```text
Airport/
├── src/
│   ├── Domain/
│   ├── Application/
│   ├── Infrastructure/
│   └── Api/
├── tests/
│   ├── Api.Tests.Integration/
│   ├── Tests.Common/
│   └── Tests.Data/
├── Airport.sln
└── README.md
```

- **Domain** — доменні сутності, типізовані ідентифікатори та бізнес-логіка.
- **Application** — команди, обробники, валідатори та інтерфейси.
- **Infrastructure** — робота з базою даних, репозиторії, міграції та зовнішні сервіси.
- **Api** — контролери, DTO, конфігурація та обробка HTTP-помилок.
- **Tests** — інтеграційні тести, тестові сервіси та фабрики даних.

## API Endpoints

| Метод | Endpoint | Опис | Коди відповідей |
|---|---|---|---|
| GET | /flight-categories | Отримання всіх категорій | 200 |
| GET | /flight-categories/{id} | Отримання категорії | 200, 400, 404 |
| POST | /flight-categories | Створення категорії | 201, 400, 409 |
| GET | /flights | Отримання всіх рейсів | 200 |
| GET | /flights/{id} | Отримання рейсу | 200, 400, 404 |
| POST | /flights | Створення рейсу | 201, 400, 404, 409 |
| PUT | /flights | Оновлення рейсу | 200, 400, 404, 409 |
| PUT | /flights/{id} | Оновлення рейсу за ID | 200, 400, 404, 409 |
| DELETE | /flights/{id} | Видалення рейсу | 204, 400, 404 |
| POST | /flights/{id}/images | Завантаження зображення | 201, 400, 404 |
## Запуск проєкту

### Необхідне програмне забезпечення

- .NET 10 SDK
- PostgreSQL
- Docker Desktop (для інтеграційних тестів)

### Клонування репозиторію

```bash
git clone https://github.com/Vo1odya-K/Airport.git
cd Airport
```

### Налаштування бази даних

Рядок підключення до PostgreSQL налаштовується у файлі `src/Api/appsettings.Development.json`.

За замовчуванням використовується локальна база даних `airport-db`. Міграції застосовуються автоматично під час запуску застосунку.

### Збірка та запуск

```bash
dotnet restore
dotnet build
dotnet run --project src/Api
```

Swagger UI доступний у середовищі Development:

http://localhost:5274/swagger

Якщо порт відрізняється, необхідно використати адресу з консолі застосунку.

## Інтеграційне тестування

Для запуску тестів необхідно запустити Docker Desktop та виконати:

```bash
dotnet test
```

| Тестовий клас | Кількість тестів |
|---|---:|
| FlightCategoriesControllerTests | 7 |
| FlightsControllerTests | 18 |
| FlightImagesControllerTests | 7 |
| FlightNotificationTests | 4 |
| TransactionServiceTests | 3 |
| **Загалом** | **39** |