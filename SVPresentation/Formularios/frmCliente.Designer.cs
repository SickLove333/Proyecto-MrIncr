namespace SVPresentation.Formularios
{
    partial class frmCliente
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabLista = new System.Windows.Forms.TabPage();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txbBuscar = new System.Windows.Forms.TextBox();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.ColEditar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnNuevo = new System.Windows.Forms.Button();

            this.tabNuevo = new System.Windows.Forms.TabPage();
            this.btnVolverNuevo = new System.Windows.Forms.Button();
            this.btnGuardarNuevo = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txbNombreNuevo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txbRFCNuevo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txbCPNuevo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbRegimenNuevo = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txbCorreoNuevo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txbTelefonoNuevo = new System.Windows.Forms.TextBox();

            this.tabEditar = new System.Windows.Forms.TabPage();
            this.btnVolverEditar = new System.Windows.Forms.Button();
            this.btnGuardarEditar = new System.Windows.Forms.Button();
            this.lblIdClienteEditar = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txbNombreEditar = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txbRFCEditar = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txbCPEditar = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cbbRegimenEditar = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txbCorreoEditar = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txbTelefonoEditar = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cbbEstadoEditar = new System.Windows.Forms.ComboBox();

            // TabControl
            this.tabControl.Controls.Add(this.tabLista);
            this.tabControl.Controls.Add(this.tabNuevo);
            this.tabControl.Controls.Add(this.tabEditar);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.SelectedIndex = 0;

            // TAB LISTA
            this.tabLista.Controls.Add(this.dgvClientes);
            this.tabLista.Controls.Add(this.txbBuscar);
            this.tabLista.Controls.Add(this.btnBuscar);
            this.tabLista.Controls.Add(this.btnNuevo);
            this.tabLista.Location = new System.Drawing.Point(4, 29);
            this.tabLista.Text = "Lista";
            this.tabLista.UseVisualStyleBackColor = true;

            // Buscar
            this.txbBuscar.Location = new System.Drawing.Point(20, 20);
            this.txbBuscar.Size = new System.Drawing.Size(300, 27);

            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Location = new System.Drawing.Point(330, 18);
            this.btnBuscar.Size = new System.Drawing.Size(100, 30);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // Botón Nuevo
            this.btnNuevo.Text = "Nuevo Cliente";
            this.btnNuevo.Location = new System.Drawing.Point(450, 18);
            this.btnNuevo.Size = new System.Drawing.Size(150, 30);
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            // DataGridView
            this.dgvClientes.Location = new System.Drawing.Point(20, 60);
            this.dgvClientes.Size = new System.Drawing.Size(760, 400);
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientes_CellContentClick);

            // Columna Editar
            this.ColEditar.HeaderText = "Editar";
            this.ColEditar.Name = "ColEditar";
            this.ColEditar.Text = "Editar";
            this.ColEditar.UseColumnTextForButtonValue = true;
            this.ColEditar.Width = 80;
            this.dgvClientes.Columns.Add(this.ColEditar);

            // =====================================================
            // TAB NUEVO
            // =====================================================

            this.tabNuevo.Location = new System.Drawing.Point(4, 29);
            this.tabNuevo.Text = "Nuevo Cliente";
            this.tabNuevo.UseVisualStyleBackColor = true;

            this.btnVolverNuevo.Text = "Volver";
            this.btnVolverNuevo.Location = new System.Drawing.Point(20, 330);
            this.btnVolverNuevo.Click += new System.EventHandler(this.btnVolverNuevo_Click);

            this.btnGuardarNuevo.Text = "Guardar";
            this.btnGuardarNuevo.Location = new System.Drawing.Point(150, 330);
            this.btnGuardarNuevo.Click += new System.EventHandler(this.btnGuardarNuevo_Click);

            int y1 = 40;

            // Nombre
            this.label2.Text = "Nombre Completo:";
            this.label2.Location = new System.Drawing.Point(20, y1);
            this.txbNombreNuevo.Location = new System.Drawing.Point(170, y1);
            this.txbNombreNuevo.Size = new System.Drawing.Size(250, 27);

            // RFC
            y1 += 40;
            this.label3.Text = "RFC:";
            this.label3.Location = new System.Drawing.Point(20, y1);
            this.txbRFCNuevo.Location = new System.Drawing.Point(170, y1);
            this.txbRFCNuevo.Size = new System.Drawing.Size(250, 27);

            // CP
            y1 += 40;
            this.label4.Text = "Código Postal:";
            this.label4.Location = new System.Drawing.Point(20, y1);
            this.txbCPNuevo.Location = new System.Drawing.Point(170, y1);
            this.txbCPNuevo.Size = new System.Drawing.Size(250, 27);

            // Régimen
            y1 += 40;
            this.label5.Text = "Régimen Fiscal:";
            this.label5.Location = new System.Drawing.Point(20, y1);
            this.cbbRegimenNuevo.Location = new System.Drawing.Point(170, y1);
            this.cbbRegimenNuevo.Size = new System.Drawing.Size(250, 28);
            this.cbbRegimenNuevo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Correo
            y1 += 40;
            this.label6.Text = "Correo:";
            this.label6.Location = new System.Drawing.Point(20, y1);
            this.txbCorreoNuevo.Location = new System.Drawing.Point(170, y1);
            this.txbCorreoNuevo.Size = new System.Drawing.Size(250, 27);

            // Teléfono
            y1 += 40;
            this.label7.Text = "Teléfono:";
            this.label7.Location = new System.Drawing.Point(20, y1);
            this.txbTelefonoNuevo.Location = new System.Drawing.Point(170, y1);
            this.txbTelefonoNuevo.Size = new System.Drawing.Size(250, 27);

            // Añadir controles
            this.tabNuevo.Controls.Add(this.label2);
            this.tabNuevo.Controls.Add(this.txbNombreNuevo);
            this.tabNuevo.Controls.Add(this.label3);
            this.tabNuevo.Controls.Add(this.txbRFCNuevo);
            this.tabNuevo.Controls.Add(this.label4);
            this.tabNuevo.Controls.Add(this.txbCPNuevo);
            this.tabNuevo.Controls.Add(this.label5);
            this.tabNuevo.Controls.Add(this.cbbRegimenNuevo);
            this.tabNuevo.Controls.Add(this.label6);
            this.tabNuevo.Controls.Add(this.txbCorreoNuevo);
            this.tabNuevo.Controls.Add(this.label7);
            this.tabNuevo.Controls.Add(this.txbTelefonoNuevo);
            this.tabNuevo.Controls.Add(this.btnGuardarNuevo);
            this.tabNuevo.Controls.Add(this.btnVolverNuevo);

            // =====================================================
            // TAB EDITAR
            // =====================================================

            this.tabEditar.Location = new System.Drawing.Point(4, 29);
            this.tabEditar.Text = "Editar Cliente";
            this.tabEditar.UseVisualStyleBackColor = true;

            this.btnVolverEditar.Text = "Volver";
            this.btnVolverEditar.Location = new System.Drawing.Point(20, 360);
            this.btnVolverEditar.Click += new System.EventHandler(this.btnVolverEditar_Click);

            this.btnGuardarEditar.Text = "Guardar Cambios";
            this.btnGuardarEditar.Location = new System.Drawing.Point(150, 360);
            this.btnGuardarEditar.Click += new System.EventHandler(this.btnGuardarEditar_Click);

            int y2 = 40;

            // ID
            this.label10.Text = "ID Cliente:";
            this.label10.Location = new System.Drawing.Point(20, y2);
            this.lblIdClienteEditar.Location = new System.Drawing.Point(170, y2);
            this.lblIdClienteEditar.AutoSize = true;

            // Nombre
            y2 += 40;
            this.label11.Text = "Nombre Completo:";
            this.label11.Location = new System.Drawing.Point(20, y2);
            this.txbNombreEditar.Location = new System.Drawing.Point(170, y2);
            this.txbNombreEditar.Size = new System.Drawing.Size(250, 27);

            // RFC
            y2 += 40;
            this.label12.Text = "RFC:";
            this.label12.Location = new System.Drawing.Point(20, y2);
            this.txbRFCEditar.Location = new System.Drawing.Point(170, y2);
            this.txbRFCEditar.Size = new System.Drawing.Size(250, 27);

            // CP
            y2 += 40;
            this.label13.Text = "Código Postal:";
            this.label13.Location = new System.Drawing.Point(20, y2);
            this.txbCPEditar.Location = new System.Drawing.Point(170, y2);
            this.txbCPEditar.Size = new System.Drawing.Size(250, 27);

            // Régimen
            y2 += 40;
            this.label14.Text = "Régimen Fiscal:";
            this.label14.Location = new System.Drawing.Point(20, y2);
            this.cbbRegimenEditar.Location = new System.Drawing.Point(170, y2);
            this.cbbRegimenEditar.Size = new System.Drawing.Size(250, 28);
            this.cbbRegimenEditar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Correo
            y2 += 40;
            this.label15.Text = "Correo:";
            this.label15.Location = new System.Drawing.Point(20, y2);
            this.txbCorreoEditar.Location = new System.Drawing.Point(170, y2);
            this.txbCorreoEditar.Size = new System.Drawing.Size(250, 27);

            // Teléfono
            y2 += 40;
            this.label16.Text = "Teléfono:";
            this.label16.Location = new System.Drawing.Point(20, y2);
            this.txbTelefonoEditar.Location = new System.Drawing.Point(170, y2);
            this.txbTelefonoEditar.Size = new System.Drawing.Size(250, 27);

            // Estado
            y2 += 40;
            this.cbbEstadoEditar.Location = new System.Drawing.Point(170, y2);
            this.cbbEstadoEditar.Size = new System.Drawing.Size(250, 28);
            this.cbbEstadoEditar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Añadir controles Editar
            this.tabEditar.Controls.Add(this.label10);
            this.tabEditar.Controls.Add(this.lblIdClienteEditar);
            this.tabEditar.Controls.Add(this.label11);
            this.tabEditar.Controls.Add(this.txbNombreEditar);
            this.tabEditar.Controls.Add(this.label12);
            this.tabEditar.Controls.Add(this.txbRFCEditar);
            this.tabEditar.Controls.Add(this.label13);
            this.tabEditar.Controls.Add(this.txbCPEditar);
            this.tabEditar.Controls.Add(this.label14);
            this.tabEditar.Controls.Add(this.cbbRegimenEditar);
            this.tabEditar.Controls.Add(this.label15);
            this.tabEditar.Controls.Add(this.txbCorreoEditar);
            this.tabEditar.Controls.Add(this.label16);
            this.tabEditar.Controls.Add(this.txbTelefonoEditar);
            this.tabEditar.Controls.Add(this.cbbEstadoEditar);
            this.tabEditar.Controls.Add(this.btnVolverEditar);
            this.tabEditar.Controls.Add(this.btnGuardarEditar);

            // FORM SETTINGS
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.tabControl);
            this.Text = "Gestión de Clientes";
            this.Load += new System.EventHandler(this.frmCliente_Load);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabLista;
        private System.Windows.Forms.TabPage tabNuevo;
        private System.Windows.Forms.TabPage tabEditar;

        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.DataGridViewButtonColumn ColEditar;

        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.TextBox txbBuscar;

        private System.Windows.Forms.Button btnGuardarNuevo;
        private System.Windows.Forms.Button btnVolverNuevo;

        private System.Windows.Forms.TextBox txbNombreNuevo;
        private System.Windows.Forms.TextBox txbRFCNuevo;
        private System.Windows.Forms.TextBox txbCPNuevo;
        private System.Windows.Forms.ComboBox cbbRegimenNuevo;
        private System.Windows.Forms.TextBox txbCorreoNuevo;
        private System.Windows.Forms.TextBox txbTelefonoNuevo;

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;

        private System.Windows.Forms.Button btnGuardarEditar;
        private System.Windows.Forms.Button btnVolverEditar;
        private System.Windows.Forms.Label lblIdClienteEditar;

        private System.Windows.Forms.TextBox txbNombreEditar;
        private System.Windows.Forms.TextBox txbRFCEditar;
        private System.Windows.Forms.TextBox txbCPEditar;
        private System.Windows.Forms.ComboBox cbbRegimenEditar;
        private System.Windows.Forms.TextBox txbCorreoEditar;
        private System.Windows.Forms.TextBox txbTelefonoEditar;
        private System.Windows.Forms.ComboBox cbbEstadoEditar;

        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
    }
}
