
namespace SVRepository.Entities
{
    public class Negocio
    {

        public int IdNegocio { get; set; }
        public string RazonSocial { get; set; }

        // ELIMINADO: public string RUC { get; set; }

        public string Direccion { get; set; }
        public string Celular { get; set; }
        public string Correo { get; set; }

        public string SimboloMoneda { get; set; }
        public string NombreLogo { get; set; }
        public string UrlLogo { get; set; }

        // ==========================
        // NUEVOS CAMPOS MÉXICO / SAT
        // ==========================

        public string RFC { get; set; }
        public string CodigoPostal { get; set; }
        public int IdRegimenFiscal { get; set; }

        // Campos descriptivos para mostrar en combos
        public string ClaveRegimenFiscal { get; set; }
        public string DescripcionRegimenFiscal { get; set; }
    }
}
