using System;
using System.Collections.Generic;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class CategoriaItem
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public override string ToString() => Nombre;
    }

    public class CatalogoAuxiliarRepository
    {
        public List<CategoriaItem> ObtenerCategorias()
        {
            var lista = new List<CategoriaItem>();
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            const string sql = "SELECT id_categoria, nombre FROM categorias ORDER BY nombre ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new CategoriaItem
                {
                    IdCategoria = Convert.ToInt32(reader["id_categoria"]),
                    Nombre = reader["nombre"].ToString() ?? string.Empty
                });
            }

            return lista;
        }

        public (bool exito, string mensaje) RegistrarNuevoMaterial(Material material)
        {
            const string sql = @"
                INSERT INTO materiales (codigo_barras, nombre, descripcion, unidad_medida, id_categoria, stock_minimo)
                VALUES (@codigo, @nombre, @descripcion, @unidad, @id_categoria, @stock_minimo);";

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", material.CodigoBarras);
                cmd.Parameters.AddWithValue("@nombre", material.Nombre.Trim());
                cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(material.Descripcion) ? DBNull.Value : material.Descripcion.Trim());
                cmd.Parameters.AddWithValue("@unidad", material.UnidadMedida.Trim());
                cmd.Parameters.AddWithValue("@id_categoria", material.IdCategoria);
                cmd.Parameters.AddWithValue("@stock_minimo", material.StockMinimo);

                cmd.ExecuteNonQuery();
                return (true, "Material médico registrado correctamente en el catálogo.");
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1644) // SIGNAL SQLSTATE '45000' desde trg_validar_material_insert
                    return (false, ex.Message);
                if (ex.Number == 1062) // Duplicate entry en codigo_barras UNIQUE
                    return (false, "Ya existe un material registrado con ese código de barras.");

                return (false, $"Error de base de datos: {ex.Message}");
            }
        }
    }
}