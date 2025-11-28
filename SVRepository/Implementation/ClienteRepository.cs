using Microsoft.Data.SqlClient;
using SVRepository.DB;
using SVRepository.Entities;
using SVRepository.Interfaces;
using System.Data;

namespace SVRepository.Implementation
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly Conexion _conexion;

        public ClienteRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        // ====================================================
        // CREAR
        // ====================================================
        public async Task<string> Crear(Cliente c)
        {
            using var con = _conexion.ObtenerSQLConexion();
            con.Open();

            var cmd = new SqlCommand("sp_crearCliente", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@NombreCompleto", c.NombreCompleto);
            cmd.Parameters.AddWithValue("@RFC", c.RFC);
            cmd.Parameters.AddWithValue("@CodigoPostal", c.CodigoPostal);
            cmd.Parameters.AddWithValue("@IdRegimenFiscal", c.IdRegimenFiscal);
            cmd.Parameters.AddWithValue("@Correo", c.Correo);
            cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
            cmd.Parameters.Add("@MsjError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync();
            return cmd.Parameters["@MsjError"].Value.ToString();
        }

        // ====================================================
        // EDITAR
        // ====================================================
        public async Task<string> Editar(Cliente c)
        {
            using var con = _conexion.ObtenerSQLConexion();
            con.Open();

            var cmd = new SqlCommand("sp_editarCliente", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@IdCliente", c.IdCliente);
            cmd.Parameters.AddWithValue("@NombreCompleto", c.NombreCompleto);
            cmd.Parameters.AddWithValue("@RFC", c.RFC);
            cmd.Parameters.AddWithValue("@CodigoPostal", c.CodigoPostal);
            cmd.Parameters.AddWithValue("@IdRegimenFiscal", c.IdRegimenFiscal);
            cmd.Parameters.AddWithValue("@Correo", c.Correo);
            cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
            cmd.Parameters.AddWithValue("@Estado", c.Estado);
            cmd.Parameters.Add("@MsjError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync();
            return cmd.Parameters["@MsjError"].Value.ToString();
        }

        // ====================================================
        // LISTA
        // ====================================================
        public async Task<List<Cliente>> Lista(string buscar)
        {
            var lista = new List<Cliente>();

            using var con = _conexion.ObtenerSQLConexion();
            con.Open();

            var cmd = new SqlCommand("sp_listaCliente", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Buscar", buscar);

            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new Cliente
                {
                    IdCliente = (int)dr["IdCliente"],
                    NombreCompleto = dr["NombreCompleto"].ToString(),
                    RFC = dr["RFC"].ToString(),
                    CodigoPostal = dr["CodigoPostal"].ToString(),
                    IdRegimenFiscal = (int)dr["IdRegimenFiscal"],
                    Correo = dr["Correo"].ToString(),
                    Telefono = dr["Telefono"].ToString(),
                    Estado = Convert.ToInt32(dr["Estado"]),

                    RefRegimenFiscal = new RegimenFiscalSAT
                    {
                        IdRegimenFiscal = (int)dr["IdRegimenFiscal"],
                        Descripcion = dr["NombreRegimenFiscal"].ToString()
                    }
                });
            }

            return lista;
        }

        // ====================================================
        // OBTENER POR RFC
        // ====================================================
        public async Task<Cliente> ObtenerPorRFC(string rfc)
        {
            using var con = _conexion.ObtenerSQLConexion();
            con.Open();

            var cmd = new SqlCommand("sp_obtenerClientePorRFC", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RFC", rfc);

            using var dr = await cmd.ExecuteReaderAsync();

            if (!dr.Read()) return null;

            return new Cliente
            {
                IdCliente = (int)dr["IdCliente"],
                NombreCompleto = dr["NombreCompleto"].ToString(),
                RFC = dr["RFC"].ToString(),
                CodigoPostal = dr["CodigoPostal"].ToString(),
                IdRegimenFiscal = (int)dr["IdRegimenFiscal"],
                Correo = dr["Correo"].ToString(),
                Telefono = dr["Telefono"].ToString(),
                Estado = Convert.ToInt32(dr["Estado"]),
            };
        }
    }
}
