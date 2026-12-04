using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class InventarioRepository
    {
        /// <summary>
        /// Llama a sp_buscar_material_por_codigo (ideal para el evento KeyDown del lector de barras).
        /// Devuelve los datos del material y la lista de sus lotes ordenados por caducidad (FEFO).
        /// </summary>
        public (Material? material, List<Lote> lotes) BuscarPorCodigoBarras(string codigoBarras)
        {
            Material? material = null;
            var lotes = new List<Lote>();

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand("sp_buscar_material_por_codigo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_codigo_barras", codigoBarras.Trim());

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Llenamos los datos maestros del material una sola vez
                if (material == null)
                {
                    material = new Material
                    {
                        IdMaterial = Convert.ToInt32(reader["id_material"]),
                        CodigoBarras = reader["codigo_barras"].ToString() ?? string.Empty,
                        Nombre = reader["material"].ToString() ?? string.Empty,
                        Descripcion = reader["descripcion"] == DBNull.Value ? string.Empty : reader["descripcion"].ToString(),
                        UnidadMedida = reader["unidad_medida"].ToString() ?? "Pieza",
                        NombreCategoria = reader["categoria"].ToString() ?? string.Empty,
                        StockMinimo = Convert.ToInt32(reader["stock_minimo"]),
                        StockTotalVigente = Convert.ToInt32(reader["stock_total_vigente"])
                    };
                }

                // Como el SP usa LEFT JOIN, verificamos si el material ya tiene lotes registrados
                if (reader["id_lote"] != DBNull.Value)
                {
                    lotes.Add(new Lote
                    {
                        IdLote = Convert.ToInt32(reader["id_lote"]),
                        IdMaterial = material.IdMaterial,
                        NombreMaterial = material.Nombre,
                        CodigoBarras = material.CodigoBarras,
                        NumeroLote = reader["numero_lote"].ToString() ?? string.Empty,
                        FechaCaducidad = Convert.ToDateTime(reader["fecha_caducidad"]),
                        DiasParaCaducar = Convert.ToInt32(reader["dias_para_caducar"]),
                        CantidadActual = Convert.ToInt32(reader["cantidad_lote"])
                    });
                }
            }

            return (material, lotes);
        }

        /// <summary>
        /// Ejecuta sp_registrar_movimiento con transacción explícita y captura los parámetros OUT.
        /// </summary>
        public (bool exito, string mensaje) RegistrarMovimiento(int idLote, int idUsuario, string tipo, int cantidad, string motivo)
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand("sp_registrar_movimiento", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_id_lote", idLote);
            cmd.Parameters.AddWithValue("p_id_usuario", idUsuario);
            cmd.Parameters.AddWithValue("p_tipo", tipo.ToUpper()); // 'ENTRADA' o 'SALIDA'
            cmd.Parameters.AddWithValue("p_cantidad", cantidad);
            cmd.Parameters.AddWithValue("p_motivo", motivo.Trim());

            var paramExito = new MySqlParameter("p_exito", MySqlDbType.Byte)
            {
                Direction = ParameterDirection.Output
            };
            var paramMensaje = new MySqlParameter("p_mensaje", MySqlDbType.VarChar, 200)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(paramExito);
            cmd.Parameters.Add(paramMensaje);

            cmd.ExecuteNonQuery();

            bool exito = Convert.ToInt32(paramExito.Value) == 1;
            string mensaje = paramMensaje.Value?.ToString() ?? "Operación finalizada.";

            return (exito, mensaje);
        }

        /// <summary>
        /// Ejecuta sp_registrar_lote_entrada para dar de alta un lote nuevo o sumar stock a uno existente.
        /// </summary>
        public (bool exito, string mensaje) RegistrarLoteEntrada(int idMaterial, string numeroLote, DateTime fechaCaducidad, int cantidad, int idUsuario)
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand("sp_registrar_lote_entrada", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_id_material", idMaterial);
            cmd.Parameters.AddWithValue("p_numero_lote", numeroLote.Trim());
            cmd.Parameters.AddWithValue("p_fecha_caducidad", fechaCaducidad.Date);
            cmd.Parameters.AddWithValue("p_cantidad", cantidad);
            cmd.Parameters.AddWithValue("p_id_usuario", idUsuario);

            var paramExito = new MySqlParameter("p_exito", MySqlDbType.Byte)
            {
                Direction = ParameterDirection.Output
            };
            var paramMensaje = new MySqlParameter("p_mensaje", MySqlDbType.VarChar, 200)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(paramExito);
            cmd.Parameters.Add(paramMensaje);

            cmd.ExecuteNonQuery();

            bool exito = Convert.ToInt32(paramExito.Value) == 1;
            string mensaje = paramMensaje.Value?.ToString() ?? "Lote procesado.";

            return (exito, mensaje);
        }

        /// <summary>
        /// Lista el catálogo completo con su stock vigente calculado por fn_stock_disponible_material.
        /// </summary>
        public List<Material> ObtenerCatalogoMateriales()
        {
            var lista = new List<Material>();
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = @"SELECT m.id_material, m.codigo_barras, m.nombre, m.descripcion, 
                                    m.unidad_medida, m.id_categoria, c.nombre AS categoria, 
                                    m.stock_minimo, m.activo,
                                    fn_stock_disponible_material(m.id_material) AS stock_vigente
                             FROM materiales m
                             INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                             WHERE m.activo = 1
                             ORDER BY m.nombre ASC;";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Material
                {
                    IdMaterial = Convert.ToInt32(reader["id_material"]),
                    CodigoBarras = reader["codigo_barras"].ToString() ?? string.Empty,
                    Nombre = reader["nombre"].ToString() ?? string.Empty,
                    Descripcion = reader["descripcion"] == DBNull.Value ? string.Empty : reader["descripcion"].ToString(),
                    UnidadMedida = reader["unidad_medida"].ToString() ?? "Pieza",
                    IdCategoria = Convert.ToInt32(reader["id_categoria"]),
                    NombreCategoria = reader["categoria"].ToString() ?? string.Empty,
                    StockMinimo = Convert.ToInt32(reader["stock_minimo"]),
                    Activo = Convert.ToBoolean(reader["activo"]),
                    StockTotalVigente = Convert.ToInt32(reader["stock_vigente"])
                });
            }

            return lista;
        }
    }
}