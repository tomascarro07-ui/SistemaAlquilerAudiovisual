namespace AlquilerAudiovisual.Desktop.Clientes
{
    partial class FrmListadoClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvClientes = new DataGridView();
            ColIdCliente = new DataGridViewTextBoxColumn();
            ColDocumento = new DataGridViewTextBoxColumn();
            ColNombre = new DataGridViewTextBoxColumn();
            ColTelefono = new DataGridViewTextBoxColumn();
            ColCorreo = new DataGridViewTextBoxColumn();
            ColDireccion = new DataGridViewTextBoxColumn();
            ColActivo = new DataGridViewTextBoxColumn();
            ColTipoCliente = new DataGridViewTextBoxColumn();
            btnDesactivarUsuario = new Button();
            btnActivarUsuario = new Button();
            btnEditarDatos = new Button();
            btnAgregarUsuario = new Button();
            btnVolver = new Button();
            lblVerSeparado = new Label();
            cbVerTipos = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = SystemColors.Window;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Columns.AddRange(new DataGridViewColumn[] { ColIdCliente, ColDocumento, ColNombre, ColTelefono, ColCorreo, ColDireccion, ColActivo, ColTipoCliente });
            dgvClientes.Location = new Point(12, 63);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(776, 381);
            dgvClientes.TabIndex = 0;
            // 
            // ColIdCliente
            // 
            ColIdCliente.DataPropertyName = "IdCliente";
            ColIdCliente.HeaderText = "ID";
            ColIdCliente.Name = "ColIdCliente";
            ColIdCliente.ReadOnly = true;
            // 
            // ColDocumento
            // 
            ColDocumento.DataPropertyName = "Documento";
            ColDocumento.HeaderText = "Documento";
            ColDocumento.Name = "ColDocumento";
            ColDocumento.ReadOnly = true;
            // 
            // ColNombre
            // 
            ColNombre.DataPropertyName = "Nombre";
            ColNombre.HeaderText = "Nombre";
            ColNombre.Name = "ColNombre";
            ColNombre.ReadOnly = true;
            // 
            // ColTelefono
            // 
            ColTelefono.DataPropertyName = "Telefono";
            ColTelefono.HeaderText = "Telefono";
            ColTelefono.Name = "ColTelefono";
            ColTelefono.ReadOnly = true;
            // 
            // ColCorreo
            // 
            ColCorreo.DataPropertyName = "Correo";
            ColCorreo.HeaderText = "Correo";
            ColCorreo.Name = "ColCorreo";
            ColCorreo.ReadOnly = true;
            // 
            // ColDireccion
            // 
            ColDireccion.DataPropertyName = "Direccion";
            ColDireccion.HeaderText = "Direccion";
            ColDireccion.Name = "ColDireccion";
            ColDireccion.ReadOnly = true;
            // 
            // ColActivo
            // 
            ColActivo.DataPropertyName = "Activo";
            ColActivo.HeaderText = "Activo";
            ColActivo.Name = "ColActivo";
            ColActivo.ReadOnly = true;
            // 
            // ColTipoCliente
            // 
            ColTipoCliente.DataPropertyName = "TipoCliente";
            ColTipoCliente.HeaderText = "TipoCliente";
            ColTipoCliente.Name = "ColTipoCliente";
            ColTipoCliente.ReadOnly = true;
            // 
            // btnDesactivarUsuario
            // 
            btnDesactivarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDesactivarUsuario.Location = new Point(662, 450);
            btnDesactivarUsuario.Name = "btnDesactivarUsuario";
            btnDesactivarUsuario.Size = new Size(126, 23);
            btnDesactivarUsuario.TabIndex = 2;
            btnDesactivarUsuario.Text = "&Desactivar usuario";
            btnDesactivarUsuario.UseVisualStyleBackColor = true;
            btnDesactivarUsuario.Click += btnDesactivarUsuario_Click;
            // 
            // btnActivarUsuario
            // 
            btnActivarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnActivarUsuario.Location = new Point(530, 450);
            btnActivarUsuario.Name = "btnActivarUsuario";
            btnActivarUsuario.Size = new Size(126, 23);
            btnActivarUsuario.TabIndex = 3;
            btnActivarUsuario.Text = "&Activar usuario";
            btnActivarUsuario.UseVisualStyleBackColor = true;
            btnActivarUsuario.Click += btnActivarUsuario_Click;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditarDatos.Location = new Point(12, 450);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(139, 23);
            btnEditarDatos.TabIndex = 4;
            btnEditarDatos.Text = "&Editar datos de usuario";
            btnEditarDatos.UseVisualStyleBackColor = true;
            btnEditarDatos.Click += btnEditarDatos_Click;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarUsuario.Location = new Point(157, 450);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(101, 23);
            btnAgregarUsuario.TabIndex = 5;
            btnAgregarUsuario.Text = "&Agregar usuario";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            btnAgregarUsuario.Click += btnAgregarUsuario_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(12, 506);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += button1_Click;
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(586, 24);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 25;
            lblVerSeparado.Text = "Ver:";
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(618, 21);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(170, 23);
            cbVerTipos.TabIndex = 24;
            // 
            // FrmListadoClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 546);
            Controls.Add(lblVerSeparado);
            Controls.Add(cbVerTipos);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnActivarUsuario);
            Controls.Add(btnDesactivarUsuario);
            Controls.Add(dgvClientes);
            Name = "FrmListadoClientes";
            Text = "FrmListadoClientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private Button btnDesactivarUsuario;
        private Button btnActivarUsuario;
        private Button btnEditarDatos;
        private Button btnAgregarUsuario;
        private Button btnVolver;
        private DataGridViewTextBoxColumn ColIdCliente;
        private DataGridViewTextBoxColumn ColDocumento;
        private DataGridViewTextBoxColumn ColNombre;
        private DataGridViewTextBoxColumn ColTelefono;
        private DataGridViewTextBoxColumn ColCorreo;
        private DataGridViewTextBoxColumn ColDireccion;
        private DataGridViewTextBoxColumn ColActivo;
        private DataGridViewTextBoxColumn ColTipoCliente;
        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
    }
}