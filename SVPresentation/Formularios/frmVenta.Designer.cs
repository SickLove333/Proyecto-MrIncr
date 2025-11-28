namespace SVPresentation.Formularios
{
    partial class frmVenta
    {
        private System.ComponentModel.IContainer components = null;

        // ============================================================
        // Dispose
        // ============================================================
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            { components.Dispose(); }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txbCodigoProducto = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvDetalleVenta = new System.Windows.Forms.DataGridView();

            this.labelCliente = new System.Windows.Forms.Label();
            this.txbNombreCliente = new System.Windows.Forms.TextBox();

            // RFC
            this.labelRFC = new System.Windows.Forms.Label();
            this.txbRFCCliente = new System.Windows.Forms.TextBox();
            this.btnBuscarCliente = new System.Windows.Forms.Button();

            // TOTALES
            this.labelSubTotal = new System.Windows.Forms.Label();
            this.lblSubTotal = new System.Windows.Forms.Label();

            this.labelIva = new System.Windows.Forms.Label();
            this.lblIva = new System.Windows.Forms.Label();

            this.labelTotal = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();

            // Pago
            this.labelPagoCon = new System.Windows.Forms.Label();
            this.txbPagoCon = new System.Windows.Forms.TextBox();

            this.labelCambio = new System.Windows.Forms.Label();
            this.txbCambio = new System.Windows.Forms.TextBox();

            // Tipo comprobante
            this.labelTipoComprobante = new System.Windows.Forms.Label();
            this.cbbTipoComprobante = new System.Windows.Forms.ComboBox();

            // Registrar
            this.btnRegistrar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleVenta)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // LABEL "Código producto"
            // ============================================================
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(25, 20);
            this.label1.Text = "Código producto:";

            // ============================================================
            // txbCodigoProducto
            // ============================================================
            this.txbCodigoProducto.Location = new System.Drawing.Point(150, 18);
            this.txbCodigoProducto.Size = new System.Drawing.Size(180, 23);
            this.txbCodigoProducto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txbCodigoProducto_KeyDown);

            // ============================================================
            // btnBuscar Producto
            // ============================================================
            this.btnBuscar.Location = new System.Drawing.Point(340, 17);
            this.btnBuscar.Size = new System.Drawing.Size(90, 25);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // ============================================================
            // DataGridView Detalle
            // ============================================================
            this.dgvDetalleVenta.Location = new System.Drawing.Point(25, 120);
            this.dgvDetalleVenta.Size = new System.Drawing.Size(800, 260);
            this.dgvDetalleVenta.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetalleVenta_CellContentClick);

            // ============================================================
            // Nombre cliente
            // ============================================================
            this.labelCliente.AutoSize = true;
            this.labelCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCliente.Location = new System.Drawing.Point(25, 60);
            this.labelCliente.Text = "Nombre cliente:";

            this.txbNombreCliente.Location = new System.Drawing.Point(150, 58);
            this.txbNombreCliente.Size = new System.Drawing.Size(200, 23);

            // ============================================================
            // RFC Cliente
            // ============================================================
            this.labelRFC.AutoSize = true;
            this.labelRFC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelRFC.Location = new System.Drawing.Point(380, 60);
            this.labelRFC.Text = "RFC:";

            this.txbRFCCliente.Location = new System.Drawing.Point(420, 58);
            this.txbRFCCliente.Size = new System.Drawing.Size(160, 23);

            this.btnBuscarCliente.Location = new System.Drawing.Point(590, 57);
            this.btnBuscarCliente.Size = new System.Drawing.Size(90, 25);
            this.btnBuscarCliente.Text = "Buscar RFC";
            this.btnBuscarCliente.Click += new System.EventHandler(this.btnBuscarCliente_Click);

            // ============================================================
            // TOTALES
            // ============================================================
            // SubTotal
            this.labelSubTotal.AutoSize = true;
            this.labelSubTotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSubTotal.Location = new System.Drawing.Point(25, 400);
            this.labelSubTotal.Text = "SubTotal:";

            this.lblSubTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubTotal.Location = new System.Drawing.Point(100, 400);
            this.lblSubTotal.Size = new System.Drawing.Size(100, 23);
            this.lblSubTotal.Text = "0.00";

            // IVA
            this.labelIva.AutoSize = true;
            this.labelIva.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelIva.Location = new System.Drawing.Point(25, 430);
            this.labelIva.Text = "IVA (16%):";

            this.lblIva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIva.Location = new System.Drawing.Point(100, 430);
            this.lblIva.Size = new System.Drawing.Size(100, 23);
            this.lblIva.Text = "0.00";

            // TOTAL
            this.labelTotal.AutoSize = true;
            this.labelTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelTotal.Location = new System.Drawing.Point(25, 460);
            this.labelTotal.Text = "TOTAL:";

            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(100, 460);
            this.lblTotal.Size = new System.Drawing.Size(120, 25);
            this.lblTotal.Text = "0.00";

            // ============================================================
            // Pago con / Cambio
            // ============================================================
            this.labelPagoCon.AutoSize = true;
            this.labelPagoCon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPagoCon.Location = new System.Drawing.Point(300, 400);
            this.labelPagoCon.Text = "Pago con:";

            this.txbPagoCon.Location = new System.Drawing.Point(370, 398);
            this.txbPagoCon.Size = new System.Drawing.Size(100, 23);
            this.txbPagoCon.KeyDown += new KeyEventHandler(this.txbPagoCon_KeyDown);

            this.labelCambio.AutoSize = true;
            this.labelCambio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCambio.Location = new System.Drawing.Point(300, 430);
            this.labelCambio.Text = "Cambio:";

            this.txbCambio.Location = new System.Drawing.Point(370, 428);
            this.txbCambio.Size = new System.Drawing.Size(100, 23);
            this.txbCambio.ReadOnly = true;

            // ============================================================
            // Tipo de comprobante
            // ============================================================
            this.labelTipoComprobante.AutoSize = true;
            this.labelTipoComprobante.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTipoComprobante.Location = new System.Drawing.Point(300, 460);
            this.labelTipoComprobante.Text = "Tipo:";

            this.cbbTipoComprobante.Location = new System.Drawing.Point(370, 458);
            this.cbbTipoComprobante.Size = new System.Drawing.Size(120, 23);

            // ============================================================
            // Botón Registrar
            // ============================================================
            this.btnRegistrar.Location = new System.Drawing.Point(650, 440);
            this.btnRegistrar.Size = new System.Drawing.Size(150, 40);
            this.btnRegistrar.Text = "Registrar Venta";
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            // ============================================================
            // FORM
            // ============================================================
            this.ClientSize = new System.Drawing.Size(870, 510);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txbCodigoProducto);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dgvDetalleVenta);

            this.Controls.Add(this.labelCliente);
            this.Controls.Add(this.txbNombreCliente);

            this.Controls.Add(this.labelRFC);
            this.Controls.Add(this.txbRFCCliente);
            this.Controls.Add(this.btnBuscarCliente);

            this.Controls.Add(this.labelSubTotal);
            this.Controls.Add(this.lblSubTotal);

            this.Controls.Add(this.labelIva);
            this.Controls.Add(this.lblIva);

            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.lblTotal);

            this.Controls.Add(this.labelPagoCon);
            this.Controls.Add(this.txbPagoCon);

            this.Controls.Add(this.labelCambio);
            this.Controls.Add(this.txbCambio);

            this.Controls.Add(this.labelTipoComprobante);
            this.Controls.Add(this.cbbTipoComprobante);

            this.Controls.Add(this.btnRegistrar);

            this.Text = "Registrar Venta";
            this.Load += new System.EventHandler(this.frmVenta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleVenta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbCodigoProducto;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvDetalleVenta;

        private System.Windows.Forms.Label labelCliente;
        private System.Windows.Forms.TextBox txbNombreCliente;

        private System.Windows.Forms.Label labelRFC;
        private System.Windows.Forms.TextBox txbRFCCliente;
        private System.Windows.Forms.Button btnBuscarCliente;

        private System.Windows.Forms.Label labelSubTotal;
        private System.Windows.Forms.Label lblSubTotal;

        private System.Windows.Forms.Label labelIva;
        private System.Windows.Forms.Label lblIva;

        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Label lblTotal;

        private System.Windows.Forms.Label labelPagoCon;
        private System.Windows.Forms.TextBox txbPagoCon;

        private System.Windows.Forms.Label labelCambio;
        private System.Windows.Forms.TextBox txbCambio;

        private System.Windows.Forms.Label labelTipoComprobante;
        private System.Windows.Forms.ComboBox cbbTipoComprobante;

        private System.Windows.Forms.Button btnRegistrar;
    }
}
