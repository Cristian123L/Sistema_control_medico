using System;
using MySqlConnector;

namespace ControlMaterialMedico.DataBase
{
    public static class ConexionDB
    {
        // Conexion Cristian
        private static readonly string CadenaConexion = "Server=localhost;Port=3306;Database=control_material_medico;User ID=root;Pwd=root123;CharSet=utf8mb4;";
        // Conexion Santy
        ///private static readonly string CadenaConexion = "Server=localhost;Port=3306;Database=control_material_medico;User ID=root;Pwd=Santy.006;CharSet=utf8mb4;";

        /// <summary>
        /// Devuelve una nueva instancia de conexión lista para abrirse dentro de un bloque 'using'.
        /// </summary>
        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(CadenaConexion);
        }

        /// <summary>
        /// Prueba rápida para verificar si el servidor MySQL responde antes de iniciar sesión.
        /// </summary>
        public static bool ProbarConexion(out string error)
        {
            error = string.Empty;
            try
            {
                using var conn = ObtenerConexion();
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}