-- ============================================================================
-- SCRIPT 01: CREACIÓN DE BASE DE DATOS, TABLAS, RESTRICCIONES Y DATOS INICIALES
-- Proyecto: Sistema de Control de Material Médico (control_material_medico)
-- ============================================================================

DROP DATABASE IF EXISTS control_material_medico;
CREATE DATABASE control_material_medico
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE control_material_medico;

-- ----------------------------------------------------------------------------
-- 1. TABLA DE USUARIOS Y SEGURIDAD (Punto C)
-- ----------------------------------------------------------------------------
CREATE TABLE usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nombre_completo VARCHAR(100) NOT NULL,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash CHAR(64) NOT NULL, -- Hash SHA-256 en hexadecimal
    rol ENUM('ADMIN', 'OPERADOR', 'CONSULTA') NOT NULL DEFAULT 'CONSULTA',
    estado TINYINT(1) NOT NULL DEFAULT 1, -- 1 = Activo, 0 = Inactivo
    fecha_creacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_usuario_estado CHECK (estado IN (0, 1))
) ENGINE=InnoDB;

-- ----------------------------------------------------------------------------
-- 2. TABLA DE CATEGORÍAS DE MATERIAL MÉDICO
-- ----------------------------------------------------------------------------
CREATE TABLE categorias (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(80) NOT NULL UNIQUE,
    descripcion VARCHAR(200) NULL
) ENGINE=InnoDB;

-- ----------------------------------------------------------------------------
-- 3. TABLA MAESTRA DE MATERIALES (Catálogo + Código de Barras Único - Punto B)
-- ----------------------------------------------------------------------------
CREATE TABLE materiales (
    id_material INT AUTO_INCREMENT PRIMARY KEY,
    codigo_barras VARCHAR(50) NOT NULL UNIQUE, -- Evita duplicados por lector
    nombre VARCHAR(120) NOT NULL,
    descripcion VARCHAR(250) NULL,
    unidad_medida VARCHAR(30) NOT NULL DEFAULT 'Pieza', -- Caja, Pieza, Frasco, Paquete
    id_categoria INT NOT NULL,
    stock_minimo INT NOT NULL DEFAULT 10,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT fk_material_categoria FOREIGN KEY (id_categoria)
        REFERENCES categorias(id_categoria)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT chk_stock_minimo CHECK (stock_minimo >= 0)
) ENGINE=InnoDB;

-- ----------------------------------------------------------------------------
-- 4. TABLA DE LOTES Y CADUCIDADES (Control granular de existencias)
-- ----------------------------------------------------------------------------
CREATE TABLE lotes (
    id_lote INT AUTO_INCREMENT PRIMARY KEY,
    id_material INT NOT NULL,
    numero_lote VARCHAR(40) NOT NULL,
    fecha_caducidad DATE NOT NULL,
    cantidad_actual INT NOT NULL DEFAULT 0,
    fecha_registro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_lote_material FOREIGN KEY (id_material)
        REFERENCES materiales(id_material)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT uq_material_lote UNIQUE (id_material, numero_lote),
    CONSTRAINT chk_cantidad_lote CHECK (cantidad_actual >= 0)
) ENGINE=InnoDB;

-- ----------------------------------------------------------------------------
-- 5. TABLA DE MOVIMIENTOS (Historial transaccional de Entradas y Salidas)
-- ----------------------------------------------------------------------------
CREATE TABLE movimientos (
    id_movimiento INT AUTO_INCREMENT PRIMARY KEY,
    id_lote INT NOT NULL,
    id_usuario INT NOT NULL,
    tipo ENUM('ENTRADA', 'SALIDA') NOT NULL,
    cantidad INT NOT NULL,
    fecha_movimiento DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    motivo VARCHAR(150) NOT NULL,
    CONSTRAINT fk_movimiento_lote FOREIGN KEY (id_lote)
        REFERENCES lotes(id_lote)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT fk_movimiento_usuario FOREIGN KEY (id_usuario)
        REFERENCES usuarios(id_usuario)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT chk_cantidad_movimiento CHECK (cantidad > 0)
) ENGINE=InnoDB;

-- ----------------------------------------------------------------------------
-- 6. TABLA DE AUDITORÍA (Punto H)
-- ----------------------------------------------------------------------------
CREATE TABLE auditoria (
    id_auditoria INT AUTO_INCREMENT PRIMARY KEY,
    tabla_afectada VARCHAR(50) NOT NULL,
    operacion ENUM('INSERT', 'UPDATE', 'DELETE') NOT NULL,
    fecha_hora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    usuario_bd VARCHAR(100) NOT NULL,
    datos_anteriores TEXT NULL,
    datos_nuevos TEXT NULL
) ENGINE=InnoDB;

-- ============================================================================
-- POBLACIÓN DE DATOS DE PRUEBA (Punto A.7 y C)
-- ============================================================================

-- Usuarios con contraseñas cifradas con SHA-256:
-- admin    -> admin123
-- operador -> oper123
-- consulta -> cons123
INSERT INTO usuarios (nombre_completo, username, password_hash, rol, estado) VALUES
('Cristian Administrador', 'admin', SHA2('admin123', 256), 'ADMIN', 1),
('Enfermera Laura Gómez', 'operador', SHA2('oper123', 256), 'OPERADOR', 1),
('Dr. Carlos Mendoza', 'consulta', SHA2('cons123', 256), 'CONSULTA', 1),
('Usuario Inactivo Prueba', 'inactivo', SHA2('test123', 256), 'OPERADOR', 0);

-- Categorías médicas
INSERT INTO categorias (nombre, descripcion) VALUES
('Material de Curación', 'Gasas, vendas, apósitos, cintas micropore y algodón'),
('Insumos Desechables', 'Jeringas, guantes estériles, cubrebocas y catéteres'),
('Soluciones y Antisépticos', 'Alcohol etílico, clorhexidina, solución salina y yodopovidona'),
('Equipo de Diagnóstico', 'Termómetros digitales, oxímetros y tiras reactivas');

-- Materiales médicos (con códigos de barras estándar EAN-13 listos para lector físico)
INSERT INTO materiales (codigo_barras, nombre, descripcion, unidad_medida, id_categoria, stock_minimo) VALUES
('7501001000011', 'Gasa Estéril 10x10 cm (Paquete c/10)', 'Gasa de algodón absorbente tejido plano estéril', 'Paquete', 1, 20),
('7501001000028', 'Jeringa Desechable 5 ml con Aguja 21G', 'Jeringa estéril libre de pirógenos', 'Pieza', 2, 50),
('7501001000035', 'Guantes de Nitrilo Talla M (Caja c/100)', 'Guantes de exploración ambidiestros sin polvo', 'Caja', 2, 15),
('7501001000042', 'Alcohol Etílico 70% 1000 ml', 'Solución antiséptica uso externo', 'Frasco', 3, 12),
('7501001000059', 'Solución Salina Fisiológica 0.9% 500 ml', 'Cloruro de sodio inyectable intravenoso', 'Bolsa', 3, 25),
('7501001000066', 'Catéter Venoso Periférico 20G', 'Catéter radiopaco de poliuretano', 'Pieza', 2, 30);

-- Lotes con fechas relativas a CURDATE() para demostrar:
-- 1) Lotes vigentes, 2) Próximos a caducar (< 30 días), 3) Lote caducado (para probar trigger), 4) Stock bajo
INSERT INTO lotes (id_material, numero_lote, fecha_caducidad, cantidad_actual) VALUES
(1, 'LOT-GAS-2026A', DATE_ADD(CURDATE(), INTERVAL 180 DAY), 45),
(1, 'LOT-GAS-2026B', DATE_ADD(CURDATE(), INTERVAL 15 DAY), 10),   -- Próximo a caducar
(2, 'LOT-JER-2026A', DATE_ADD(CURDATE(), INTERVAL 365 DAY), 35),   -- Stock total (35) < stock_minimo (50) -> Alerta reposición
(3, 'LOT-GUA-2026A', DATE_ADD(CURDATE(), INTERVAL 240 DAY), 8),    -- Stock total (8) < stock_minimo (15) -> Alerta reposición
(4, 'LOT-ALC-2026A', DATE_ADD(CURDATE(), INTERVAL 400 DAY), 25),
(5, 'LOT-SAL-2025X', DATE_SUB(CURDATE(), INTERVAL 10 DAY), 12),    -- Lote CADUCADO (para validar bloqueo en salida)
(5, 'LOT-SAL-2026B', DATE_ADD(CURDATE(), INTERVAL 120 DAY), 30),
(6, 'LOT-CAT-2026A', DATE_ADD(CURDATE(), INTERVAL 20 DAY), 18);    -- Stock bajo y próximo a caducar

-- Movimientos iniciales de historial
INSERT INTO movimientos (id_lote, id_usuario, tipo, cantidad, fecha_movimiento, motivo) VALUES
(1, 1, 'ENTRADA', 50, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Abastecimiento inicial de almacén'),
(1, 2, 'SALIDA', 5, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Surtido a área de Urgencias'),
(3, 1, 'ENTRADA', 60, DATE_SUB(NOW(), INTERVAL 10 DAY), 'Compra proveedor médico'),
(3, 2, 'SALIDA', 25, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Consumo en Consulta Externa'),
(4, 2, 'SALIDA', 7, NOW(), 'Entrega a Quirófano');