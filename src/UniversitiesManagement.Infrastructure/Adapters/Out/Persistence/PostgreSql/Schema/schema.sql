-- =============================================================
-- Esquema PostgreSQL de Gestión de Universidades (ASP.NET Core).
-- Idempotente: se ejecuta al arrancar la API. {schema} se reemplaza
-- por DB_SCHEMA (por defecto universidades_aspnet).
-- =============================================================
CREATE SCHEMA IF NOT EXISTS {schema};

CREATE TABLE IF NOT EXISTS {schema}.users (
    id            UUID         PRIMARY KEY,
    name          VARCHAR(100) NOT NULL,
    email         VARCHAR(150) NOT NULL,
    password_hash VARCHAR(100) NOT NULL,
    role          VARCHAR(20)  NOT NULL CHECK (role IN ('ADMIN', 'MEMBER', 'REVIEWER')),
    status        VARCHAR(20)  NOT NULL CHECK (status IN ('ACTIVE', 'INACTIVE', 'BLOCKED')),
    created_at    TIMESTAMPTZ  NOT NULL,
    updated_at    TIMESTAMPTZ  NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ux_users_email ON {schema}.users (email);

CREATE TABLE IF NOT EXISTS {schema}.universities (
    id             UUID         PRIMARY KEY,
    name           VARCHAR(100) NOT NULL,
    category       VARCHAR(20)  NOT NULL CHECK (category IN ('PUBLICA', 'PRIVADA')),
    website        VARCHAR(150) NOT NULL,
    rector         VARCHAR(100) NOT NULL,
    email          VARCHAR(150) NOT NULL,
    access         VARCHAR(20)  NOT NULL CHECK (access IN ('EXAMEN_ADMISION', 'ICFES', 'INGRESO_DIRECTO')),
    phone          CHAR(10)     NOT NULL,
    city           VARCHAR(100) NOT NULL,
    careers_count  INTEGER      NOT NULL CHECK (careers_count BETWEEN 0 AND 1000),
    campuses_count INTEGER      NOT NULL CHECK (campuses_count BETWEEN 0 AND 200),
    created_by     UUID         NULL REFERENCES {schema}.users (id) ON DELETE SET NULL,
    created_at     TIMESTAMPTZ  NOT NULL,
    updated_at     TIMESTAMPTZ  NOT NULL
);
-- El nombre es único sin distinguir mayúsculas: "Universidad X" y "universidad x" son la misma.
CREATE UNIQUE INDEX IF NOT EXISTS ux_universities_name ON {schema}.universities (LOWER(name));
CREATE INDEX IF NOT EXISTS ix_universities_city ON {schema}.universities (LOWER(city));
CREATE INDEX IF NOT EXISTS ix_universities_category ON {schema}.universities (category);
