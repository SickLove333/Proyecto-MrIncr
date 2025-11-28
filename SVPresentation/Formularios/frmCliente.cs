using SVRepository.Entities;
using SVServices.Interfaces;
using SVPresentation.Utilidades.Objetos;
using SVPresentation.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SVPresentation.Formularios
{
    public partial class frmCliente : Form
    {
        private readonly IClienteService _clienteService;
        private readonly IRegimenFiscalSATService _regimenFiscalService;
        private BindingList<ClienteVM> _clientes = new BindingList<ClienteVM>();

        public frmCliente(IClienteService clienteService, IRegimenFiscalSATService regimenFiscalService)
        {
            InitializeComponent();

            _clienteService = clienteService;
            _regimenFiscalService = regimenFiscalService;
        }

        private async void frmCliente_Load(object sender, EventArgs e)
        {
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.DataSource = _clientes;
            dgvClientes.ImplementarConfiguracion("Editar");

            await CargarRegimenes();
            await CargarClientes();
        }

        // ============================================================
        // Cargar Catálogo SAT
        // ============================================================
        private async Task CargarRegimenes()
        {
            var lista = await _regimenFiscalService.Lista();

            var items = lista.Select(r => new OpcionCombo
            {
                Texto = $"{r.IdRegimenFiscal} - {r.Descripcion}",
                Valor = r.IdRegimenFiscal
            }).ToArray();

            cbbRegimenNuevo.InsertarItems(items);
            cbbRegimenEditar.InsertarItems(items);
        }

        // ============================================================
        // Mostrar clientes
        // ============================================================
        private async Task CargarClientes(string buscar = "")
        {
            _clientes.Clear();

            var lista = await _clienteService.Lista(buscar);

            foreach (var c in lista)
            {
                _clientes.Add(new ClienteVM
                {
                    IdCliente = c.IdCliente,
                    NombreCompleto = c.NombreCompleto,
                    RFC = c.RFC,
                    CodigoPostal = c.CodigoPostal,
                    Regimen = c.RefRegimenFiscal?.Descripcion,
                    Correo = c.Correo,
                    Telefono = c.Telefono,
                    Estado = c.Estado == 1 ? "Activo" : "Inactivo"
                });
            }
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await CargarClientes(txbBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarNuevo();
            tabControl.SelectTab(tabNuevo);
        }

        private void btnVolverNuevo_Click(object sender, EventArgs e)
        {
            tabControl.SelectTab(tabLista);
        }

        // ============================================================
        // Limpiar controles
        // ============================================================
        private void LimpiarNuevo()
        {
            txbNombreNuevo.Text = "";
            txbRFCNuevo.Text = "";
            txbCPNuevo.Text = "";
            txbCorreoNuevo.Text = "";
            txbTelefonoNuevo.Text = "";
            cbbRegimenNuevo.SelectedIndex = -1;
        }

        private void LimpiarEditar()
        {
            txbNombreEditar.Text = "";
            txbRFCEditar.Text = "";
            txbCPEditar.Text = "";
            txbCorreoEditar.Text = "";
            txbTelefonoEditar.Text = "";
            cbbRegimenEditar.SelectedIndex = -1;
            cbbEstadoEditar.SelectedIndex = -1;
        }

        // ============================================================
        // Nuevo Cliente
        // ============================================================
        private async void btnGuardarNuevo_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                NombreCompleto = txbNombreNuevo.Text.Trim(),
                RFC = txbRFCNuevo.Text.Trim().ToUpper(),
                CodigoPostal = txbCPNuevo.Text.Trim(),
                IdRegimenFiscal = ((OpcionCombo)cbbRegimenNuevo.SelectedItem)?.Valor ?? 0,
                Correo = txbCorreoNuevo.Text.Trim(),
                Telefono = txbTelefonoNuevo.Text.Trim()
            };

            var msg = await _clienteService.Crear(cliente);

            if (msg != "")
            {
                MessageBox.Show(msg);
                return;
            }

            await CargarClientes();
            tabControl.SelectTab(tabLista);
        }

        // ============================================================
        // Editar cliente
        // ============================================================
        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClientes.Columns[e.ColumnIndex].Name != "ColEditar") return;

            var c = (ClienteVM)dgvClientes.CurrentRow.DataBoundItem;

            lblIdClienteEditar.Text = c.IdCliente.ToString();
            txbNombreEditar.Text = c.NombreCompleto;
            txbRFCEditar.Text = c.RFC;
            txbCPEditar.Text = c.CodigoPostal;
            txbCorreoEditar.Text = c.Correo;
            txbTelefonoEditar.Text = c.Telefono;

            cbbRegimenEditar.EstablecerValor(c.IdRegimenFiscal);
            cbbEstadoEditar.EstablecerValor(c.Estado == "Activo" ? 1 : 0);

            tabControl.SelectTab(tabEditar);
        }

        private async void btnGuardarEditar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                IdCliente = int.Parse(lblIdClienteEditar.Text),
                NombreCompleto = txbNombreEditar.Text.Trim(),
                RFC = txbRFCEditar.Text.Trim().ToUpper(),
                CodigoPostal = txbCPEditar.Text.Trim(),
                Correo = txbCorreoEditar.Text.Trim(),
                Telefono = txbTelefonoEditar.Text.Trim(),
                IdRegimenFiscal = ((OpcionCombo)cbbRegimenEditar.SelectedItem)?.Valor ?? 0,
                Estado = ((OpcionCombo)cbbEstadoEditar.SelectedItem)?.Valor ?? 1
            };

            var msg = await _clienteService.Editar(cliente);

            if (msg != "")
            {
                MessageBox.Show(msg);
                return;
            }

            await CargarClientes();
            tabControl.SelectTab(tabLista);
        }

        private void btnVolverEditar_Click(object sender, EventArgs e)
        {
            tabControl.SelectTab(tabLista);
        }
    }

    // ============================================================
    // VIEWMODEL
    // ============================================================
    public class ClienteVM
    {
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string RFC { get; set; }
        public string CodigoPostal { get; set; }
        public string Regimen { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; }

        // para editar
        public int IdRegimenFiscal { get; set; }
        public int EstadoValor => Estado == "Activo" ? 1 : 0;
    }
}
