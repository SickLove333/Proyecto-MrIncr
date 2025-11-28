using Microsoft.Extensions.DependencyInjection;
using SVPresentation.Utilidades;
using SVPresentation.ViewModels;
using SVServices.Interfaces;
using SVRepository.Entities;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;

namespace SVPresentation.Formularios
{
    public partial class frmVenta : Form
    {
        private readonly IProductoService _productoService;
        private readonly IVentaService _ventaService;
        private readonly INegocioService _negocioService;
        private readonly IClienteService _clienteService;
        private readonly IServiceProvider _serviceProvider;

        private BindingList<DetalleVentaVM> _detalleVenta = new BindingList<DetalleVentaVM>();

        public frmVenta(
            IProductoService productoService,
            IVentaService ventaService,
            IServiceProvider serviceProvider,
            INegocioService negocioService,
            IClienteService clienteService)
        {
            InitializeComponent();

            _productoService = productoService;
            _ventaService = ventaService;
            _serviceProvider = serviceProvider;
            _negocioService = negocioService;
            _clienteService = clienteService;
        }

        private void frmVenta_Load(object sender, EventArgs e)
        {
            dgvDetalleVenta.ImplementarConfiguracion("Eliminar");
            dgvDetalleVenta.DataSource = _detalleVenta;
            dgvDetalleVenta.Columns["IdProducto"].Visible = false;
            dgvDetalleVenta.Columns["CantidadValor"].Visible = false;
            dgvDetalleVenta.Columns["Producto"].FillWeight = 350;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            txbPagoCon.ValidarNumero();

            // Totales en 0
            lblSubTotal.Text = "0.00";
            lblIva.Text = "0.00";
            lblTotal.Text = "0.00";

            // Tipo de comprobante por defecto
            if (cbbTipoComprobante.Items.Count == 0)
            {
                cbbTipoComprobante.Items.Add("TICKET");
                cbbTipoComprobante.Items.Add("FACTURA");
            }
            cbbTipoComprobante.SelectedIndex = 0;
        }

        // ============================================================
        // RE-CÁLCULO DE SUBTOTAL / IVA / TOTAL
        // ============================================================
        private void RecalcularTotales()
        {
            decimal subTotal = _detalleVenta.Sum(x => x.Total);
            subTotal = Convert.ToDecimal(subTotal.ToString("0.00"));

            // Para simplificar: IVA 16% global a la venta
            decimal iva = Math.Round(subTotal * 0.16m, 2);
            decimal total = subTotal + iva;

            lblSubTotal.Text = subTotal.ToString("0.00");
            lblIva.Text = iva.ToString("0.00");
            lblTotal.Text = total.ToString("0.00");
        }

        // ============================================================
        // AGREGAR PRODUCTO
        // ============================================================
        private async Task AgregarProducto(string codigoProducto)
        {
            var producto = await _productoService.Obtener(codigoProducto);
            if (producto.IdProducto == 0)
            {
                txbCodigoProducto.BackColor = Color.FromArgb(255, 227, 227);
                return;
            }

            txbCodigoProducto.BackColor = SystemColors.Window;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(producto.Descripcion);
            sb.AppendLine("Categoria: " + producto.RefCategoria.Nombre);
            sb.AppendLine("Precio: " + producto.PrecioVenta.ToString("0.00"));
            sb.AppendLine();
            sb.AppendLine("Ingresa la cantidad (" + producto.RefCategoria.RefMedida.Equivalente + ");");

            string cantidadString = Microsoft.VisualBasic.Interaction.InputBox(sb.ToString(), "Producto", "1");

            if (string.IsNullOrEmpty(cantidadString)) return;

            int cantidad;

            if (!int.TryParse(cantidadString, out cantidad))
            {
                MessageBox.Show("El valor ingresado no es un numero");
                return;
            }

            if (cantidad > producto.Cantidad)
            {
                MessageBox.Show("La cantidad ingresada no puede exceder al stock");
                return;
            }

            var encontrado = _detalleVenta.FirstOrDefault(x => x.IdProducto == producto.IdProducto);

            if (encontrado == null)
            {
                decimal total = (cantidad * producto.PrecioVenta) / producto.RefCategoria.RefMedida.Valor;

                _detalleVenta.Add(new DetalleVentaVM
                {
                    IdProducto = producto.IdProducto,
                    Producto = producto.Descripcion,
                    Precio = producto.PrecioVenta,
                    CantidadValor = cantidad,
                    CantidadTexto = string.Concat(cantidad, " ", producto.RefCategoria.RefMedida.Equivalente),
                    Total = Convert.ToDecimal(total.ToString("0.00"))
                });
            }
            else
            {
                int index = _detalleVenta.IndexOf(encontrado);
                int cantidadTotal = encontrado.CantidadValor + cantidad;
                decimal total = (cantidadTotal * producto.PrecioVenta) / producto.RefCategoria.RefMedida.Valor;

                encontrado.CantidadValor = cantidadTotal;
                encontrado.CantidadTexto = string.Concat(cantidadTotal + " " + producto.RefCategoria.RefMedida.Equivalente);
                encontrado.Total = Convert.ToDecimal(total.ToString("0.00"));
                _detalleVenta[index] = encontrado;
            }

            RecalcularTotales();
            txbCodigoProducto.Text = "";
        }

        private async void txbCodigoProducto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                await AgregarProducto(txbCodigoProducto.Text.Trim());
            }
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            var _formBuscarProducto = _serviceProvider.GetRequiredService<frmBuscarProducto>();
            var resultado = _formBuscarProducto.ShowDialog();

            if (resultado == DialogResult.OK)
            {
                var productoSeleccionado = _formBuscarProducto._productoSeleccionado;
                txbCodigoProducto.Text = productoSeleccionado.Codigo;
                await AgregarProducto(productoSeleccionado.Codigo);
            }
        }

        // ============================================================
        // ELIMINAR ÍTEM DEL DETALLE
        // ============================================================
        private void dgvDetalleVenta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetalleVenta.Columns[e.ColumnIndex].Name == "ColumnaAccion")
            {
                var filaSeleccionada = (DetalleVentaVM)dgvDetalleVenta.CurrentRow.DataBoundItem;

                var index = _detalleVenta.IndexOf(filaSeleccionada);
                _detalleVenta.RemoveAt(index);

                RecalcularTotales();
            }
        }

        // ============================================================
        // BÚSQUEDA DE CLIENTE POR RFC
        // ============================================================
        private async void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string rfc = txbRFCCliente.Text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(rfc))
            {
                MessageBox.Show("Ingrese el RFC del cliente.");
                return;
            }

            var cliente = await _clienteService.ObtenerPorRFC(rfc);

            if (cliente == null || cliente.IdCliente == 0)
            {
                MessageBox.Show("No se encontró un cliente con ese RFC.");
                txbNombreCliente.Text = "";
                return;
            }

            txbNombreCliente.Text = cliente.NombreCompleto;
            // Si quieres más adelante, aquí puedes guardar CP, Régimen, etc.
        }

        // ============================================================
        // REGISTRAR VENTA
        // ============================================================
        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_detalleVenta.Count == 0)
            {
                MessageBox.Show("No hay productos");
                return;
            }

            // Tomamos los valores calculados
            decimal subTotal = decimal.Parse(lblSubTotal.Text);
            decimal iva = decimal.Parse(lblIva.Text);
            decimal precioTotal = decimal.Parse(lblTotal.Text);

            var pagoCon = txbPagoCon.Text.Trim() == "" ? precioTotal : Convert.ToDecimal(txbPagoCon.Text.Trim());
            var cambio = txbCambio.Text.Trim() == "" ? 0 : Convert.ToDecimal(txbCambio.Text.Trim());

            string tipoComprobante = cbbTipoComprobante.SelectedItem?.ToString() ?? "TICKET";

            XElement venta = new XElement("Venta",
                    new XElement("IdUsuarioRegistro", UsuarioSesion.IdUsuario),
                    new XElement("NombreCliente", txbNombreCliente.Text.Trim()),
                    new XElement("RFCCliente", txbRFCCliente.Text.Trim().ToUpper()),
                    new XElement("SubTotal", subTotal),
                    new XElement("Iva", iva),
                    new XElement("PrecioTotal", precioTotal),
                    new XElement("PagoCon", pagoCon),
                    new XElement("Cambio", cambio),
                    new XElement("TipoComprobante", tipoComprobante)
             );

            XElement detalleVenta = new XElement("DetalleVenta");

            foreach (DetalleVentaVM item in _detalleVenta)
            {
                detalleVenta.Add(new XElement("Item",
                    new XElement("IdProducto", item.IdProducto),
                    new XElement("Cantidad", item.CantidadValor),
                    new XElement("PrecioVenta", item.Precio),
                    new XElement("PrecioTotal", item.Total)
                    )
                 );
            }
            venta.Add(detalleVenta);

            var numeroVenta = await _ventaService.Registrar(venta.ToString());

            if (numeroVenta == "")
            {
                MessageBox.Show("No se pudo generar la venta");
                return;
            }

            // Limpiar
            txbCodigoProducto.Text = "";
            txbNombreCliente.Text = "";
            txbRFCCliente.Text = "";
            _detalleVenta.Clear();
            lblSubTotal.Text = "0.00";
            lblIva.Text = "0.00";
            lblTotal.Text = "0.00";
            txbPagoCon.Text = "";
            txbCambio.Text = "";
            txbCodigoProducto.Select();

            DialogResult result = MessageBox.Show(
                $"Numero venta: {numeroVenta}, ¿Desea guardar y visualizar el documento?",
                "Registrado correctamente",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
                );

            if (result == DialogResult.Yes)
            {
                var oNegocio = await _negocioService.Obtener();
                var oVenta = await _ventaService.Obtener(numeroVenta);
                var oDetalleVenta = await _ventaService.ObtenerDetalle(numeroVenta);
                oVenta.RefDetalleVenta = oDetalleVenta;

                MemoryStream imagenLogo;
                using (var httpClient = new HttpClient())
                {
                    var imageBytes = await httpClient.GetByteArrayAsync(oNegocio.UrlLogo);
                    imagenLogo = new MemoryStream(imageBytes);
                }

                var arrayPDF = Util.GeneratePDFVenta(oNegocio, oVenta, imagenLogo);

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                    saveFileDialog.Title = "Guardar PDF";
                    saveFileDialog.DefaultExt = "pdf";
                    saveFileDialog.AddExtension = true;
                    saveFileDialog.FileName = $"{numeroVenta}";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        await File.WriteAllBytesAsync(saveFileDialog.FileName, arrayPDF);

                        Process.Start(new ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
        }

        // ============================================================
        // CÁLCULO DE CAMBIO
        // ============================================================
        private void txbPagoCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData != Keys.Enter) return;

            decimal pagocon;
            decimal total = 0;

            if (!decimal.TryParse(lblTotal.Text, out total))
            {
                MessageBox.Show("El total no es válido.");
                return;
            }

            if (txbPagoCon.Text.Trim() != "")
            {
                if (decimal.TryParse(txbPagoCon.Text.Trim(), out pagocon))
                {
                    if (pagocon < total)
                    {
                        txbCambio.Text = "0.00";
                    }
                    else
                    {
                        decimal cambio = pagocon - total;
                        txbCambio.Text = cambio.ToString("0.00");
                    }
                }
                else
                {
                    MessageBox.Show("El monto ingresado no es valido");
                }
            }
        }
    }
}
