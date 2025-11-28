using SVRepository.Entities;
using SVRepository.Interfaces;
using SVServices.Interfaces;

namespace SVServices.Implementation
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        // ============================================================
        // LISTA
        // ============================================================
        public async Task<List<Producto>> Lista(string buscar = "")
        {
            return await _productoRepository.Lista(buscar);
        }

        // ============================================================
        // CREAR
        // ============================================================
        public async Task<string> Crear(Producto p)
        {
            string validacion = ValidarProducto(p);
            if (validacion != "OK")
                return validacion;

            return await _productoRepository.Crear(p);
        }

        // ============================================================
        // EDITAR
        // ============================================================
        public async Task<string> Editar(Producto p)
        {
            string validacion = ValidarProducto(p);
            if (validacion != "OK")
                return validacion;

            return await _productoRepository.Editar(p);
        }

        // ============================================================
        // OBTENER POR CÓDIGO
        // ============================================================
        public async Task<Producto> Obtener(string codigo)
        {
            return await _productoRepository.Obtener(codigo);
        }

        // ============================================================
        // VALIDACIONES
        // ============================================================
        private string ValidarProducto(Producto p)
        {
            if (p == null)
                return "El producto no es válido.";

            if (p.RefCategoria == null || p.RefCategoria.IdCategoria <= 0)
                return "Debe seleccionar una categoría.";

            if (string.IsNullOrWhiteSpace(p.Codigo))
                return "Debe ingresar el código.";

            if (string.IsNullOrWhiteSpace(p.Descripcion))
                return "Debe ingresar la descripción.";

            if (p.PrecioCompra < 0)
                return "El precio de compra no puede ser negativo.";

            if (p.PrecioVenta <= 0)
                return "El precio de venta debe ser mayor a 0.";

            if (p.Cantidad < 0)
                return "La cantidad no puede ser negativa.";

            // ============================
            // 🔥 VALIDACIONES SAT
            // ============================

            if (string.IsNullOrWhiteSpace(p.ClaveMedidaLocal))
                return "Debe seleccionar la medida local del producto.";

            if (string.IsNullOrWhiteSpace(p.ClaveUnidadSAT))
                return "Debe seleccionar la Unidad SAT.";

            if (string.IsNullOrWhiteSpace(p.ClaveProdServSAT))
                return "Debe seleccionar la Clave Prod/Serv SAT.";

            if (string.IsNullOrWhiteSpace(p.ObjetoImp))
                return "Debe seleccionar el Objeto del Impuesto.";

            if (string.IsNullOrWhiteSpace(p.Impuesto))
                return "Debe seleccionar el Impuesto SAT.";

            // Si llega aquí, todo está bien
            return "OK";
        }
    }
}
