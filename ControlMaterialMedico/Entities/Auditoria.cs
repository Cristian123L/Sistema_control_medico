using System;

namespace ControlMaterialMedico.Entities
{
    public class Auditoria
    {
        public int IdAuditoria { get; set; }
        public string TablaAfectada { get; set; } = string.Empty;
        public string Operacion { get; set; } = string.Empty; // INSERT, UPDATE, DELETE
        public DateTime FechaHora { get; set; }
        public string UsuarioBd { get; set; } = string.Empty;
        public string? DatosAnteriores { get; set; }
        public string? DatosNuevos { get; set; }
    }
}