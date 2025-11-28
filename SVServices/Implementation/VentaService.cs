using SVRepository.Entities;
using SVRepository.Interfaces;
using SVServices.Interfaces;
using System.Xml.Linq;

namespace SVServices.Implementation
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;

        public VentaService(IVentaRepository ventaRepository)
        {
            _ventaRepository = ventaRepository;
        }

        public async Task<string> Registrar(string ventaXml)
        {
            var validacion = ValidarVentaXML(ventaXml);
            if (validacion != "OK")
                return validacion;

            return await _ventaRepository.Registrar(ventaXml);
        }

        public async Task<Venta> Obtener(string numeroVenta)
        {
            return await _ventaRepository.Obtener(numeroVenta);
        }

        public async Task<List<DetalleVenta>> ObtenerDetalle(string numeroVenta)
        {
            return await _ventaRepository.ObtenerDetalle(numeroVenta);
        }

        public async Task<List<Venta>> Lista(string fechaInicio, string fechaFin, string buscar = "")
        {
            return await _ventaRepository.Lista(fechaInicio, fechaFin, buscar);
        }

        public async Task<List<DetalleVenta>> Reporte(string fechaInicio, string fechaFin)
        {
            return await _ventaRepository.Reporte(fechaInicio, fechaFin);
        }

        private string ValidarVentaXML(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
                return "Los datos de la venta son inválidos.";

            try
            {
                var doc = XDocument.Parse(xml);

                var total = doc.Root?.Element("Total");
                if (total == null)
                    return "El XML no contiene el total.";

                if (Convert.ToDecimal(total.Value) <= 0)
                    return "El total de la venta debe ser mayor a cero.";

                return "OK";
            }
            catch
            {
                return "El XML de venta no es válido.";
            }
        }
    }
}
