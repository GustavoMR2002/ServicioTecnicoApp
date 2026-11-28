BEGIN;
INSERT INTO "Usuarios" ("Nombre", "Cuenta", "ClaveHash", "Rol", "Activo") VALUES
('Administración', 'admin', :'hash_admin', 'Administrador', true),
('Gustavo Moreno', 'tecnico1', :'hash_tecnico', 'Tecnico', true),
('Daniela Ruiz', 'tecnico2', :'hash_tecnico', 'Tecnico', true)
ON CONFLICT ("Cuenta") DO NOTHING;
INSERT INTO "Clientes" ("Nombre", "Telefono")
SELECT 'Laura Sánchez', '8441234567' WHERE NOT EXISTS (SELECT 1 FROM "Clientes" WHERE "Telefono"='8441234567');
INSERT INTO "Clientes" ("Nombre", "Telefono")
SELECT 'Roberto Pérez', '8447654321' WHERE NOT EXISTS (SELECT 1 FROM "Clientes" WHERE "Telefono"='8447654321');
INSERT INTO "Equipos" ("ClienteId", "Tipo", "Marca", "Modelo", "Serie")
SELECT "Id", 'Laptop', 'Lenovo', 'IdeaPad 5', 'DEMO-001' FROM "Clientes"
WHERE "Telefono"='8441234567' AND NOT EXISTS (SELECT 1 FROM "Equipos" WHERE "Serie"='DEMO-001') LIMIT 1;
INSERT INTO "Equipos" ("ClienteId", "Tipo", "Marca", "Modelo", "Serie")
SELECT "Id", 'Celular', 'Samsung', 'Galaxy A', 'DEMO-002' FROM "Clientes"
WHERE "Telefono"='8447654321' AND NOT EXISTS (SELECT 1 FROM "Equipos" WHERE "Serie"='DEMO-002') LIMIT 1;
INSERT INTO "Ordenes" ("EquipoId", "TecnicoId", "Falla", "Diagnostico", "Solucion", "MotivoCancelacion", "Estado", "CreadaEn", "ModificadaEn", "Version")
SELECT e."Id", u."Id", 'No enciende al conectar el cargador.', '', '', '', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 1
FROM "Equipos" e CROSS JOIN "Usuarios" u WHERE e."Serie"='DEMO-001' AND u."Cuenta"='tecnico1'
AND NOT EXISTS (SELECT 1 FROM "Ordenes" o WHERE o."EquipoId"=e."Id");
INSERT INTO "Ordenes" ("EquipoId", "TecnicoId", "Falla", "Diagnostico", "Solucion", "MotivoCancelacion", "Estado", "CreadaEn", "ModificadaEn", "Version")
SELECT e."Id", u."Id", 'La pantalla no responde al tacto.', '', '', '', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 1
FROM "Equipos" e CROSS JOIN "Usuarios" u WHERE e."Serie"='DEMO-002' AND u."Cuenta"='tecnico2'
AND NOT EXISTS (SELECT 1 FROM "Ordenes" o WHERE o."EquipoId"=e."Id");
COMMIT;
