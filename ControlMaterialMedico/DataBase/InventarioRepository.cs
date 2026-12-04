using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class InventarioRepository
    {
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
            cmd.Parameters.AddWithValue("p_tipo", tipo.ToUpper()); 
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
        public void ActualizarMaterial(Material material)
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = @"UPDATE materiales 
                     SET codigo_barras = @codigo,
                         nombre = @nombre,
                         id_categoria = @idCategoria,
                         unidad_medida = @unidad,
                         stock_minimo = @stockMinimo
                     WHERE id_material = @idMaterial;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@idMaterial", material.IdMaterial);
            cmd.Parameters.AddWithValue("@codigo", material.CodigoBarras.Trim());
            cmd.Parameters.AddWithValue("@nombre", material.Nombre.Trim());
            cmd.Parameters.AddWithValue("@idCategoria", material.IdCategoria);
            cmd.Parameters.AddWithValue("@unidad", material.UnidadMedida.Trim());
            cmd.Parameters.AddWithValue("@stockMinimo", material.StockMinimo);

            cmd.ExecuteNonQuery();
        }

        public void EliminarMaterial(int idMaterial)
        {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = "DELETE FROM materiales WHERE id_material = @idMaterial;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@idMaterial", idMaterial);

            cmd.ExecuteNonQuery();
        }
    }
}