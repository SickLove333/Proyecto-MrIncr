using SVRepository.Entities;

namespace SVRepository.Interfaces
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> Lista(string buscar);
        Task<string> Crear(Cliente c);
        Task<string> Editar(Cliente c);
        Task<Cliente> ObtenerPorRFC(string rfc);
    }
}
