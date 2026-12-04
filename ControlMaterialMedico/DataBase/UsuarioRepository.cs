using System;
using System.Collections.Generic;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class UsuarioRepository
    {
        public Usuario? ValidarLogin(string username, string passwordHash)
        {
            const string sql = @"
                SELECT id_usuario, nombre_completo, username, password_hash, rol, estado, fecha_creacion
                FROM usuarios
                WHERE username = @username
                  AND password_hash = @password_hash
                  AND estado = 1
                LIMIT 1;";

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username.Trim());
            cmd.Parameters.AddWithValue("@password_hash", passwordHash);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    IdUsuario = reader.GetInt32("id_usuario"),
                    NombreCompleto = reader.GetString("nombre_completo"),
                    Username = reader.GetString("username"),
                    PasswordHash = reader.GetString("password_hash"),
                    Rol = reader.GetString("rol"),
                    Estado = reader.GetBoolean("estado"),
                    FechaCreacion = reader.GetDateTime("fecha_creacion")
                };
            }

            return null;
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            const string sql = @"
                SELECT id_usuario, nombre_completo, username, rol, estado, fecha_creacion
                FROM usuarios
                ORDER BY id_usuario ASC;";

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = reader.GetInt32("id_usuario"),
                    NombreCompleto = reader.GetString("nombre_completo"),
                    Username = reader.GetString("username"),
                    Rol = reader.GetString("rol"),
                    Estado = reader.GetBoolean("estado"),
                    FechaCreacion = reader.GetDateTime("fecha_creacion")
                });
            }

            return lista;
        }

        public bool RegistrarUsuario(Usuario usuario, out string error)
        {
            error = string.Empty;
            const string sql = @"
                INSERT INTO usuarios (nombre_completo, username, password_hash, rol, estado)
                VALUES (@nombre, @username, @hash, @rol, @estado);";

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nombre", usuario.NombreCompleto.Trim());
                cmd.Parameters.AddWithValue("@username", usuario.Username.Trim());
                cmd.Parameters.AddWithValue("@hash", usuario.PasswordHash);
                cmd.Parameters.AddWithValue("@rol", usuario.Rol);
                cmd.Parameters.AddWithValue("@estado", usuario.Estado ? 1 : 0);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex)
            {
                error = ex.Number == 1062
                    ? "El nombre de usuario ya existe. Elige otro."
                    : ex.Message;
                return false;
            }
        }

        public bool CambiarEstado(int idUsuario, bool nuevoEstado, out string error)
        {
            error = string.Empty;
            const string sql = "UPDATE usuarios SET estado = @estado WHERE id_usuario = @id;";

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@estado", nuevoEstado ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", idUsuario);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}