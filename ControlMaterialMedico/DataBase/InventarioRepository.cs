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
        /// Ejecuta sp_buscar_material_por_codigo al escanear con el lector físico.
        /// Devuelve la información del material y la lista de sus lotes ordenados por FEFO.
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
                if (material == null)
                {
                    material = new Material
                    {
                        IdMaterial = reader.GetInt32("id_material"),
                        CodigoBarras = reader.GetString("codigo_barras"),
                        Nombre = reader.GetString("material"),
                        Descripcion = reader.IsDBNull("descripcion") ? string.Empty : reader.GetString("descripcion"),
                        UnidadMedida = reader.GetString("unidad_medida"),
                        NombreCategoria = reader.GetString("categoria"),
                        StockMinimo = reader.GetInt32("stock_minimo"),
                        StockTotalVigente = reader.GetInt32("stock_total_vigente")
                    };
                }

                if (!reader.IsDBNull("id_lote"))
                {
                    lotes.Add(new Lote
                    {
                        IdLote = reader.GetInt32("id_lote"),
                        IdMaterial = material.IdMaterial,
                        NombreMaterial = material.Nombre,
                        CodigoBarras = material.CodigoBarras,
                        NumeroLote = reader.GetString("numero_lote"),
                        FechaCaducidad = reader.GetDateTime("fecha_caducidad"),
                        DiasParaCaducar = reader.GetInt32("dias_para_caducar"),
                        CantidadActual = reader.GetInt32("cantidad_lote")
                    });
                }
            }

            return (material, lotes);
        }

        /// <summary>
        /// Ejecuta sp_registrar_movimiento (con START TRANSACTION / COMMIT / ROLLBACK)
        /// y lee los parámetros OUT p_exito y p_mensaje.
        /// </summary>
        public (bool exito, string mensaje) RegistrarMovimiento(
            int idLote, int idUsuario, string tipo, int cantidad, string motivo)
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand("sp_registrar_movimiento", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_id_lote", idLote);
            cmd.Parameters.AddWithValue("p_id_usuario", idUsuario);
            cmd.Parameters.AddWithValue("p_tipo", tipo.ToUpperInvariant());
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
            string mensaje = paramMensaje.Value?.ToString() ?? "Sin respuesta del servidor.";

            return (exito, mensaje);
        }

        /// <summary>
        /// Ejecuta sp_registrar_lote_entrada para dar de alta un lote nuevo o sumar existencias.
        /// </summary>
        public (bool exito, string mensaje) RegistrarLoteEntrada(
            int idMaterial, string numeroLote, DateTime fechaCaducidad, int cantidad, int idUsuario)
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
            string mensaje = paramMensaje.Value?.ToString() ?? "Sin respuesta del servidor.";

            return (exito, mensaje);
        }

        /// <summary>
        /// Ejecuta sp_obtener_stock_material con parámetro OUT respaldado por fn_stock_disponible_material.
        /// </summary>
        public int ObtenerStockVigente(int idMaterial)
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand("sp_obtener_stock_material", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("p_id_material", idMaterial);
            var paramStock = new MySqlParameter("p_stock_disponible", MySqlDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(paramStock);

            cmd.ExecuteNonQuery();
            return paramStock.Value != DBNull.Value ? Convert.ToInt32(paramStock.Value) : 0;
        }

        public List<Material> ListarCatalogoMateriales()
        {
            var lista = new List<Material>();
            const string sql = @"
                SELECT 
                    m.id_material,
                    m.codigo_barras,
                    m.nombre,
                    m.descripcion,
                    m.unidad_medida,
                    m.id_categoria,
                    c.nombre AS categoria,
                    m.stock_minimo,
                    fn_stock_disponible_material(m.id_material) AS stock_total_vigente
                FROM materiales m
                INNER JOIN categorias c ON m.id_categoria = c.id_categoria
                WHERE m.activo = 1
                ORDER BY m.nombre ASC;";

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Material
                {
                    IdMaterial = reader.GetInt32("id_material"),
                    CodigoBarras = reader.GetString("codigo_barras"),
                    Nombre = reader.GetString("nombre"),
                    Descripcion = reader.IsDBNull("descripcion") ? string.Empty : reader.GetString("descripcion"),
                    UnidadMedida = reader.GetString("unidad_medida"),
                    IdCategoria = reader.GetInt32("id_categoria"),
                    NombreCategoria = reader.GetString("categoria"),
                    StockMinimo = reader.GetInt32("stock_minimo"),
                    StockTotalVigente = reader.GetInt32("stock_total_vigente")
                });
            }

            return lista;
        }

        public bool RegistrarNuevoMaterial(Material mat, out string error)
        {
            error = string.Empty;
            const string sql = @"
                INSERT INTO materiales (codigo_barras, nombre, descripcion, unidad_medida, id_categoria, stock_minimo)
                VALUES (@codigo, @nombre, @desc, @unidad, @cat, @min);";

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", mat.CodigoBarras);
                cmd.Parameters.AddWithValue("@nombre", mat.Nombre.Trim());
                cmd.Parameters.AddWithValue("@desc", (object?)mat.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@unidad", mat.UnidadMedida);
                cmd.Parameters.AddWithValue("@cat", mat.IdCategoria);
                cmd.Parameters.AddWithValue("@min", mat.StockMinimo);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex)
            {
                // 1644 = SIGNAL SQLSTATE '45000' desde el trigger trg_validar_material_insert
                if (ex.Number == 1644)
                    error = ex.Message;
                else if (ex.Number == 1062)
                    error = "Ya existe un material registrado con ese código de barras.";
                else
                    error = ex.Message;

                return false;
            }
        }
    }
}