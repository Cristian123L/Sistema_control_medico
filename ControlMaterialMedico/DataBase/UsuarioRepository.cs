using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class UsuarioRepository
    {
        public Usuario? ValidarLogin(string username, string passwordHash, out string mensajeError)
        {
            mensajeError = string.Empty;

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = @"SELECT id_usuario, nombre_completo, username, password_hash, rol, estado, fecha_creacion
                             FROM usuarios
                             WHERE username = @username AND password_hash = @hash
                             LIMIT 1;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", username.Trim());
            cmd.Parameters.AddWithValue("@hash", passwordHash);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                mensajeError = "Usuario o contraseña incorrectos.";
                return null;
            }

            bool activo = Convert.ToBoolean(reader["estado"]);
            if (!activo)
            {
                mensajeError = "Esta cuenta se encuentra desactivada. Contacta al administrador.";
                return null;
            }

            return new Usuario
            {
                IdUsuario = Convert.ToInt32(reader["id_usuario"]),
                NombreCompleto = reader["nombre_completo"].ToString() ?? string.Empty,
                Username = reader["username"].ToString() ?? string.Empty,
                PasswordHash = reader["password_hash"].ToString() ?? string.Empty,
                Rol = reader["rol"].ToString() ?? "CONSULTA",
                Estado = activo,
                FechaCreacion = Convert.ToDateTime(reader["fecha_creacion"])
            };
        }

        public List<Usuario> ObtenerTodos() {
            var lista = new List<Usuario>();
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = @"SELECT id_usuario, nombre_completo, username, rol, estado, fecha_creacion
                             FROM usuarios
                             ORDER BY id_usuario ASC;";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = Convert.ToInt32(reader["id_usuario"]),
                    NombreCompleto = reader["nombre_completo"].ToString() ?? string.Empty,
                    Username = reader["username"].ToString() ?? string.Empty,
                    Rol = reader["rol"].ToString() ?? "CONSULTA",
                    Estado = Convert.ToBoolean(reader["estado"]),
                    FechaCreacion = Convert.ToDateTime(reader["fecha_creacion"])
                });
            }

            return lista;
        }

        public void CrearUsuario(Usuario nuevo) {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = @"INSERT INTO usuarios (nombre_completo, username, password_hash, rol, estado)
                             VALUES (@nombre, @username, @hash, @rol, @estado);";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nuevo.NombreCompleto.Trim());
            cmd.Parameters.AddWithValue("@username", nuevo.Username.Trim());
            cmd.Parameters.AddWithValue("@hash", nuevo.PasswordHash);
            cmd.Parameters.AddWithValue("@rol", nuevo.Rol);
            cmd.Parameters.AddWithValue("@estado", nuevo.Estado ? 1 : 0);

            cmd.ExecuteNonQuery();
        }

        public void ActualizarUsuario(Usuario usuario, string? nuevoPasswordHash = null) {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = string.IsNullOrEmpty(nuevoPasswordHash)
                ? @"UPDATE usuarios 
                    SET nombre_completo = @nombre, username = @username, rol = @rol, estado = @estado 
                    WHERE id_usuario = @id;"
                : @"UPDATE usuarios 
                    SET nombre_completo = @nombre, username = @username, password_hash = @hash, rol = @rol, estado = @estado 
                    WHERE id_usuario = @id;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", usuario.IdUsuario);
            cmd.Parameters.AddWithValue("@nombre", usuario.NombreCompleto.Trim());
            cmd.Parameters.AddWithValue("@username", usuario.Username.Trim());
            cmd.Parameters.AddWithValue("@rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@estado", usuario.Estado ? 1 : 0);

            if (!string.IsNullOrEmpty(nuevoPasswordHash))
                cmd.Parameters.AddWithValue("@hash", nuevoPasswordHash);

            cmd.ExecuteNonQuery();
        }

        public void EliminarUsuario(int idUsuario) {
            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = "DELETE FROM usuarios WHERE id_usuario = @id;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", idUsuario);
            cmd.ExecuteNonQuery();
        }
    }
}