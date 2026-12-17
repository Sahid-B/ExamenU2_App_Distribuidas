-- Ejecutar conectado a netflix_db con el usuario postgres.
-- Requiere que el rol cruduser ya exista. Se puede correr mas de una vez.

GRANT CONNECT ON DATABASE netflix_db TO cruduser;
GRANT USAGE ON SCHEMA public TO cruduser;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO cruduser;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO cruduser;

-- Borrado logico: el registro se marca y se conserva, asi view_summary
-- y season no quedan apuntando a filas inexistentes.
ALTER TABLE movie   ADD COLUMN IF NOT EXISTS is_deleted boolean NOT NULL DEFAULT false;
ALTER TABLE tv_show ADD COLUMN IF NOT EXISTS is_deleted boolean NOT NULL DEFAULT false;
ALTER TABLE season  ADD COLUMN IF NOT EXISTS is_deleted boolean NOT NULL DEFAULT false;
