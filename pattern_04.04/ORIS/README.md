# TourWebApp — учебное тур‑агентство

Веб‑приложение тур‑агентства на C#: собственный HTTP‑сервер на `HttpListener`, роутинг, шаблонизатор и ORM для PostgreSQL. Реализованы страницы туров (список, создание, просмотр, редактирование), страница «О компании», WYSIWYG‑редактор описания тура и AJAX‑удаление тура без перезагрузки страницы.

**Технологии:** C#, .NET (см. версию в `.csproj`), `HttpListener`, Npgsql, PostgreSQL, HTML/CSS, JavaScript, WYSIWYG (TinyMCE или аналог), AJAX.

---

## Требования для запуска

- **.NET SDK** — версия указана в `TourWebApp.csproj` (например, net10.0 → нужен .NET 10 SDK).
- **PostgreSQL** 14 или выше (рекомендуется 16).
- По желанию: **Docker** и **Docker Compose** для запуска приложения и БД в контейнерах.

---

## Настройка БД

Строка подключения задаётся в коде или переменной окружения:

- **Файл:** `Core/Orm/DbContext.cs`
- **Локальный запуск:** по умолчанию используется строка  
  `Host=localhost;Port=5432;Database=tour_web_app;Username=postgres;Password=postgres`
- **Docker:** строка подключения передаётся через переменную окружения **`TOURWEBAPP_CONNECTION_STRING`** (в `docker-compose.yml` она указывает на хост `db`).

### Выполнение SQL‑скрипта

1. Создайте базу (если ещё не создана):
   ```bash
   createdb -U postgres tour_web_app
   ```
2. Выполните скрипт инициализации таблиц и начальных данных:
   ```bash
   psql -U postgres -d tour_web_app -f scripts/init.sql
   ```

Скрипт создаёт **четыре сущности**: таблицы `countries`, `hotels`, `tours`, `bookings` (связи по внешним ключам), добавляет начальные данные (страны, отели, туры, пример заявки).

---

## Запуск без Docker

Из корня проекта (папка `TourWebApp`):

```bash
dotnet restore
dotnet build
dotnet run
```

Сервер по умолчанию слушает **http://localhost:5000/** (настраивается в `Core/Http/HttpServer.cs`).

---

## Основные страницы

| Маршрут | Описание |
|--------|----------|
| `/tours` | Список туров, полный CRUD: переход к созданию, просмотру, редактированию и удалению (в т.ч. через AJAX). |
| `/tours/create` | Создание нового тура: название, описание (WYSIWYG), цена, выбор страны. |
| `/tours/{id}` | Просмотр карточки тура. |
| `/tours/{id}/edit` | Редактирование тура. |
| `/tours/{id}/book` | Форма заявки на тур (имя, e-mail, телефон) — третья форма для ввода данных. |
| `/about` | Страница «О компании». |

---

## Реализованные возможности

- **Собственный HTTP‑сервер и роутер** на `HttpListener`, без ASP.NET Core. Глобальная обработка ошибок: при любом исключении сервер отдаёт 500 и не падает.
- **ORM и полный CRUD** по турам; репозитории для стран, отелей и заявок (паттерн Repository).
- **Валидация с регулярными выражениями:** название тура (буквы, цифры, пробелы, 2–500 символов), e-mail и телефон в форме заявки. Серверная валидация в `Core/Validation/ValidationHelper.cs`; при ошибках форма показывается снова с списком сообщений (`form-errors`). Клиентская валидация в `site.js` (те же regex для e-mail и телефона в форме заявки).
- **Три формы:** создание тура, редактирование тура, заявка на тур (`/tours/{id}/book`).
- **Общий CSS и вёрстка** (статика в `Web/Content`, представления в `Web/Views`).
- **WYSIWYG‑редактор** (Quill) для поля «Описание» тура.
- **AJAX‑удаление** тура без перезагрузки страницы.
- **Юнит‑тесты:** проект `TourWebApp.Tests` (xUnit) — тесты шаблонизатора (переменные, циклы, условия), валидации (regex: название, e-mail, телефон, цена, страна) и роутера (сопоставление маршрутов и параметров). Запуск: `dotnet test TourWebApp.Tests/TourWebApp.Tests.csproj`.
- **Запуск в Docker:** multi‑stage `Dockerfile`; `docker-compose.yml` поднимает PostgreSQL и приложение, порт 5000.

---

## Паттерны и технологии: соответствие файлам

| Паттерн / технология | Файл(ы) | Назначение |
|----------------------|--------|------------|
| **Точка входа** | `Program.cs` | Инициализация БД и запуск HTTP‑сервера. |
| **HttpListener (собственный веб‑сервер)** | `Core/Http/HttpServer.cs` | Слушает порт 5000, принимает запросы, отдаёт статику (`/content/`) или передаёт в роутер; при ошибке — 500, сервер не падает. |
| **Маршрутизация (Router)** | `Core/Http/Router.cs` | Регистрация маршрутов (метод + шаблон пути). По запросу находит обработчик и параметры (`{id}` → словарь). Вызывает обработчик, выставляет `RouteData`; при отсутствии маршрута — 404. |
| **RouteData** | `Core/Http/Router.cs` (класс `RouteData`) | Хранит параметры текущего запроса (например `id`) в `AsyncLocal`, чтобы контроллер мог их прочитать без передачи по цепочке. |
| **MVC — Controller** | `Web/Controllers/TourController.cs`, `BookingController.cs`, `AboutController.cs` | Обработка запросов: чтение формы, валидация, вызов репозиториев, формирование модели, рендер шаблона или редирект. |
| **MVC — View (шаблоны)** | `Web/Views/**/*.html` | HTML‑шаблоны с плейсхолдерами `{{...}}`; рендерятся движком шаблонов. |
| **Шаблонизатор** | `Core/Templating/TemplateEngine.cs` | Подстановка переменных `{{Name}}`, циклы `{{for x in Items}}...{{end}}`, условия `{{if Cond}}...{{end}}`; возвращает готовый HTML. |
| **ORM — единая точка доступа к БД** | `Core/Orm/DbContext.cs` | Строка подключения (из env или по умолчанию), создание `NpgsqlConnection`; при старте — создание таблиц (countries, tours, hotels, bookings). |
| **Паттерн Repository** | `Core/Orm/BaseRepository.cs` | Абстрактный репозиторий: CRUD через рефлексию (имя таблицы, маппинг свойств ↔ колонки в snake_case). |
| **Repository — реализации** | `Infrastructure/Repositories/TourRepository.cs`, `CountryRepository.cs`, `HotelRepository.cs`, `BookingRepository.cs` | Конкретные репозитории для Tour, Country, Hotel, Booking; наследуют BaseRepository. |
| **Модели домена** | `Domain/Models/Tour.cs`, `Country.cs`, `Hotel.cs`, `Booking.cs` | Сущности БД: свойства соответствуют колонкам. |
| **Валидация (серверная)** | `Core/Validation/ValidationHelper.cs` | Статические методы с regex: название тура, e‑mail, телефон, цена, название страны. |
| **Статика и клиентская логика** | `Web/Content/site.css`, `Web/Content/site.js` | Стили; JS: плавный скролл, Quill (WYSIWYG), AJAX‑удаление, валидация формы заявки. |
| **Инициализация БД (SQL)** | `scripts/init.sql` | DROP/CREATE таблиц, INSERT начальных данных. |
| **Docker** | `Dockerfile`, `docker-compose.yml` | Сборка приложения (multi‑stage); поднятие PostgreSQL и приложения. |
| **Тесты** | `TourWebApp.Tests/TemplateEngineTests.cs`, `ValidationHelperTests.cs`, `RouterTests.cs` | Юнит‑тесты шаблонизатора, валидации и роутера. |

### Основные принципы работы

1. **Program.cs** при старте вызывает `DbContext.InitializeDatabase()` и `HttpServer.Start()`.
2. **HttpServer** создаёт `HttpListener`, в цикле ждёт `GetContextAsync()`. Для каждого запроса вызывается `HandleRequestAsync`.
3. **HandleRequestAsync**: если путь начинается с `/content/` — отдаётся файл из `Web/Content`; иначе контекст передаётся в **Router**.
4. **Router** по методу и пути находит зарегистрированный обработчик и параметры (например `id`). Кладёт параметры в **RouteData**, вызывает обработчик (лямбду, которая дергает метод контроллера), затем очищает RouteData.
5. **Контроллер** читает данные из запроса (форма, RouteData), при POST валидирует через **ValidationHelper**, обращается к **репозиториям** (GetAll, GetById, Insert, Update, Delete), формирует модель, вызывает **TemplateEngine.Render**(путь к шаблону, модель), пишет HTML в ответ или делает редирект (302).
6. **Шаблонизатор** читает файл шаблона, ищет `{{` и `}}`. Подставляет переменные из модели, обрабатывает циклы и условия. Результат — строка HTML.
7. **ORM:** **DbContext** даёт соединение с PostgreSQL; **BaseRepository\<T>** по имени таблицы и рефлексии строит SQL и маппит строки в объекты. Контроллеры работают только с репозиториями и моделями — разделение слоёв (Repository + единая точка доступа к БД).

Итог: запрос обрабатывается цепочкой **HttpListener → Router → Controller → Repository/DbContext и ValidationHelper → TemplateEngine → ответ**.

---

## Запуск через Docker

В корне проекта (`TourWebApp`):

```bash
docker compose up --build
```

- БД инициализируется скриптом `scripts/init.sql` при первом запуске контейнера PostgreSQL.
- Приложение доступно по адресу **http://localhost:5000/**.
- Строка подключения к БД в контейнере задаётся в `docker-compose.yml` (хост `db`).

Без Docker приложение подключается к локальному PostgreSQL по строке из `DbContext.cs` (или по `TOURWEBAPP_CONNECTION_STRING`, если задана).
