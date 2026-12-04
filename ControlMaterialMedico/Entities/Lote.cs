using System;

namespace ControlMaterialMedico.Entities
{
    public class Lote
    {
        public int IdLote { get; set; }
        public int IdMaterial { get; set; }
        public string NombreMaterial { get; set; } = string.Empty; 
        public string CodigoBarras { get; set; } = string.Empty;
        public string NumeroLote { get; set; } = string.Empty;
        public DateTime FechaCaducidad { get; set; }
        public int CantidadActual { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int DiasParaCaducar { get; set; } 

        public string EstadoCaducidad
        {
            get
            {
                if (DiasParaCaducar < 0) return "CADUCADO";
                if (DiasParaCaducar <= 30) return "PRÓXIMO A CADUCAR";
                return "VIGENTE";
            }
        }
    }
}