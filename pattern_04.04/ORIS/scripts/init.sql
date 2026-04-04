-- Инициализация БД для TourWebApp (4 сущности: countries, hotels, tours, bookings)
-- Локально: создайте БД (createdb -U postgres tour_web_app), затем:
--   psql -U postgres -d tour_web_app -f scripts/init.sql
-- В Docker скрипт выполняется автоматически при первом запуске (docker-entrypoint-initdb.d).

-- Порядок удаления: сначала зависимые таблицы
DROP TABLE IF EXISTS bookings;
DROP TABLE IF EXISTS tours;
DROP TABLE IF EXISTS hotels;
DROP TABLE IF EXISTS countries;

-- 1. Справочник стран
CREATE TABLE countries (
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL
);

-- 2. Отели (страна, название, звёздность)
CREATE TABLE hotels (
    id SERIAL PRIMARY KEY,
    name VARCHAR(300) NOT NULL,
    country_id INTEGER NOT NULL REFERENCES countries(id),
    star_rating INTEGER NOT NULL CHECK (star_rating >= 1 AND star_rating <= 5)
);

-- 3. Туры
CREATE TABLE tours (
    id SERIAL PRIMARY KEY,
    title VARCHAR(500) NOT NULL,
    description TEXT,
    price DECIMAL(12,2) NOT NULL,
    country_id INTEGER NOT NULL REFERENCES countries(id)
);

-- 4. Заявки на тур (клиент оставляет контакты)
CREATE TABLE bookings (
    id SERIAL PRIMARY KEY,
    tour_id INTEGER NOT NULL REFERENCES tours(id),
    client_name VARCHAR(200) NOT NULL,
    client_email VARCHAR(320) NOT NULL,
    client_phone VARCHAR(50) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Начальные данные: страны
INSERT INTO countries (id, name) VALUES
    (1, 'Турция'),
    (2, 'Египет'),
    (3, 'Китай')
ON CONFLICT (id) DO NOTHING;
SELECT setval('countries_id_seq', (SELECT COALESCE(MAX(id), 1) FROM countries));

-- Отели
INSERT INTO hotels (name, country_id, star_rating) VALUES
    ('Antalya Resort', 1, 4),
    ('Hurghada Palace', 2, 5),
    ('Sanya Bay Hotel', 3, 4);

-- Туры
INSERT INTO tours (title, description, price, country_id) VALUES
    ('Отдых в Анталии', '<p>Пляжный отдых в Анталии, отель 4*. Питание — завтраки.</p>', 85000.00, 1),
    ('Хургада, все включено', '<p>Египет, Хургада. Отель 5*, питание «всё включено», анимация.</p>', 120000.00, 2),
    ('Санья — море и экскурсии', '<p>Китай, остров Хайнань, Санья. Отель у моря, экскурсии по желанию.</p>', 95000.00, 3);

-- Пример заявки
INSERT INTO bookings (tour_id, client_name, client_email, client_phone, created_at) VALUES
    (1, 'Иван Иванов', 'ivan@example.com', '+7 (999) 123-45-67', CURRENT_TIMESTAMP);
