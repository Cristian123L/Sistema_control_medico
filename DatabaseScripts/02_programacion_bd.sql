-- ============================================================================
-- SCRIPT 02: FUNCIONES, TRIGGERS DE VALIDACIÓN/AUDITORÍA Y PROCEDIMIENTOS
-- Proyecto: Sistema de Control de Material Médico (control_material_medico)
-- ============================================================================

USE control_material_medico;

DELIMITER $$

-- ============================================================================
-- 1. FUNCIONES ALMACENADAS (Punto F - Mínimo 2)
-- ============================================================================

-- Función 1: Calcula el stock vigente disponible de un material (excluye lotes caducados)
DROP FUNCTION IF EXISTS fn_stock_disponible_material$$
CREATE FUNCTION fn_stock_disponible_material(p_id_material INT)
RETURNS INT
DETERMINISTIC
READS SQL DATA
BEGIN
    DECLARE v_total INT DEFAULT 0;

    SELECT COALESCE(SUM(cantidad_actual), 0)
    INTO v_total
    FROM lotes
    WHERE id_material = p_id_material
      AND fecha_caducidad >= CURDATE();

    RETURN v_total;
END$$

-- Función 2: Calcula los días restantes para que caduque un lote (negativo si ya caducó)
DROP FUNCTION IF EXISTS fn_dias_para_caducar$$
CREATE FUNCTION fn_dias_para_caducar(p_fecha_caducidad DATE)
RETURNS INT
DETERMINISTIC
NO SQL
BEGIN
    RETURN DATEDIFF(p_fecha_caducidad, CURDATE());
END$$

-- ============================================================================
-- 2. TRIGGERS DE VALIDACIÓN (Punto G - Mínimo 2)
-- ============================================================================

-- Trigger de Validación 1: Impide salidas sin stock suficiente o de lotes ya caducados
DROP TRIGGER IF EXISTS trg_validar_movimiento_salida$$
CREATE TRIGGER trg_validar_movimiento_salida
BEFORE INSERT ON movimientos
FOR EACH ROW
BEGIN
    DECLARE v_stock_lote INT;
    DECLARE v_caducidad DATE;

    IF NEW.cantidad <= 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'La cantidad del movimiento debe ser mayor a cero.';
    END IF;

    IF NEW.tipo = 'SALIDA' THEN
        SELECT cantidad_actual, fecha_caducidad
        INTO v_stock_lote, v_caducidad
        FROM lotes
        WHERE id_lote = NEW.id_lote;

        IF v_caducidad < CURDATE() THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Operación bloqueada: No se puede dar salida a un lote caducado.';
        END IF;

        IF v_stock_lote < NEW.cantidad THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Operación bloqueada: Existencias insuficientes en el lote seleccionado.';
        END IF;
    END IF;
END$$

-- Trigger de Validación 2: Impide registrar materiales con código de barras vacío o stock negativo
DROP TRIGGER IF EXISTS trg_validar_material_insert$$
CREATE TRIGGER trg_validar_material_insert
BEFORE INSERT ON materiales
FOR EACH ROW
BEGIN
    IF NEW.codigo_barras IS NULL OR TRIM(NEW.codigo_barras) = '' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Error de integridad: El código de barras no puede estar vacío.';
    END IF;

    IF NEW.stock_minimo < 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Error de integridad: El stock mínimo no puede ser negativo.';
    END IF;

    SET NEW.codigo_barras = TRIM(NEW.codigo_barras);
END$$

-- ============================================================================
-- 3. TRIGGERS DE AUDITORÍA (Punto H - Mínimo 2)
-- ============================================================================

-- Trigger de Auditoría 1: Registra cambios de existencias o caducidad en la tabla lotes
DROP TRIGGER IF EXISTS trg_auditoria_lotes_update$$
CREATE TRIGGER trg_auditoria_lotes_update
AFTER UPDATE ON lotes
FOR EACH ROW
BEGIN
    IF OLD.cantidad_actual <> NEW.cantidad_actual OR OLD.fecha_caducidad <> NEW.fecha_caducidad THEN
        INSERT INTO auditoria (
            tabla_afectada,
            operacion,
            fecha_hora,
            usuario_bd,
            datos_anteriores,
            datos_nuevos
        )
        VALUES (
            'lotes',
            'UPDATE',
            NOW(),
            USER(),
            CONCAT('id_lote=', OLD.id_lote, ', lote=', OLD.numero_lote, ', cant=', OLD.cantidad_actual, ', cad=', OLD.fecha_caducidad),
            CONCAT('id_lote=', NEW.id_lote, ', lote=', NEW.numero_lote, ', cant=', NEW.cantidad_actual, ', cad=', NEW.fecha_caducidad)
        );
    END IF;
END$$

-- Trigger de Auditoría 2: Registra inserciones y eliminaciones en el catálogo de materiales
DROP TRIGGER IF EXISTS trg_auditoria_materiales_insert$$
CREATE TRIGGER trg_auditoria_materiales_insert
AFTER INSERT ON materiales
FOR EACH ROW
BEGIN
    INSERT INTO auditoria (
        tabla_afectada,
        operacion,
        fecha_hora,
        usuario_bd,
        datos_anteriores,
        datos_nuevos
    )
    VALUES (
        'materiales',
        'INSERT',
        NOW(),
        USER(),
        NULL,
        CONCAT('id=', NEW.id_material, ', codigo=', NEW.codigo_barras, ', nombre=', NEW.nombre, ', min=', NEW.stock_minimo)
    );
END$$

DROP TRIGGER IF EXISTS trg_auditoria_materiales_delete$$
CREATE TRIGGER trg_auditoria_materiales_delete
AFTER DELETE ON materiales
FOR EACH ROW
BEGIN
    INSERT INTO auditoria (
        tabla_afectada,
        operacion,
        fecha_hora,
        usuario_bd,
        datos_anteriores,
        datos_nuevos
    )
    VALUES (
        'materiales',
        'DELETE',
        NOW(),
        USER(),
        CONCAT('id=', OLD.id_material, ', codigo=', OLD.codigo_barras, ', nombre=', OLD.nombre),
        NULL
    );
END$$

-- ============================================================================
-- 4. PROCEDIMIENTOS ALMACENADOS Y TRANSACCIONES (Puntos D y E)
-- ============================================================================

-- SP 1: Buscar material y sus lotes disponibles por código de barras (Lector físico)
-- Ordena los lotes bajo criterio FEFO (First Expired, First Out)
DROP PROCEDURE IF EXISTS sp_buscar_material_por_codigo$$
CREATE PROCEDURE sp_buscar_material_por_codigo(
    IN p_codigo_barras VARCHAR(50)
)
BEGIN
    SELECT 
        m.id_material,
        m.codigo_barras,
        m.nombre AS material,
        m.descripcion,
        m.unidad_medida,
        c.nombre AS categoria,
        m.stock_minimo,
        fn_stock_disponible_material(m.id_material) AS stock_total_vigente,
        l.id_lote,
        l.numero_lote,
        l.fecha_caducidad,
        fn_dias_para_caducar(l.fecha_caducidad) AS dias_para_caducar,
        l.cantidad_actual AS cantidad_lote
    FROM materiales m
    INNER JOIN categorias c ON m.id_categoria = c.id_categoria
    LEFT JOIN lotes l ON m.id_material = l.id_material
    WHERE m.codigo_barras = TRIM(p_codigo_barras)
      AND m.activo = 1
    ORDER BY l.fecha_caducidad ASC;
END$$

-- SP 2: Registrar entrada o salida con TRANSACCIÓN EXPLÍCITA (START TRANSACTION / COMMIT / ROLLBACK)
-- y parámetros OUT para devolver el resultado exacto a C#
DROP PROCEDURE IF EXISTS sp_registrar_movimiento$$
CREATE PROCEDURE sp_registrar_movimiento(
    IN p_id_lote INT,
    IN p_id_usuario INT,
    IN p_tipo VARCHAR(10),
    IN p_cantidad INT,
    IN p_motivo VARCHAR(150),
    OUT p_exito TINYINT(1),
    OUT p_mensaje VARCHAR(200)
)
BEGIN
    -- Manejador de errores SQL (captura también los SIGNAL '45000' de los triggers)
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        GET DIAGNOSTICS CONDITION 1 p_mensaje = MESSAGE_TEXT;
        ROLLBACK;
        SET p_exito = 0;
    END;

    SET p_exito = 0;
    SET p_mensaje = '';

    START TRANSACTION;

    -- 1. Insertar registro en movimientos (aquí se dispara trg_validar_movimiento_salida)
    INSERT INTO movimientos (id_lote, id_usuario, tipo, cantidad, fecha_movimiento, motivo)
    VALUES (p_id_lote, p_id_usuario, p_tipo, p_cantidad, NOW(), p_motivo);

    -- 2. Actualizar existencias del lote correspondiente (aquí se dispara trg_auditoria_lotes_update)
    IF p_tipo = 'ENTRADA' THEN
        UPDATE lotes
        SET cantidad_actual = cantidad_actual + p_cantidad
        WHERE id_lote = p_id_lote;
    ELSEIF p_tipo = 'SALIDA' THEN
        UPDATE lotes
        SET cantidad_actual = cantidad_actual - p_cantidad
        WHERE id_lote = p_id_lote;
    ELSE
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Tipo de movimiento inválido. Use ENTRADA o SALIDA.';
    END IF;

    COMMIT;
    SET p_exito = 1;
    SET p_mensaje = CONCAT('Movimiento de ', p_tipo, ' registrado correctamente.');
END$$

-- SP 3: Obtener el stock total vigente de un material mediante parámetro OUT usando la función almacenada
DROP PROCEDURE IF EXISTS sp_obtener_stock_material$$
CREATE PROCEDURE sp_obtener_stock_material(
    IN p_id_material INT,
    OUT p_stock_disponible INT
)
BEGIN
    SET p_stock_disponible = fn_stock_disponible_material(p_id_material);
END$$

-- SP 4: Registrar un nuevo lote o sumar existencias si el número de lote ya existe para ese material
DROP PROCEDURE IF EXISTS sp_registrar_lote_entrada$$
CREATE PROCEDURE sp_registrar_lote_entrada(
    IN p_id_material INT,
    IN p_numero_lote VARCHAR(40),
    IN p_fecha_caducidad DATE,
    IN p_cantidad INT,
    IN p_id_usuario INT,
    OUT p_exito TINYINT(1),
    OUT p_mensaje VARCHAR(200)
)
BEGIN
    DECLARE v_id_lote INT DEFAULT NULL;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        GET DIAGNOSTICS CONDITION 1 p_mensaje = MESSAGE_TEXT;
        ROLLBACK;
        SET p_exito = 0;
    END;

    START TRANSACTION;

    SELECT id_lote INTO v_id_lote
    FROM lotes
    WHERE id_material = p_id_material AND numero_lote = TRIM(p_numero_lote)
    LIMIT 1;

    IF v_id_lote IS NULL THEN
        INSERT INTO lotes (id_material, numero_lote, fecha_caducidad, cantidad_actual)
        VALUES (p_id_material, TRIM(p_numero_lote), p_fecha_caducidad, p_cantidad);
        SET v_id_lote = LAST_INSERT_ID();
    ELSE
        UPDATE lotes
        SET cantidad_actual = cantidad_actual + p_cantidad,
            fecha_caducidad = p_fecha_caducidad
        WHERE id_lote = v_id_lote;
    END IF;

    INSERT INTO movimientos (id_lote, id_usuario, tipo, cantidad, fecha_movimiento, motivo)
    VALUES (v_id_lote, p_id_usuario, 'ENTRADA', p_cantidad, NOW(), CONCAT('Ingreso de lote ', TRIM(p_numero_lote)));

    COMMIT;
    SET p_exito = 1;
    SET p_mensaje = 'Lote y entrada de inventario registrados con éxito.';
END$$

DELIMITER ;