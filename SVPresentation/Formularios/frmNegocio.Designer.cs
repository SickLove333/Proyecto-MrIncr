namespace SVPresentation.Formularios
{
    partial class frmNegocio
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txbRazonSocial = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txbRFC = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txbCodigoPostal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbRegimenFiscal = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txbDireccion = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txbTelefono = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txbCorreo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txbSimboloMoneda = new System.Windows.Forms.TextBox();

            this.groupBoxLogo = new System.Windows.Forms.GroupBox();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.btnBuscarImagen = new System.Windows.Forms.Button();
            this.txbRutaImagen = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();

            this.btnGuardar = new System.Windows.Forms.Button();

            // ============================================================
            // GROUPBOX INFO NEGOCIO
            // ============================================================
            this.groupBoxInfo.Text = "Información del Negocio";
            this.groupBoxInfo.Location = new System.Drawing.Point(20, 20);
            this.groupBoxInfo.Size = new System.Drawing.Size(450, 400);

            int y = 40;

            // RAZÓN SOCIAL
            this.label1.Text = "Razón Social:";
            this.label1.Location = new System.Drawing.Point(20, y);
            this.txbRazonSocial.Location = new System.Drawing.Point(160, y - 3);
            this.txbRazonSocial.Size = new System.Drawing.Size(250, 27);

            // RFC
            y += 45;
            this.label2.Text = "RFC:";
            this.label2.Location = new System.Drawing.Point(20, y);
            this.txbRFC.Location = new System.Drawing.Point(160, y - 3);
            this.txbRFC.Size = new System.Drawing.Size(250, 27);

            // CÓDIGO POSTAL
            y += 45;
            this.label3.Text = "Código Postal:";
            this.label3.Location = new System.Drawing.Point(20, y);
            this.txbCodigoPostal.Location = new System.Drawing.Point(160, y - 3);
            this.txbCodigoPostal.Size = new System.Drawing.Size(250, 27);

            // RÉGIMEN FISCAL
            y += 45;
            this.label4.Text = "Régimen Fiscal SAT:";
            this.label4.Location = new System.Drawing.Point(20, y);
            this.cbbRegimenFiscal.Location = new System.Drawing.Point(160, y - 3);
            this.cbbRegimenFiscal.Size = new System.Drawing.Size(250, 28);
            this.cbbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // DIRECCIÓN
            y += 45;
            this.label5.Text = "Dirección:";
            this.label5.Location = new System.Drawing.Point(20, y);
            this.txbDireccion.Location = new System.Drawing.Point(160, y - 3);
            this.txbDireccion.Size = new System.Drawing.Size(250, 27);

            // TELÉFONO
            y += 45;
            this.label6.Text = "Teléfono:";
            this.label6.Location = new System.Drawing.Point(20, y);
            this.txbTelefono.Location = new System.Drawing.Point(160, y - 3);
            this.txbTelefono.Size = new System.Drawing.Size(250, 27);

            // CORREO
            y += 45;
            this.label7.Text = "Correo:";
            this.label7.Location = new System.Drawing.Point(20, y);
            this.txbCorreo.Location = new System.Drawing.Point(160, y - 3);
            this.txbCorreo.Size = new System.Drawing.Size(250, 27);

            // SIMBOLO MONEDA
            y += 45;
            this.label8.Text = "Símbolo Moneda:";
            this.label8.Location = new System.Drawing.Point(20, y);
            this.txbSimboloMoneda.Location = new System.Drawing.Point(160, y - 3);
            this.txbSimboloMoneda.Size = new System.Drawing.Size(120, 27);

            // Agregar controles info
            this.groupBoxInfo.Controls.Add(this.label1);
            this.groupBoxInfo.Controls.Add(this.txbRazonSocial);
            this.groupBoxInfo.Controls.Add(this.label2);
            this.groupBoxInfo.Controls.Add(this.txbRFC);
            this.groupBoxInfo.Controls.Add(this.label3);
            this.groupBoxInfo.Controls.Add(this.txbCodigoPostal);
            this.groupBoxInfo.Controls.Add(this.label4);
            this.groupBoxInfo.Controls.Add(this.cbbRegimenFiscal);
            this.groupBoxInfo.Controls.Add(this.label5);
            this.groupBoxInfo.Controls.Add(this.txbDireccion);
            this.groupBoxInfo.Controls.Add(this.label6);
            this.groupBoxInfo.Controls.Add(this.txbTelefono);
            this.groupBoxInfo.Controls.Add(this.label7);
            this.groupBoxInfo.Controls.Add(this.txbCorreo);
            this.groupBoxInfo.Controls.Add(this.label8);
            this.groupBoxInfo.Controls.Add(this.txbSimboloMoneda);

            // ============================================================
            // GROUPBOX LOGO
            // ============================================================
            this.groupBoxLogo.Text = "Logo del Negocio";
            this.groupBoxLogo.Location = new System.Drawing.Point(490, 20);
            this.groupBoxLogo.Size = new System.Drawing.Size(300, 400);

            // PictureBox
            this.pbLogo.Location = new System.Drawing.Point(25, 40);
            this.pbLogo.Size = new System.Drawing.Size(250, 200);
            this.pbLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Botón buscar imagen
            this.btnBuscarImagen.Text = "Seleccionar Imagen";
            this.btnBuscarImagen.Location = new System.Drawing.Point(25, 260);
            this.btnBuscarImagen.Size = new System.Drawing.Size(250, 35);
            this.btnBuscarImagen.Click += new System.EventHandler(this.btnBuscarImagen_Click);

            // Ruta
            this.label9.Text = "Ruta:";
            this.label9.Location = new System.Drawing.Point(25, 310);
            this.txbRutaImagen.Location = new System.Drawing.Point(25, 330);
            this.txbRutaImagen.Size = new System.Drawing.Size(250, 27);
            this.txbRutaImagen.ReadOnly = true;

            this.groupBoxLogo.Controls.Add(this.pbLogo);
            this.groupBoxLogo.Controls.Add(this.btnBuscarImagen);
            this.groupBoxLogo.Controls.Add(this.label9);
            this.groupBoxLogo.Controls.Add(this.txbRutaImagen);

            // ============================================================
            // BOTÓN GUARDAR
            // ============================================================
            this.btnGuardar.Text = "Guardar Cambios";
            this.btnGuardar.Location = new System.Drawing.Point(335, 440);
            this.btnGuardar.Size = new System.Drawing.Size(200, 40);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // ============================================================
            // FORM SETTINGS
            // ============================================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.ClientSize = new System.Drawing.Size(820, 500);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.groupBoxLogo);
            this.Controls.Add(this.btnGuardar);
            this.Name = "frmNegocio";
            this.Text = "Configuración del Negocio";
            this.Load += new System.EventHandler(this.frmNegocio_Load);

            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.GroupBox groupBoxLogo;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbRazonSocial;

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txbRFC;

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txbCodigoPostal;

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbbRegimenFiscal;

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txbDireccion;

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txbTelefono;

        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txbCorreo;

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txbSimboloMoneda;

        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Button btnBuscarImagen;
        private System.Windows.Forms.TextBox txbRutaImagen;
        private System.Windows.Forms.Label label9;

        private System.Windows.Forms.Button btnGuardar;
    }
}
