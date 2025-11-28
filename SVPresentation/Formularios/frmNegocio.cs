using SVRepository.Entities;
using SVServices.Interfaces;
using SVServices.Recursos.Cloudinary;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SVPresentation.Formularios
{
    public partial class frmNegocio : Form
    {
        private readonly INegocioService _negocioService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IRegimenFiscalSATService _regimenService;

        private OpenFileDialog _openFileDialog = new OpenFileDialog();
        private Negocio _negocioActual = new Negocio();

        public frmNegocio(INegocioService negocioService,
                          ICloudinaryService cloudinaryService,
                          IRegimenFiscalSATService regimenService)
        {
            InitializeComponent();
            _negocioService = negocioService;
            _cloudinaryService = cloudinaryService;
            _regimenService = regimenService;
        }

        // ============================================================
        // LOAD
        // ============================================================
        private async void frmNegocio_Load(object sender, EventArgs e)
        {
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            _openFileDialog.Filter = "Imágenes (*.jpg;*.png)|*.jpg;*.png";

            await CargarRegimenes();
            await CargarNegocio();
        }

        // ============================================================
        // Cargar catálogo SAT (Régimen Fiscal)
        // ============================================================
        private async Task CargarRegimenes()
        {
            var lista = await _regimenService.Lista();

            var items = lista.ConvertAll(r =>
                new Utilidades.Objetos.OpcionCombo
                {
                    Texto = $"{r.IdRegimenFiscal} - {r.Descripcion}",
                    Valor = r.IdRegimenFiscal
                });

            cbbRegimenFiscal.InsertarItems(items.ToArray());
        }

        // ============================================================
        // Cargar datos de negocio
        // ============================================================
        private async Task CargarNegocio()
        {
            _negocioActual = await _negocioService.Obtener();

            if (_negocioActual == null)
            {
                MessageBox.Show("No se pudieron cargar los datos del negocio.");
                return;
            }

            // Datos generales
            txbRazonSocial.Text = _negocioActual.RazonSocial;
            txbRFC.Text = _negocioActual.RFC;
            txbCodigoPostal.Text = _negocioActual.CodigoPostal;
            txbDireccion.Text = _negocioActual.Direccion;
            txbTelefono.Text = _negocioActual.Telefono;
            txbCorreo.Text = _negocioActual.Correo;
            txbSimboloMoneda.Text = _negocioActual.SimboloMoneda;

            // Régimen Fiscal SAT
            if (_negocioActual.IdRegimenFiscal > 0)
                cbbRegimenFiscal.EstablecerValor(_negocioActual.IdRegimenFiscal);

            // Logo
            if (!string.IsNullOrWhiteSpace(_negocioActual.UrlLogo))
                pbLogo.ImageLocation = _negocioActual.UrlLogo;
        }

        // ============================================================
        // Seleccionar imagen
        // ============================================================
        private void btnBuscarImagen_Click(object sender, EventArgs e)
        {
            if (_openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txbRutaImagen.Text = _openFileDialog.FileName;
                pbLogo.Image = Image.FromFile(_openFileDialog.FileName);
            }
        }

        // ============================================================
        // Guardar (Actualizar)
        // ============================================================
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            // VALIDACIONES
            if (!ValidarCampos())
                return;

            // Si seleccionaron imagen, subirla
            if (!string.IsNullOrWhiteSpace(txbRutaImagen.Text))
                await SubirImagen();

            // Actualizar datos del negocio
            await GuardarDatosNegocio();

            MessageBox.Show("La información del negocio fue actualizada correctamente.",
                            "Correcto",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            await CargarNegocio();
        }

        // ============================================================
        // VALIDAR CAMPOS
        // ============================================================
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txbRazonSocial.Text))
            {
                MessageBox.Show("Debe ingresar la Razón Social.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txbRFC.Text) || txbRFC.Text.Length < 12 || txbRFC.Text.Length > 13)
            {
                MessageBox.Show("Debe ingresar un RFC válido (12 o 13 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txbCodigoPostal.Text) || txbCodigoPostal.Text.Length != 5)
            {
                MessageBox.Show("Debe ingresar un Código Postal válido (5 dígitos).");
                return false;
            }

            if (cbbRegimenFiscal.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un Régimen Fiscal del SAT.");
                return false;
            }

            return true;
        }

        // ============================================================
        // SUBIR IMAGEN
        // ============================================================
        private async Task SubirImagen()
        {
            // Subir logo nuevo
            var imgResult = await _cloudinaryService.SubirImagen(
                _openFileDialog.SafeFileName,
                _openFileDialog.OpenFile());

            if (string.IsNullOrWhiteSpace(imgResult.PublicId))
            {
                MessageBox.Show("No se pudo subir la imagen. Intente de nuevo.");
                return;
            }

            // Si existía un logo anterior, eliminarlo
            if (!string.IsNullOrWhiteSpace(_negocioActual.NombreLogo))
                await _cloudinaryService.EliminarImagen(_negocioActual.NombreLogo);

            _negocioActual.NombreLogo = imgResult.PublicId;
            _negocioActual.UrlLogo = imgResult.SecureUrl;
        }

        // ============================================================
        // GUARDAR INFORMACIÓN DEL NEGOCIO
        // ============================================================
        private async Task GuardarDatosNegocio()
        {
            var regimen = (Utilidades.Objetos.OpcionCombo)cbbRegimenFiscal.SelectedItem;

            _negocioActual.RazonSocial = txbRazonSocial.Text.Trim();
            _negocioActual.RFC = txbRFC.Text.Trim().ToUpper();
            _negocioActual.CodigoPostal = txbCodigoPostal.Text.Trim();
            _negocioActual.IdRegimenFiscal = regimen.Valor;
            _negocioActual.Direccion = txbDireccion.Text.Trim();
            _negocioActual.Telefono = txbTelefono.Text.Trim();
            _negocioActual.Correo = txbCorreo.Text.Trim();
            _negocioActual.SimboloMoneda = txbSimboloMoneda.Text.Trim();

            await _negocioService.Editar(_negocioActual);
        }
    }
}
