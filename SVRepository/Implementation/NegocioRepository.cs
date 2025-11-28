using Microsoft.Data.SqlClient;
using SVRepository.DB;
using SVRepository.Entities;
using SVRepository.Interfaces;
using System.Data;

namespace SVRepository.Implementation
{
    public class NegocioRepository : INegocioRepository
    {
        private readonly Conexion _conexion;

        public NegocioRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<Negocio> Obtener()
        {
            Negocio objeto = new Negocio();

            using (var con = _conexion.ObtenerSQLConexion())
            {
                con.Open();
                var cmd = new SqlCommand("sp_obtenerNegocio_MX", con);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        objeto = new Negocio()
                        {
                            IdNegocio = Convert.ToInt32(dr["IdNegocio"]),
                            RazonSocial = dr["RazonSocial"].ToString(),
                            Direccion = dr["Direccion"].ToString(),
                            Celular = dr["Celular"].ToString(),
                            Correo = dr["Correo"].ToString(),
                            SimboloMoneda = dr["SimboloMoneda"].ToString(),
                            NombreLogo = dr["NombreLogo"].ToString(),
                            UrlLogo = dr["UrlLogo"].ToString(),

                            // México / SAT
                            RFC = dr["RFC"].ToString(),
                            CodigoPostal = dr["CodigoPostal"].ToString(),
                            IdRegimenFiscal = Convert.ToInt32(dr["IdRegimenFiscal"]),
                            ClaveRegimenFiscal = dr["c_RegimenFiscal"].ToString(),
                            DescripcionRegimenFiscal = dr["DescripcionRegimenFiscal"].ToString()
                        };
                    }
                }
            }
            return objeto;
        }

        public async Task Editar(Negocio objeto)
        {
            using (var con = _conexion.ObtenerSQLConexion())
            {
                con.Open();
                var cmd = new SqlCommand("sp_editarNegocio_MX", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RazonSocial", objeto.RazonSocial);
                cmd.Parameters.AddWithValue("@Direccion", objeto.Direccion);
                cmd.Parameters.AddWithValue("@Celular", objeto.Celular);
                cmd.Parameters.AddWithValue("@Correo", objeto.Correo);
                cmd.Parameters.AddWithValue("@SimboloMoneda", objeto.SimboloMoneda);
                cmd.Parameters.AddWithValue("@NombreLogo", objeto.NombreLogo);
                cmd.Parameters.AddWithValue("@UrlLogo", objeto.UrlLogo);

                // Nuevos campos fiscales
                cmd.Parameters.AddWithValue("@RFC", objeto.RFC);
                cmd.Parameters.AddWithValue("@CodigoPostal", objeto.CodigoPostal);
                cmd.Parameters.AddWithValue("@IdRegimenFiscal", objeto.IdRegimenFiscal);

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                }
                catch
                {
                    throw;
                }
            }
        }
    }
}
