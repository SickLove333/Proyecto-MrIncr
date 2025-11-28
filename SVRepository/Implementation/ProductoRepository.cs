using Microsoft.Data.SqlClient;
using SVRepository.DB;
using SVRepository.Entities;
using SVRepository.Interfaces;
using System.Data;

namespace SVRepository.Implementation
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly Conexion _conexion;

        public ProductoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        // ============================================================
        // LISTA
        // ============================================================
        public async Task<List<Producto>> Lista(string buscar = "")
        {
            List<Producto> lista = new List<Producto>();

            using (var con = _conexion.ObtenerSQLConexion())
            {
                con.Open();
                var cmd = new SqlCommand("sp_listaProducto", con);
                cmd.Parameters.AddWithValue("@Buscar", buscar);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new Producto
                        {
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            Codigo = dr["Codigo"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            PrecioCompra = Convert.ToDecimal(dr["PrecioCompra"]),
                            PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),
                            Activo = Convert.ToInt32(dr["Activo"]),

                            // 🔥 CAMPOS SAT EXACTOS DE TU BD
                            ClaveMedidaLocal = dr["ClaveMedidaLocal"].ToString(),
                            ClaveUnidadSAT = dr["c_ClaveUnidadSAT"].ToString(),
                            ClaveProdServSAT = dr["c_ClaveProdServSAT"].ToString(),
                            ObjetoImp = dr["c_ObjetoImp"].ToString(),
                            Impuesto = dr["c_Impuesto"].ToString(),

                            RefCategoria = new Categoria
                            {
                                IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                                Nombre = dr["NombreCategoria"].ToString()
                            }
                        });
                    }
                }
            }

            return lista;
        }

        // ============================================================
        // CREAR
        // ============================================================
        public async Task<string> Crear(Producto p)
        {
            string respuesta = "";

            using (var con = _conexion.ObtenerSQLConexion())
            {
                con.Open();
                var cmd = new SqlCommand("sp_crearProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCategoria", p.RefCategoria.IdCategoria);
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
                cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@Cantidad", p.Cantidad);

                // 🔥 CAMPOS SAT
                cmd.Parameters.AddWithValue("@ClaveMedidaLocal", p.ClaveMedidaLocal);
                cmd.Parameters.AddWithValue("@ClaveUnidadSAT", p.ClaveUnidadSAT);
                cmd.Parameters.AddWithValue("@ClaveProdServSAT", p.ClaveProdServSAT);
                cmd.Parameters.AddWithValue("@ObjetoImp", p.ObjetoImp);
                cmd.Parameters.AddWithValue("@Impuesto", p.Impuesto);

                cmd.Parameters.Add("@MsjError", SqlDbType.VarChar, 100)
                    .Direction = ParameterDirection.Output;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    respuesta = cmd.Parameters["@MsjError"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    respuesta = "Error(RP): " + ex.Message;
                }
            }

            return respuesta;
        }

        // ============================================================
        // EDITAR
        // ============================================================
        public async Task<string> Editar(Producto p)
        {
            string respuesta = "";

            using (var con = _conexion.ObtenerSQLConexion())
            {
                con.Open();
                var cmd = new SqlCommand("sp_editarProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                cmd.Parameters.AddWithValue("@IdCategoria", p.RefCategoria.IdCategoria);
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
                cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@Cantidad", p.Cantidad);
                cmd.Parameters.AddWithValue("@Activo", p.Activo);

                // 🔥 CAMPOS SAT
                cmd.Parameters.AddWithValue("@ClaveMedidaLocal", p.ClaveMedidaLocal);
                cmd.Parameters.AddWithValue("@ClaveUnidadSAT", p.ClaveUnidadSAT);
                cmd.Parameters.AddWithValue("@ClaveProdServSAT", p.ClaveProdServSAT);
                cmd.Parameters.AddWithValue("@ObjetoImp", p.ObjetoImp);
                cmd.Parameters.AddWithValue("@Impuesto", p.Impuesto);

                cmd.Parameters.Add("@MsjError", SqlDbType.VarChar, 100)
                    .Direction = ParameterDirection.Output;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    respuesta = cmd.Parameters["@MsjError"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    respuesta = "Error(RP): " + ex.Message;
                }
            }

            return respuesta;
        }

        // ============================================================
        // OBTENER POR CÓDIGO
        // ============================================================
        public async Task<Producto> Obtener(string codigo)
        {
            Producto p = new Producto();

            using (var con = _conexion.ObtenerSQLConexion())
            {
                con.Open();
                var cmd = new SqlCommand("sp_obtenerProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", codigo);

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        p = new Producto
                        {
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            Codigo = dr["Codigo"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),

                            // 🔥 CAMPOS SAT
                            ClaveMedidaLocal = dr["ClaveMedidaLocal"].ToString(),
                            ClaveUnidadSAT = dr["c_ClaveUnidadSAT"].ToString(),
                            ClaveProdServSAT = dr["c_ClaveProdServSAT"].ToString(),
                            ObjetoImp = dr["c_ObjetoImp"].ToString(),
                            Impuesto = dr["c_Impuesto"].ToString(),

                            RefCategoria = new Categoria
                            {
                                Nombre = dr["NombreCategoria"].ToString()
                            }
                        };
                    }
                }
            }

            return p;
        }
    }
}
