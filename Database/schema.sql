-- Удаляем таблицы при повторном накате скрипта (в обратном порядке зависимостей)
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS rule_sections CASCADE;
DROP TABLE IF EXISTS potions CASCADE;
DROP TABLE IF EXISTS quests CASCADE;
DROP TABLE IF EXISTS room_cards CASCADE;
DROP TABLE IF EXISTS heroes CASCADE;

-- 1. Планшеты пёсиков (Персонажи)
CREATE TABLE heroes (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    dog_class VARCHAR(50) NOT NULL,
    ability_description TEXT NOT NULL,
    ability_cost_paws INT NOT NULL DEFAULT 0 CHECK (ability_cost_paws >= 0),
    base_swords INT NOT NULL DEFAULT 0 CHECK (base_swords >= 0),
    base_bows INT NOT NULL DEFAULT 0 CHECK (base_bows >= 0),
    base_fireballs INT NOT NULL DEFAULT 0 CHECK (base_fireballs >= 0),
    base_shields INT NOT NULL DEFAULT 0 CHECK (base_shields >= 0),
    starts_with_key BOOLEAN NOT NULL DEFAULT FALSE,
    ignores_traps BOOLEAN NOT NULL DEFAULT FALSE,
    image_url VARCHAR(255)
);

-- 2. Карты комнат подземелья (монстры, ловушки, сокровища, бродяга, сундук и др.)
CREATE TABLE room_cards (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    card_type VARCHAR(30) NOT NULL CHECK (
        card_type IN ('monster', 'trap', 'coin', 'artifact', 'vagrant', 'chest', 'potion_room', 'door', 'portal', 'start')
    ),
    copies_count INT NOT NULL DEFAULT 1 CHECK (copies_count > 0),
    coins_reward INT NOT NULL DEFAULT 0,
    damage INT NOT NULL DEFAULT 0 CHECK (damage >= 0),
    req_swords INT NOT NULL DEFAULT 0 CHECK (req_swords >= 0),
    req_bows INT NOT NULL DEFAULT 0 CHECK (req_bows >= 0),
    req_fireballs INT NOT NULL DEFAULT 0 CHECK (req_fireballs >= 0),
    trophy_type VARCHAR(30) CHECK (
        trophy_type IN ('sword', 'bow', 'fireball', 'shield', 'key', 'choice') OR trophy_type IS NULL
    ),
    trophy_count INT NOT NULL DEFAULT 0 CHECK (trophy_count >= 0),
    has_immediate_effect BOOLEAN NOT NULL DEFAULT FALSE,
    description TEXT NOT NULL,
    image_url VARCHAR(255)
);

-- 3. Карты квестов
CREATE TABLE quests (
    id SERIAL PRIMARY KEY,
    title VARCHAR(100) NOT NULL UNIQUE,
    quest_type VARCHAR(30) NOT NULL CHECK (quest_type IN ('monster_hunt', 'trophy_majority')),
    target_monster_id INT REFERENCES room_cards(id) ON DELETE SET NULL,
    target_trophy_type VARCHAR(30) CHECK (
        target_trophy_type IN ('sword', 'bow', 'fireball') OR target_trophy_type IS NULL
    ),
    coins_reward INT NOT NULL CHECK (coins_reward > 0),
    is_per_monster BOOLEAN NOT NULL DEFAULT FALSE,
    description TEXT NOT NULL,
    image_url VARCHAR(255)
);

-- 4. Карты зелий
CREATE TABLE potions (
    id SERIAL PRIMARY KEY,
    title VARCHAR(100) NOT NULL UNIQUE,
    bonus_symbol VARCHAR(30) NOT NULL CHECK (bonus_symbol IN ('sword', 'bow', 'fireball')),
    copies_count INT NOT NULL DEFAULT 2 CHECK (copies_count > 0),
    description TEXT NOT NULL,
    image_url VARCHAR(255)
);

-- 5. Статьи документации / Правил (для редактирования в админке через WYSIWYG)
CREATE TABLE rule_sections (
    id SERIAL PRIMARY KEY,
    slug VARCHAR(100) NOT NULL UNIQUE,
    title VARCHAR(150) NOT NULL,
    content_html TEXT NOT NULL,
    sort_order INT NOT NULL DEFAULT 0
);

-- 6. Пользователи и администраторы
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    email VARCHAR(120) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'user' CHECK (role IN ('user', 'admin')),
    favorite_hero_id INT REFERENCES heroes(id) ON DELETE SET NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Индексы для ускорения фильтрации и AJAX-поиска
CREATE INDEX idx_room_cards_type ON room_cards(card_type);
CREATE INDEX idx_room_cards_name ON room_cards(name);
CREATE INDEX idx_quests_type ON quests(quest_type);
CREATE INDEX idx_rule_sections_order ON rule_sections(sort_order);