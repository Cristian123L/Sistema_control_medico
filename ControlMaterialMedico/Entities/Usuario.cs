using System;

namespace ControlMaterialMedico.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "CONSULTA"; // ADMIN, OPERADOR, CONSULTA
        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
    }
}