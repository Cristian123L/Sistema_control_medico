namespace ControlMaterialMedico.Entities
{
    public class Material
    {
        public int IdMaterial { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string UnidadMedida { get; set; } = "Pieza";
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; } = string.Empty; // Para vistas con JOIN
        public int StockMinimo { get; set; }
        public bool Activo { get; set; } = true;
        public int StockTotalVigente { get; set; } // Resultado de fn_stock_disponible_material
    }
}