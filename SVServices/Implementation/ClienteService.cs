using SVRepository.Entities;
using SVRepository.Interfaces;
using SVServices.Interfaces;

namespace SVServices.Implementation
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        // ============================================================
        // CREAR
        // ============================================================
        public async Task<string> Crear(Cliente c)
        {
            var msg = Validar(c);
            if (msg != "OK") return msg;

            return await _clienteRepository.Crear(c);
        }

        // ============================================================
        // EDITAR
        // ============================================================
        public async Task<string> Editar(Cliente c)
        {
            var msg = Validar(c);
            if (msg != "OK") return msg;

            return await _clienteRepository.Editar(c);
        }

        // ============================================================
        // LISTA
        // ============================================================
        public async Task<List<Cliente>> Lista(string buscar)
        {
            return await _clienteRepository.Lista(buscar);
        }

        // ============================================================
        // OBTENER POR RFC
        // ============================================================
        public async Task<Cliente> ObtenerPorRFC(string rfc)
        {
            return await _clienteRepository.ObtenerPorRFC(rfc);
        }

        // ============================================================
        // VALIDACIONES REALES
        // ============================================================
        private string Validar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.NombreCompleto))
                return "Debe ingresar el nombre completo.";

            if (string.IsNullOrWhiteSpace(c.RFC))
                return "Debe ingresar el RFC.";

            if (c.RFC.Length < 12 || c.RFC.Length > 13)
                return "El RFC debe tener entre 12 y 13 caracteres.";

            if (string.IsNullOrWhiteSpace(c.CodigoPostal))
                return "Debe ingresar el Código Postal.";

            if (c.CodigoPostal.Length != 5)
                return "El Código Postal debe tener 5 dígitos.";

            if (c.IdRegimenFiscal <= 0)
                return "Debe seleccionar un Régimen Fiscal.";

            return "OK";
        }
    }
}
