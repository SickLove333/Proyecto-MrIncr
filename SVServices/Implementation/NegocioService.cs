using SVRepository.Entities;
using SVRepository.Interfaces;
using SVServices.Interfaces;
using System.Text.RegularExpressions;

namespace SVServices.Implementation
{
    public class NegocioService : INegocioService
    {
        private readonly INegocioRepository _negocioRepository;

        public NegocioService(INegocioRepository negocioRepository)
        {
            _negocioRepository = negocioRepository;
        }

        public async Task<Negocio> Obtener()
        {
            return await _negocioRepository.Obtener();
        }

        public async Task Editar(Negocio objeto)
        {
            var validacion = ValidarNegocio(objeto);
            if (validacion != "OK")
                throw new Exception(validacion);

            await _negocioRepository.Editar(objeto);
        }

        private string ValidarNegocio(Negocio n)
        {
            if (string.IsNullOrWhiteSpace(n.RazonSocial))
                return "La razón social es obligatoria.";

            if (string.IsNullOrWhiteSpace(n.RFC))
                return "El RFC es obligatorio.";

            if (n.RFC.Length < 12 || n.RFC.Length > 13)
                return "El RFC debe tener entre 12 y 13 caracteres.";

            if (!Regex.IsMatch(n.CodigoPostal ?? "", @"^\d{5}$"))
                return "El código postal debe ser de 5 dígitos.";

            if (n.IdRegimenFiscal <= 0)
                return "Debe seleccionar un régimen fiscal.";

            return "OK";
        }
    }
}
