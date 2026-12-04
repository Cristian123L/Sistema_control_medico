-- ============================================================================
-- PROYECTO FINAL: SISTEMA DE CONTROL DE MATERIAL MÉDICO (MEDI-STOCK)
-- Archivo: 03_usuarios_permisos_bd.sql
-- Descripción: Creación de roles, usuarios y asignación de privilegios (GRANT)
--              a nivel de servidor MySQL para seguridad y control de acceso.
-- ============================================================================

USE control_material_medico;

-- 1. Limpieza previa si ya existen los usuarios o roles en el servidor
DROP USER IF EXISTS 'medistock_admin'@'localhost';
DROP USER IF EXISTS 'medistock_operador'@'localhost';
DROP USER IF EXISTS 'medistock_consulta'@'localhost';

DROP ROLE IF EXISTS 'rol_medistock_admin';
DROP ROLE IF EXISTS 'rol_medistock_operador';
DROP ROLE IF EXISTS 'rol_medistock_consulta';

-- 2. Creación de Roles a nivel de Base de Datos
CREATE ROLE 'rol_medistock_admin', 'rol_medistock_operador', 'rol_medistock_consulta';

-- 3. Asignación de Privilegios por Rol
-- A) Rol Administrador: Control total sobre la base de datos y ejecución de rutinas
GRANT ALL PRIVILEGES ON control_material_medico.* TO 'rol_medistock_admin' WITH GRANT OPTION;

-- B) Rol Operador: Lectura de catálogos, ejecución de SPs transaccionales e inserción en movimientos/lotes
GRANT SELECT ON control_material_medico.usuarios TO 'rol_medistock_operador';
GRANT SELECT ON control_material_medico.categorias TO 'rol_medistock_operador';
GRANT SELECT, INSERT, UPDATE ON control_material_medico.materiales TO 'rol_medistock_operador';
GRANT SELECT, INSERT, UPDATE ON control_material_medico.lotes TO 'rol_medistock_operador';
GRANT SELECT, INSERT ON control_material_medico.movimientos TO 'rol_medistock_operador';
GRANT EXECUTE ON PROCEDURE control_material_medico.sp_buscar_material_por_codigo TO 'rol_medistock_operador';
GRANT EXECUTE ON PROCEDURE control_material_medico.sp_registrar_movimiento TO 'rol_medistock_operador';
GRANT EXECUTE ON PROCEDURE control_material_medico.sp_obtener_stock_material TO 'rol_medistock_operador';
GRANT EXECUTE ON PROCEDURE control_material_medico.sp_registrar_lote_entrada TO 'rol_medistock_operador';
GRANT EXECUTE ON FUNCTION control_material_medico.fn_stock_disponible_material TO 'rol_medistock_operador';
GRANT EXECUTE ON FUNCTION control_material_medico.fn_dias_para_caducar TO 'rol_medistock_operador';

-- C) Rol Consulta: Solo lectura de catálogos y reportes + ejecución de búsqueda y funciones de consulta
GRANT SELECT ON control_material_medico.usuarios TO 'rol_medistock_consulta';
GRANT SELECT ON control_material_medico.categorias TO 'rol_medistock_consulta';
GRANT SELECT ON control_material_medico.materiales TO 'rol_medistock_consulta';
GRANT SELECT ON control_material_medico.lotes TO 'rol_medistock_consulta';
GRANT SELECT ON control_material_medico.movimientos TO 'rol_medistock_consulta';
GRANT EXECUTE ON PROCEDURE control_material_medico.sp_buscar_material_por_codigo TO 'rol_medistock_consulta';
GRANT EXECUTE ON PROCEDURE control_material_medico.sp_obtener_stock_material TO 'rol_medistock_consulta';
GRANT EXECUTE ON FUNCTION control_material_medico.fn_stock_disponible_material TO 'rol_medistock_consulta';
GRANT EXECUTE ON FUNCTION control_material_medico.fn_dias_para_caducar TO 'rol_medistock_consulta';

-- 4. Creación de Usuarios del Gestor MySQL y Asignación de Roles
CREATE USER 'medistock_admin'@'localhost' IDENTIFIED BY 'AdminMed2026!';
CREATE USER 'medistock_operador'@'localhost' IDENTIFIED BY 'OperMed2026!';
CREATE USER 'medistock_consulta'@'localhost' IDENTIFIED BY 'ConsMed2026!';

GRANT 'rol_medistock_admin' TO 'medistock_admin'@'localhost';
GRANT 'rol_medistock_operador' TO 'medistock_operador'@'localhost';
GRANT 'rol_medistock_consulta' TO 'medistock_consulta'@'localhost';

-- Activar rol por defecto al iniciar sesión cada usuario
SET DEFAULT ROLE 'rol_medistock_admin' TO 'medistock_admin'@'localhost';
SET DEFAULT ROLE 'rol_medistock_operador' TO 'medistock_operador'@'localhost';
SET DEFAULT ROLE 'rol_medistock_consulta' TO 'medistock_consulta'@'localhost';

FLUSH PRIVILEGES;

-- 5. Verificación de privilegios asignados
SHOW GRANTS FOR 'medistock_admin'@'localhost';
SHOW GRANTS FOR 'medistock_operador'@'localhost';
SHOW GRANTS FOR 'medistock_consulta'@'localhost';