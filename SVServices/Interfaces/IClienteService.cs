
using SVRepository.Entities;

namespace SVServices.Interfaces
{
    public interface IClienteService
    {
        List<Cliente> Listar();
        Cliente? ObtenerPorRFC(string rfc);
        int Crear(Cliente cliente, out string mensaje);
        bool Editar(Cliente cliente, out string mensaje);
        bool Eliminar(int idCliente, out string mensaje);
    }
}
