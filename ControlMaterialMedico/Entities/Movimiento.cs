using System;

namespace ControlMaterialMedico.Entities
{
    public class Movimiento
    {
        public int IdMovimiento { get; set; }
        public int IdLote { get; set; }
        public string NumeroLote { get; set; } = string.Empty;
        public string NombreMaterial { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Tipo { get; set; } = "SALIDA"; // ENTRADA o SALIDA
        public int Cantidad { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}