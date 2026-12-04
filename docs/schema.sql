-- Modelo: Gestión veterinaria

CREATE TABLE mascotas (
    id              SERIAL PRIMARY KEY,
    nombre          VARCHAR(60) NOT NULL,
    especie         VARCHAR(40) NOT NULL,
    raza            VARCHAR(60),
    fecha_nacimiento DATE,
    peso            NUMERIC(5,2),
    activa          BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE consultas (
    id              SERIAL PRIMARY KEY,
    mascota_id      INT NOT NULL REFERENCES mascotas(id) ON DELETE CASCADE,
    fecha           TIMESTAMP NOT NULL DEFAULT now(),
    veterinario     VARCHAR(100) NOT NULL,
    diagnostico     TEXT NOT NULL,
    tratamiento     TEXT,
    costo           NUMERIC(8,2) NOT NULL DEFAULT 0
);