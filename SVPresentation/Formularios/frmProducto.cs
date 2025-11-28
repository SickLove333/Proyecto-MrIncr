using SVPresentation.Utilidades.Objetos;
using SVPresentation.Utilidades;
using SVPresentation.ViewModels;
using SVServices.Interfaces;
using SVRepository.Entities;

using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace SVPresentation.Formularios
{
    public partial class frmProducto : Form
    {
        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;
        private readonly IMedidaLocalService _medidaLocalService;
        private readonly IUnidadSATService _unidadSATService;
        private readonly IProdServSATService _prodServSATService;
        private readonly IObjetoImpuestoSATService _objetoImpService;
        private readonly IImpuestoSATService _impuestoSATService;

        // ============================================================
        // CONSTRUCTOR
        // ============================================================
        public frmProducto(
            ICategoriaService categoriaService,
            IProductoService productoService,
            IMedidaLocalService medidaLocalService,
            IUnidadSATService unidadSATService,
            IProdServSATService prodServSATService,
            IObjetoImpuestoSATService objetoImpService,
            IImpuestoSATService impuestoSATService)
        {
            InitializeComponent();

            _categoriaService = categoriaService;
            _productoService = productoService;
            _medidaLocalService = medidaLocalService;
            _unidadSATService = unidadSATService;
            _prodServSATService = prodServSATService;
            _objetoImpService = objetoImpService;
            _impuestoSATService = impuestoSATService;
        }

        // ============================================================
        // LOAD
        // ============================================================
        private async void frmProducto_Load(object sender, EventArgs e)
        {
            MostrarTab(tabLista.Name);
            dgvProductos.ImplementarConfiguracion("Editar");

            txbPrecioCompraNuevo.ValidarNumero();
            txbPrecioCompraEditar.ValidarNumero();
            txbPrecioVentaNuevo.ValidarNumero();
            txbPrecioVentaEditar.ValidarNumero();

            await CargarCombosSAT();
            await CargarCategorias();
            await MostrarProductos();
        }

        // ============================================================
        // CARGA DE CATÁLOGOS SAT
        // ============================================================
        private async Task CargarCombosSAT()
        {
            // Medida Local
            var medidas = await _medidaLocalService.Lista();
            cbbMedidaLocalNuevo.InsertarItems(medidas.Select(m =>
                new OpcionCombo { Texto = $"{m.Clave} - {m.Descripcion}", Valor = m.Clave }).ToArray());

            cbbMedidaLocalEditar.InsertarItems(medidas.Select(m =>
                new OpcionCombo { Texto = $"{m.Clave} - {m.Descripcion}", Valor = m.Clave }).ToArray());

            // Unidad SAT
            var unidadesSAT = await _unidadSATService.Lista();
            cbbUnidadSATNuevo.InsertarItems(unidadesSAT.Select(u =>
                new OpcionCombo { Texto = $"{u.ClaveUnidad} - {u.Nombre}", Valor = u.ClaveUnidad }).ToArray());

            cbbUnidadSATEditar.InsertarItems(unidadesSAT.Select(u =>
                new OpcionCombo { Texto = $"{u.ClaveUnidad} - {u.Nombre}", Valor = u.ClaveUnidad }).ToArray());

            // ProdServ
            var prodServ = await _prodServSATService.Lista();
            cbbProdServNuevo.InsertarItems(prodServ.Select(p =>
                new OpcionCombo { Texto = $"{p.ClaveProdServ} - {p.Descripcion}", Valor = p.ClaveProdServ }).ToArray());

            cbbProdServEditar.InsertarItems(prodServ.Select(p =>
                new OpcionCombo { Texto = $"{p.ClaveProdServ} - {p.Descripcion}", Valor = p.ClaveProdServ }).ToArray());

            // Objeto Impuesto
            var objetoImp = await _objetoImpService.Lista();
            cbbObjetoImpNuevo.InsertarItems(objetoImp.Select(o =>
                new OpcionCombo { Texto = $"{o.ClaveObjeto} - {o.Descripcion}", Valor = o.ClaveObjeto }).ToArray());

            cbbObjetoImpEditar.InsertarItems(objetoImp.Select(o =>
                new OpcionCombo { Texto = $"{o.ClaveObjeto} - {o.Descripcion}", Valor = o.ClaveObjeto }).ToArray());

            // Impuesto SAT
            var impuestos = await _impuestoSATService.Lista();
            cbbImpuestoNuevo.InsertarItems(impuestos.Select(i =>
                new OpcionCombo { Texto = $"{i.ClaveImpuesto} - {i.Descripcion}", Valor = i.ClaveImpuesto }).ToArray());

            cbbImpuestoEditar.InsertarItems(impuestos.Select(i =>
                new OpcionCombo { Texto = $"{i.ClaveImpuesto} - {i.Descripcion}", Valor = i.ClaveImpuesto }).ToArray());
        }

        // ============================================================
        // LISTA DE PRODUCTOS
        // ============================================================
        private async Task MostrarProductos(string buscar = "")
        {
            var listaProductos = await _productoService.Lista(buscar);

            var listaVM = listaProductos.Select(item => new ProductoVM
            {
                IdProducto = item.IdProducto,
                Codigo = item.Codigo,
                Descripcion = item.Descripcion,
                Categoria = item.RefCategoria.Nombre,
                IdCategoria = item.RefCategoria.IdCategoria,
                PrecioCompra = item.PrecioCompra.ToString("0.00"),
                PrecioVenta = item.PrecioVenta.ToString("0.00"),
                Cantidad = item.Cantidad,
                Activo = item.Activo,
                Habilitado = item.Activo == 1 ? "Sí" : "No",
                ClaveProdServSAT = item.ClaveProdServSAT,
                ClaveUnidadSAT = item.ClaveUnidadSAT,
                ClaveMedidaLocal = item.ClaveMedidaLocal,
                ObjetoImp = item.ObjetoImp,
                Impuesto = item.Impuesto
            }).ToList();

            dgvProductos.DataSource = listaVM;

            dgvProductos.Columns["IdProducto"].Visible = false;
            dgvProductos.Columns["IdCategoria"].Visible = false;
            dgvProductos.Columns["Activo"].Visible = false;

            dgvProductos.Columns["Descripcion"].Width = 250;
        }

        private async Task CargarCategorias()
        {
            var listaCategoria = await _categoriaService.Lista();

            var items = listaCategoria
                .Where(item => item.Activo == 1)
                .Select(item => new OpcionCombo { Texto = item.Nombre, Valor = item.IdCategoria })
                .ToArray();

            cbbCategoriaNuevo.InsertarItems(items);
            cbbCategoriaEditar.InsertarItems(items);

            OpcionCombo[] itemsHabilitado = new OpcionCombo[]
            {
                new OpcionCombo{Texto="Sí", Valor=1},
                new OpcionCombo{Texto="No", Valor=0},
            };
            cbbHabilitado.InsertarItems(itemsHabilitado);
        }

        // ============================================================
        // PESTAÑAS
        // ============================================================
        public void MostrarTab(string tabName)
        {
            var Tabs = new TabPage[] { tabLista, tabNuevo, tabEditar };

            foreach (var t in Tabs)
                t.Parent = t.Name == tabName ? tabControlMain : null;
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await MostrarProductos(txbBuscar.Text);
        }

        private void btnNuevoLista_Click(object sender, EventArgs e)
        {
            MostrarTab(tabNuevo.Name);
            LimpiarNuevo();
        }

        private void LimpiarNuevo()
        {
            txbCodigoNuevo.Text = "";
            txbDescripcionNuevo.Text = "";
            txbPrecioCompraNuevo.Text = "";
            txbPrecioVentaNuevo.Text = "";
            txbCantidadNuevo.Value = 0;

            cbbCategoriaNuevo.SelectedIndex = -1;
            cbbMedidaLocalNuevo.SelectedIndex = -1;
            cbbUnidadSATNuevo.SelectedIndex = -1;
            cbbProdServNuevo.SelectedIndex = -1;
            cbbObjetoImpNuevo.SelectedIndex = -1;
            cbbImpuestoNuevo.SelectedIndex = -1;
        }

        private void btnVolverNuevo_Click(object sender, EventArgs e)
        {
            MostrarTab(tabLista.Name);
        }

        // ============================================================
        // NUEVO PRODUCTO
        // ============================================================
        private async void btnGuardaNuevo_Click(object sender, EventArgs e)
        {
            if (!ValidarNuevo()) return;

            decimal pc = Convert.ToDecimal(txbPrecioCompraNuevo.Text);
            decimal pv = Convert.ToDecimal(txbPrecioVentaNuevo.Text);

            var p = new Producto
            {
                RefCategoria = new Categoria { IdCategoria = ((OpcionCombo)cbbCategoriaNuevo.SelectedItem).Valor },
                Codigo = txbCodigoNuevo.Text.Trim(),
                Descripcion = txbDescripcionNuevo.Text.Trim(),
                PrecioCompra = pc,
                PrecioVenta = pv,
                Cantidad = (int)txbCantidadNuevo.Value,

                ClaveMedidaLocal = ((OpcionCombo)cbbMedidaLocalNuevo.SelectedItem).Valor.ToString(),
                ClaveUnidadSAT = ((OpcionCombo)cbbUnidadSATNuevo.SelectedItem).Valor.ToString(),
                ClaveProdServSAT = ((OpcionCombo)cbbProdServNuevo.SelectedItem).Valor.ToString(),
                ObjetoImp = ((OpcionCombo)cbbObjetoImpNuevo.SelectedItem).Valor.ToString(),
                Impuesto = ((OpcionCombo)cbbImpuestoNuevo.SelectedItem).Valor.ToString(),
            };

            var resp = await _productoService.Crear(p);
            if (resp != "")
            {
                MessageBox.Show(resp);
                return;
            }

            await MostrarProductos();
            MostrarTab(tabLista.Name);
        }

        private bool ValidarNuevo()
        {
            if (string.IsNullOrWhiteSpace(txbCodigoNuevo.Text)) { MessageBox.Show("Código requerido"); return false; }
            if (string.IsNullOrWhiteSpace(txbDescripcionNuevo.Text)) { MessageBox.Show("Descripción requerida"); return false; }
            if (string.IsNullOrWhiteSpace(txbPrecioCompraNuevo.Text)) return false;
            if (string.IsNullOrWhiteSpace(txbPrecioVentaNuevo.Text)) return false;
            if (cbbCategoriaNuevo.SelectedItem == null) return false;
            if (cbbMedidaLocalNuevo.SelectedItem == null) return false;
            if (cbbUnidadSATNuevo.SelectedItem == null) return false;
            if (cbbProdServNuevo.SelectedItem == null) return false;
            if (cbbObjetoImpNuevo.SelectedItem == null) return false;
            if (cbbImpuestoNuevo.SelectedItem == null) return false;

            return true;
        }

        // ============================================================
        // EDITAR PRODUCTO
        // ============================================================
        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProductos.Columns[e.ColumnIndex].Name != "ColumnaAccion") return;

            var selected = (ProductoVM)dgvProductos.CurrentRow.DataBoundItem;

            txbCodigoEditar.Text = selected.Codigo;
            txbDescripcionEditar.Text = selected.Descripcion;
            txbPrecioCompraEditar.Text = selected.PrecioCompra;
            txbPrecioVentaEditar.Text = selected.PrecioVenta;
            txbCantidadEditar.Value = selected.Cantidad;

            cbbCategoriaEditar.EstablecerValor(selected.IdCategoria);
            cbbHabilitado.EstablecerValor(selected.Activo);

            cbbMedidaLocalEditar.EstablecerValor(selected.ClaveMedidaLocal);
            cbbUnidadSATEditar.EstablecerValor(selected.ClaveUnidadSAT);
            cbbProdServEditar.EstablecerValor(selected.ClaveProdServSAT);
            cbbObjetoImpEditar.EstablecerValor(selected.ObjetoImp);
            cbbImpuestoEditar.EstablecerValor(selected.Impuesto);

            MostrarTab(tabEditar.Name);
        }

        private async void btnGuardarEditar_Click(object sender, EventArgs e)
        {
            if (!ValidarEditar()) return;

            var selected = (ProductoVM)dgvProductos.CurrentRow.DataBoundItem;

            var p = new Producto
            {
                IdProducto = selected.IdProducto,

                RefCategoria = new Categoria { IdCategoria = ((OpcionCombo)cbbCategoriaEditar.SelectedItem).Valor },

                Codigo = txbCodigoEditar.Text.Trim(),
                Descripcion = txbDescripcionEditar.Text.Trim(),
                PrecioCompra = Convert.ToDecimal(txbPrecioCompraEditar.Text),
                PrecioVenta = Convert.ToDecimal(txbPrecioVentaEditar.Text),
                Cantidad = (int)txbCantidadEditar.Value,
                Activo = ((OpcionCombo)cbbHabilitado.SelectedItem).Valor,

                ClaveMedidaLocal = ((OpcionCombo)cbbMedidaLocalEditar.SelectedItem).Valor.ToString(),
                ClaveUnidadSAT = ((OpcionCombo)cbbUnidadSATEditar.SelectedItem).Valor.ToString(),
                ClaveProdServSAT = ((OpcionCombo)cbbProdServEditar.SelectedItem).Valor.ToString(),
                ObjetoImp = ((OpcionCombo)cbbObjetoImpEditar.SelectedItem).Valor.ToString(),
                Impuesto = ((OpcionCombo)cbbImpuestoEditar.SelectedItem).Valor.ToString()
            };

            var resp = await _productoService.Editar(p);

            if (resp != "")
            {
                MessageBox.Show(resp);
                return;
            }

            await MostrarProductos();
            MostrarTab(tabLista.Name);
        }

        private bool ValidarEditar()
        {
            if (string.IsNullOrWhiteSpace(txbCodigoEditar.Text)) return false;
            if (string.IsNullOrWhiteSpace(txbDescripcionEditar.Text)) return false;
            if (cbbCategoriaEditar.SelectedItem == null) return false;

            return true;
        }

        private void btnVolverEditar_Click(object sender, EventArgs e)
        {
            MostrarTab(tabLista.Name);
        }
    }
}
