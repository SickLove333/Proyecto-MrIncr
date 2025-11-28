namespace SVRepository.Entities
{
    public class Producto
    {
        public int IdProducto { get; set; }

        // Categoria
        public Categoria RefCategoria { get; set; }

        // Datos principales
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        // Precios y stock
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public int Activo { get; set; }

        // Descuento (% o cantidad)
        public decimal DescuentoPorc { get; set; }

        // Medida local (PZA, KG, etc)
        public string ClaveMedidaLocal { get; set; }
        public MedidaLocal RefMedidaLocal { get; set; }

        // Unidad SAT (c_ClaveUnidadSAT)
        public string ClaveUnidadSAT { get; set; }
        public UnidadSAT RefUnidadSAT { get; set; }

        // Clave Producto SAT
        public string ClaveProdServSAT { get; set; }
        public ProdServSAT RefProdServSAT { get; set; }

        // Objeto del impuesto (01, 02, 03, etc)
        public string ObjetoImp { get; set; }
        public ObjetoImpuestoSAT RefObjetoImp { get; set; }

        // Impuesto (IVA, ISR, IEPS)
        public string Impuesto { get; set; }
        public ImpuestoSAT RefImpuesto { get; set; }
    }

    // ============================================================
    // Catálogos SAT relacionados al producto
    // ============================================================

    public class MedidaLocal
    {
        public string Clave { get; set; }
        public string Descripcion { get; set; }
    }

    public class UnidadSAT
    {
        public string ClaveUnidad { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }

    public class ProdServSAT
    {
        public string ClaveProdServ { get; set; }
        public string Descripcion { get; set; }
    }

    public class ObjetoImpuestoSAT
    {
        public string ClaveObjeto { get; set; }
        public string Descripcion { get; set; }
    }

    public class ImpuestoSAT
    {
        public string ClaveImpuesto { get; set; }
        public string Descripcion { get; set; }
        public string Retencion { get; set; }
        public string Traslado { get; set; }
        public string Ambito { get; set; }
    }
}
