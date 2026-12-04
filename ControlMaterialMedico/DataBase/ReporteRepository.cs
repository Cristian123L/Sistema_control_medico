using System;
using System.Data;
using MySqlConnector;

namespace ControlMaterialMedico.DataBase
{
    public class ReporteRepository
    {
        /// <summary>
        /// Reporte Avanzado 1 (Punto I): Materiales con mayor salida / consumo.
        /// Demuestra: JOIN de 5 tablas (movimientos, lotes, materiales, categorias, usuarios),
        /// GROUP BY, HAVING, funciones de agregación (SUM, COUNT) y subconsulta para porcentaje.
        /// </summary>
        public DataTable ObtenerMaterialesMayorConsumo()
        {
            const string sql = @"
                SELECT 
                    m.codigo_barras AS 'Código de Barras',
                    m.nombre AS 'Material Médico',
                    c.nombre AS 'Categoría',
                    m.unidad_medida AS 'Unidad',
                    COUNT(mov.id_movimiento) AS 'Total Surtidos',
                    SUM(mov.cantidad) AS 'Unidades Consumidas',
                    ROUND(
                        (SUM(mov.cantidad) * 100.0) / 
                        COALESCE((SELECT SUM(cantidad) FROM movimientos WHERE tipo = 'SALIDA'), 1), 
                    2) AS '% Consumo Total',
                    MAX(mov.fecha_movimiento) AS 'Última Salida',
                    SUBSTRING_INDEX(
                        GROUP_CONCAT(u.nombre_completo ORDER BY mov.fecha_movimiento DESC SEPARATOR ', '), 
                    ',', 1) AS 'Último Responsable'
                FROM movimientos mov
                INNER JOIN lotes l ON mov.id_lote = l.id_lote
                INNER JOIN materiales m ON l.id_material = m.id_material
                INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                INNER JOIN usuarios u ON mov.id_usuario = u.id_usuario
                WHERE mov.tipo = 'SALIDA'
                GROUP BY m.id_material, m.codigo_barras, m.nombre, c.nombre, m.unidad_medida
                HAVING SUM(mov.cantidad) > 0
                ORDER BY SUM(mov.cantidad) DESC;";

            return EjecutarConsulta(sql);
        }

        /// <summary>
        /// Reporte Avanzado 2A (Punto I): Materiales próximos a agotarse o sin stock vigente.
        /// Demuestra: JOIN de 3 tablas, GROUP BY, HAVING, COUNT y función fn_stock_disponible_material.
        /// </summary>
        public DataTable ObtenerMaterialesProximosAgotarse()
        {
            const string sql = @"
                SELECT 
                    m.codigo_barras AS 'Código de Barras',
                    m.nombre AS 'Material Médico',
                    c.nombre AS 'Categoría',
                    m.unidad_medida AS 'Unidad',
                    m.stock_minimo AS 'Stock Mínimo',
                    fn_stock_disponible_material(m.id_material) AS 'Stock Vigente',
                    (m.stock_minimo - fn_stock_disponible_material(m.id_material)) AS 'Déficit a Reponer',
                    COUNT(l.id_lote) AS 'Lotes Vigentes',
                    CASE 
                        WHEN fn_stock_disponible_material(m.id_material) = 0 THEN 'AGOTADO'
                        ELSE 'STOCK CRÍTICO'
                    END AS 'Prioridad'
                FROM materiales m
                INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                LEFT JOIN lotes l ON m.id_material = l.id_material AND l.fecha_caducidad >= CURDATE() AND l.cantidad_actual > 0
                WHERE m.activo = 1
                GROUP BY m.id_material, m.codigo_barras, m.nombre, c.nombre, m.unidad_medida, m.stock_minimo
                HAVING fn_stock_disponible_material(m.id_material) <= m.stock_minimo
                ORDER BY (m.stock_minimo - fn_stock_disponible_material(m.id_material)) DESC;";

            return EjecutarConsulta(sql);
        }

        /// <summary>
        /// Reporte Avanzado 2B (Punto I): Lotes caducados o próximos a caducar (<= 30 días).
        /// Demuestra: JOIN de 3 tablas y función almacenada fn_dias_para_caducar.
        /// </summary>
        public DataTable ObtenerLotesProximosCaducar()
        {
            const string sql = @"
                SELECT 
                    m.codigo_barras AS 'Código de Barras',
                    m.nombre AS 'Material Médico',
                    c.nombre AS 'Categoría',
                    l.numero_lote AS 'Número de Lote',
                    DATE_FORMAT(l.fecha_caducidad, '%Y-%m-%d') AS 'Fecha Caducidad',
                    fn_dias_para_caducar(l.fecha_caducidad) AS 'Días Restantes',
                    l.cantidad_actual AS 'Existencias en Riesgo',
                    CASE 
                        WHEN fn_dias_para_caducar(l.fecha_caducidad) < 0 THEN 'CADUCADO'
                        ELSE 'PRÓXIMO A CADUCAR'
                    END AS 'Estado Caducidad'
                FROM lotes l
                INNER JOIN materiales m ON l.id_material = m.id_material
                INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                WHERE l.cantidad_actual > 0
                  AND fn_dias_para_caducar(l.fecha_caducidad) <= 30
                ORDER BY l.fecha_caducidad ASC;";

            return EjecutarConsulta(sql);
        }

        /// <summary>
        /// Obtiene indicadores rápidos (KPIs) para las tarjetas superiores de FrmReportes.
        /// </summary>
        public (int totalSalidasUnidades, int materialesCriticos, int lotesEnRiesgo) ObtenerResumenKpis()
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            const string sql = @"
                SELECT 
                    COALESCE((SELECT SUM(cantidad) FROM movimientos WHERE tipo = 'SALIDA'), 0) AS total_salidas,
                    (SELECT COUNT(*) FROM materiales WHERE activo = 1 AND fn_stock_disponible_material(id_material) <= stock_minimo) AS mat_criticos,
                    (SELECT COUNT(*) FROM lotes WHERE cantidad_actual > 0 AND fn_dias_para_caducar(fecha_caducidad) <= 30) AS lotes_riesgo;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (
                    Convert.ToInt32(reader["total_salidas"]),
                    Convert.ToInt32(reader["mat_criticos"]),
                    Convert.ToInt32(reader["lotes_riesgo"])
                );
            }

            return (0, 0, 0);
        }

        private DataTable EjecutarConsulta(string sql)
        {
            var dt = new DataTable();
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }
    }
}