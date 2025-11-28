namespace SVRepository.Entities
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string RFC { get; set; }
        public string CodigoPostal { get; set; }
        public int IdRegimenFiscal { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public int Estado { get; set; }

        // Navegación SAT
        public RegimenFiscalSAT RefRegimenFiscal { get; set; }
    }

    public class RegimenFiscalSAT
    {
        public int IdRegimenFiscal { get; set; }
        public string Descripcion { get; set; }
        public string Fisica { get; set; }
        public string Moral { get; set; }
    }
}
