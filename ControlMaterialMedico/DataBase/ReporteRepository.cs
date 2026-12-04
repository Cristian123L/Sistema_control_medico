using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class ReporteRepository
    {
        /// <summary>
        /// Reporte Avanzado 1 (Punto I): Materiales próximos a agotarse.
        /// Demuestra: JOIN de 3 tablas, GROUP BY, SUM, COALESCE, HAVING y función almacenada.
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
                    fn_stock_disponible_material(m.id_material) AS 'Stock Vigente Actual',
                    (m.stock_minimo - fn_stock_disponible_material(m.id_material)) AS 'Déficit a Reponer',
                    COUNT(l.id_lote) AS 'Lotes Activos'
                FROM materiales m
                INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                LEFT JOIN lotes l ON m.id_material = l.id_material AND l.fecha_caducidad >= CURDATE()
                WHERE m.activo = 1
                GROUP BY m.id_material, m.codigo_barras, m.nombre, c.nombre, m.unidad_medida, m.stock_minimo
                HAVING fn_stock_disponible_material(m.id_material) <= m.stock_minimo
                ORDER BY (m.stock_minimo - fn_stock_disponible_material(m.id_material)) DESC;";

            return EjecutarDataTable(sql);
        }

        /// <summary>
        /// Reporte Avanzado 2 (Punto I): Ranking de materiales con mayor consumo (SALIDAS).
        /// Demuestra: JOIN de 4 tablas, GROUP BY, SUM, COUNT y subconsulta para porcentaje.
        /// </summary>
        public DataTable ObtenerMaterialesMayorConsumo()
        {
            const string sql = @"
                SELECT 
                    m.codigo_barras AS 'Código',
                    m.nombre AS 'Material Médico',
                    c.nombre AS 'Categoría',
                    COUNT(mov.id_movimiento) AS 'Total Surtidos',
                    SUM(mov.cantidad) AS 'Unidades Consumidas',
                    ROUND(
                        (SUM(mov.cantidad) * 100.0) / 
                        COALESCE((SELECT SUM(cantidad) FROM movimientos WHERE tipo = 'SALIDA'), 1), 
                    2) AS '% del Consumo Total'
                FROM movimientos mov
                INNER JOIN lotes l ON mov.id_lote = l.id_lote
                INNER JOIN materiales m ON l.id_material = m.id_material
                INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                WHERE mov.tipo = 'SALIDA'
                GROUP BY m.id_material, m.codigo_barras, m.nombre, c.nombre
                HAVING SUM(mov.cantidad) > 0
                ORDER BY SUM(mov.cantidad) DESC;";

            return EjecutarDataTable(sql);
        }

        /// <summary>
        /// Reporte 3: Control de lotes y caducidades (vigentes, próximos a vencer y caducados).
        /// </summary>
        public DataTable ObtenerReporteCaducidades()
        {
            const string sql = @"
                SELECT 
                    m.codigo_barras AS 'Código',
                    m.nombre AS 'Material',
                    l.numero_lote AS 'Lote',
                    l.fecha_caducidad AS 'Fecha Caducidad',
                    fn_dias_para_caducar(l.fecha_caducidad) AS 'Días Restantes',
                    l.cantidad_actual AS 'Existencias',
                    CASE 
                        WHEN fn_dias_para_caducar(l.fecha_caducidad) < 0 THEN 'CADUCADO'
                        WHEN fn_dias_para_caducar(l.fecha_caducidad) <= 30 THEN 'PRÓXIMO A CADUCAR'
                        ELSE 'VIGENTE'
                    END AS 'Estado'
                FROM lotes l
                INNER JOIN materiales m ON l.id_material = m.id_material
                WHERE l.cantidad_actual > 0
                ORDER BY l.fecha_caducidad ASC;";

            return EjecutarDataTable(sql);
        }

        /// <summary>
        /// Consulta la bitácora generada automáticamente por los triggers de auditoría (Punto H).
        /// </summary>
        public List<Auditoria> ObtenerAuditoriaReciente()
        {
            var lista = new List<Auditoria>();
            const string sql = @"
                SELECT id_auditoria, tabla_afectada, operacion, fecha_hora, usuario_bd, datos_anteriores, datos_nuevos
                FROM auditoria
                ORDER BY id_auditoria DESC
                LIMIT 100;";

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Auditoria
                {
                    IdAuditoria = reader.GetInt32("id_auditoria"),
                    TablaAfectada = reader.GetString("tabla_afectada"),
                    Operacion = reader.GetString("operacion"),
                    FechaHora = reader.GetDateTime("fecha_hora"),
                    UsuarioBd = reader.GetString("usuario_bd"),
                    DatosAnteriores = reader.IsDBNull("datos_anteriores") ? null : reader.GetString("datos_anteriores"),
                    DatosNuevos = reader.IsDBNull("datos_nuevos") ? null : reader.GetString("datos_nuevos")
                });
            }

            return lista;
        }

        private DataTable EjecutarDataTable(string sql)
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