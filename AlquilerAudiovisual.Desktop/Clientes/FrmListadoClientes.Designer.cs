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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 249, 252);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvClientes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvClientes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvClientes.ColumnHeadersHeight = 32;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvClientes.Columns.AddRange(new DataGridViewColumn[] { ColIdCliente, ColDocumento, ColNombre, ColTelefono, ColCorreo, ColDireccion, ColActivo, ColTipoCliente });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvClientes.DefaultCellStyle = dataGridViewCellStyle3;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.GridColor = Color.FromArgb(225, 229, 236);
            dgvClientes.Location = new Point(24, 104);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.RowTemplate.Height = 28;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(960, 450);
            dgvClientes.TabIndex = 2;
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
            btnDesactivarUsuario.BackColor = Color.FromArgb(190, 60, 50);
            btnDesactivarUsuario.Cursor = Cursors.Hand;
            btnDesactivarUsuario.FlatAppearance.BorderSize = 0;
            btnDesactivarUsuario.FlatStyle = FlatStyle.Flat;
            btnDesactivarUsuario.ForeColor = Color.White;
            btnDesactivarUsuario.Location = new Point(835, 566);
            btnDesactivarUsuario.Name = "btnDesactivarUsuario";
            btnDesactivarUsuario.Size = new Size(149, 32);
            btnDesactivarUsuario.TabIndex = 6;
            btnDesactivarUsuario.Text = "&Desactivar usuario";
            btnDesactivarUsuario.UseVisualStyleBackColor = false;
            btnDesactivarUsuario.Click += btnDesactivarUsuario_Click;
            // 
            // btnActivarUsuario
            // 
            btnActivarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnActivarUsuario.BackColor = Color.FromArgb(226, 231, 238);
            btnActivarUsuario.Cursor = Cursors.Hand;
            btnActivarUsuario.FlatAppearance.BorderSize = 0;
            btnActivarUsuario.FlatStyle = FlatStyle.Flat;
            btnActivarUsuario.ForeColor = Color.FromArgb(40, 50, 70);
            btnActivarUsuario.Location = new Point(695, 566);
            btnActivarUsuario.Name = "btnActivarUsuario";
            btnActivarUsuario.Size = new Size(130, 32);
            btnActivarUsuario.TabIndex = 7;
            btnActivarUsuario.Text = "&Activar usuario";
            btnActivarUsuario.UseVisualStyleBackColor = false;
            btnActivarUsuario.Click += btnActivarUsuario_Click;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditarDatos.BackColor = Color.FromArgb(226, 231, 238);
            btnEditarDatos.Cursor = Cursors.Hand;
            btnEditarDatos.FlatAppearance.BorderSize = 0;
            btnEditarDatos.FlatStyle = FlatStyle.Flat;
            btnEditarDatos.ForeColor = Color.FromArgb(40, 50, 70);
            btnEditarDatos.Location = new Point(274, 566);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(181, 32);
            btnEditarDatos.TabIndex = 5;
            btnEditarDatos.Text = "&Editar datos de usuario";
            btnEditarDatos.UseVisualStyleBackColor = false;
            btnEditarDatos.Click += btnEditarDatos_Click;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarUsuario.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarUsuario.Cursor = Cursors.Hand;
            btnAgregarUsuario.FlatAppearance.BorderSize = 0;
            btnAgregarUsuario.FlatStyle = FlatStyle.Flat;
            btnAgregarUsuario.ForeColor = Color.White;
            btnAgregarUsuario.Location = new Point(134, 566);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(130, 32);
            btnAgregarUsuario.TabIndex = 4;
            btnAgregarUsuario.Text = "&Agregar usuario";
            btnAgregarUsuario.UseVisualStyleBackColor = false;
            btnAgregarUsuario.Click += btnAgregarUsuario_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 3;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += button1_Click;
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.ForeColor = Color.FromArgb(70, 80, 98);
            lblVerSeparado.Location = new Point(24, 76);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 0;
            lblVerSeparado.Text = "Ver:";
            // 
            // cbVerTipos
            // 
            cbVerTipos.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Items.AddRange(new object[] { "Todos", "Activos", "Inactivos", "Persona", "Empresa", "Organización" });
            cbVerTipos.Location = new Point(59, 72);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(200, 23);
            cbVerTipos.TabIndex = 1;
            cbVerTipos.SelectedIndexChanged += cbVerTipos_SelectedIndexChanged;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.TabIndex = 8;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(81, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Clientes";
            // 
            // FrmListadoClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnActivarUsuario);
            Controls.Add(btnDesactivarUsuario);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(btnVolver);
            Controls.Add(dgvClientes);
            Controls.Add(cbVerTipos);
            Controls.Add(lblVerSeparado);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoClientes";
            Text = "Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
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
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}