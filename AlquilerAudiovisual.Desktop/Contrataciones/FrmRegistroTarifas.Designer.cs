namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    partial class FrmRegistroTarifas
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
            tlpPrincipal = new TableLayoutPanel();
            tlpDatos = new TableLayoutPanel();
            flpBotones = new FlowLayoutPanel();
            tlpLista = new TableLayoutPanel();
            lblTipoEquipamiento = new Label();
            lblTipoEvento = new Label();
            lblTipoCliente = new Label();
            lblDesde = new Label();
            lblHasta = new Label();
            lblPrecio = new Label();
            lblTarifas = new Label();
            cbTipoEquipamiento = new ComboBox();
            cbTipoEvento = new ComboBox();
            cbTipoCliente = new ComboBox();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            nudPrecio = new NumericUpDown();
            btnRegistrar = new Button();
            btnVolver = new Button();
            dgvTarifas = new DataGridView();
            colEquipo = new DataGridViewTextBoxColumn();
            colEvento = new DataGridViewTextBoxColumn();
            colCliente = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colDesde = new DataGridViewTextBoxColumn();
            colHasta = new DataGridViewTextBoxColumn();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).BeginInit();
            tlpPrincipal.SuspendLayout();
            tlpDatos.SuspendLayout();
            flpBotones.SuspendLayout();
            tlpLista.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.ColumnCount = 1;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPrincipal.Controls.Add(tlpDatos, 0, 0);
            tlpPrincipal.Controls.Add(flpBotones, 0, 1);
            tlpPrincipal.Controls.Add(tlpLista, 0, 2);
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Location = new Point(0, 0);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.Padding = new Padding(24, 16, 24, 16);
            tlpPrincipal.RowCount = 3;
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.Size = new Size(1000, 600);
            tlpPrincipal.TabIndex = 0;
            // 
            // tlpDatos
            // 
            tlpDatos.ColumnCount = 4;
            tlpDatos.ColumnStyles.Add(new ColumnStyle());
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle());
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDatos.Controls.Add(lblTipoEquipamiento, 0, 0);
            tlpDatos.Controls.Add(cbTipoEquipamiento, 1, 0);
            tlpDatos.Controls.Add(lblTipoEvento, 2, 0);
            tlpDatos.Controls.Add(cbTipoEvento, 3, 0);
            tlpDatos.Controls.Add(lblTipoCliente, 0, 1);
            tlpDatos.Controls.Add(cbTipoCliente, 1, 1);
            tlpDatos.Controls.Add(lblPrecio, 2, 1);
            tlpDatos.Controls.Add(nudPrecio, 3, 1);
            tlpDatos.Controls.Add(lblDesde, 0, 2);
            tlpDatos.Controls.Add(dtpFechaInicio, 1, 2);
            tlpDatos.Controls.Add(lblHasta, 2, 2);
            tlpDatos.Controls.Add(dtpFechaFin, 3, 2);
            tlpDatos.Dock = DockStyle.Fill;
            tlpDatos.Location = new Point(33, 23);
            tlpDatos.Name = "tlpDatos";
            tlpDatos.RowCount = 3;
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpDatos.Size = new Size(934, 114);
            tlpDatos.TabIndex = 0;
            tlpDatos.BackColor = Color.White;
            tlpDatos.Padding = new Padding(16, 8, 16, 8);
            // 
            // flpBotones
            // 
            flpBotones.Controls.Add(btnRegistrar);
            flpBotones.Controls.Add(btnVolver);
            flpBotones.Dock = DockStyle.Fill;
            flpBotones.Location = new Point(33, 173);
            flpBotones.Name = "flpBotones";
            flpBotones.Size = new Size(934, 39);
            flpBotones.TabIndex = 1;
            // 
            // tlpLista
            // 
            tlpLista.ColumnCount = 1;
            tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLista.Controls.Add(lblTarifas, 0, 0);
            tlpLista.Controls.Add(dgvTarifas, 0, 1);
            tlpLista.Dock = DockStyle.Fill;
            tlpLista.Location = new Point(33, 218);
            tlpLista.Name = "tlpLista";
            tlpLista.RowCount = 2;
            tlpLista.RowStyles.Add(new RowStyle());
            tlpLista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLista.Size = new Size(934, 359);
            tlpLista.TabIndex = 2;
            // 
            // lblTipoEquipamiento
            // 
            lblTipoEquipamiento.Anchor = AnchorStyles.Left;
            lblTipoEquipamiento.AutoSize = true;
            lblTipoEquipamiento.Margin = new Padding(3, 3, 12, 3);
            lblTipoEquipamiento.Name = "lblTipoEquipamiento";
            lblTipoEquipamiento.Size = new Size(10, 15);
            lblTipoEquipamiento.TabIndex = 0;
            lblTipoEquipamiento.Text = "Tipo de equipamiento:";
            lblTipoEquipamiento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.Anchor = AnchorStyles.Left;
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Margin = new Padding(40, 3, 12, 3);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(10, 15);
            lblTipoEvento.TabIndex = 0;
            lblTipoEvento.Text = "Tipo de evento:";
            lblTipoEvento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblTipoCliente
            // 
            lblTipoCliente.Anchor = AnchorStyles.Left;
            lblTipoCliente.AutoSize = true;
            lblTipoCliente.Margin = new Padding(3, 3, 12, 3);
            lblTipoCliente.Name = "lblTipoCliente";
            lblTipoCliente.Size = new Size(10, 15);
            lblTipoCliente.TabIndex = 0;
            lblTipoCliente.Text = "Tipo de cliente:";
            lblTipoCliente.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblDesde
            // 
            lblDesde.Anchor = AnchorStyles.Left;
            lblDesde.AutoSize = true;
            lblDesde.Margin = new Padding(3, 3, 12, 3);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(10, 15);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Vigente desde:";
            lblDesde.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblHasta
            // 
            lblHasta.Anchor = AnchorStyles.Left;
            lblHasta.AutoSize = true;
            lblHasta.Margin = new Padding(40, 3, 12, 3);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(10, 15);
            lblHasta.TabIndex = 0;
            lblHasta.Text = "Vigente hasta:";
            lblHasta.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblPrecio
            // 
            lblPrecio.Anchor = AnchorStyles.Left;
            lblPrecio.AutoSize = true;
            lblPrecio.Margin = new Padding(40, 3, 12, 3);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(10, 15);
            lblPrecio.TabIndex = 0;
            lblPrecio.Text = "Precio por día:";
            lblPrecio.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblTarifas
            // 
            lblTarifas.AutoSize = true;
            lblTarifas.Location = new Point(3, 0);
            lblTarifas.Name = "lblTarifas";
            lblTarifas.Size = new Size(100, 15);
            lblTarifas.TabIndex = 0;
            lblTarifas.Text = "Tarifas cargadas:";
            lblTarifas.ForeColor = Color.FromArgb(70, 80, 98);
            lblTarifas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            // 
            // cbTipoEquipamiento
            // 
            cbTipoEquipamiento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbTipoEquipamiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipoEquipamiento.FormattingEnabled = true;
            cbTipoEquipamiento.Location = new Point(0, 0);
            cbTipoEquipamiento.Name = "cbTipoEquipamiento";
            cbTipoEquipamiento.Size = new Size(200, 23);
            cbTipoEquipamiento.TabIndex = 0;
            // 
            // cbTipoEvento
            // 
            cbTipoEvento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbTipoEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipoEvento.FormattingEnabled = true;
            cbTipoEvento.Location = new Point(0, 0);
            cbTipoEvento.Name = "cbTipoEvento";
            cbTipoEvento.Size = new Size(200, 23);
            cbTipoEvento.TabIndex = 1;
            // 
            // cbTipoCliente
            // 
            cbTipoCliente.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbTipoCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipoCliente.FormattingEnabled = true;
            cbTipoCliente.Location = new Point(0, 0);
            cbTipoCliente.Name = "cbTipoCliente";
            cbTipoCliente.Size = new Size(200, 23);
            cbTipoCliente.TabIndex = 2;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(0, 0);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(200, 23);
            dtpFechaInicio.TabIndex = 4;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(0, 0);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(200, 23);
            dtpFechaFin.TabIndex = 5;
            // 
            // nudPrecio
            // 
            nudPrecio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudPrecio.Location = new Point(0, 0);
            nudPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrecio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(200, 23);
            nudPrecio.TabIndex = 3;
            nudPrecio.TextAlign = HorizontalAlignment.Right;
            nudPrecio.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(3, 3);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(150, 32);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "&Registrar tarifa";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            btnRegistrar.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Cursor = Cursors.Hand;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(139, 3);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(110, 32);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // dgvTarifas
            // 
            estiloEncabezado1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloEncabezado1.BackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estiloEncabezado1.ForeColor = Color.White;
            estiloEncabezado1.SelectionBackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado1.SelectionForeColor = Color.White;
            estiloEncabezado1.WrapMode = DataGridViewTriState.True;
            estiloFilas1.BackColor = Color.White;
            estiloFilas1.ForeColor = Color.FromArgb(40, 50, 70);
            estiloFilas1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloFilas1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas1.BackColor = Color.FromArgb(247, 249, 252);
            estiloAlternas1.ForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloAlternas1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvTarifas.AllowUserToAddRows = false;
            dgvTarifas.AllowUserToDeleteRows = false;
            dgvTarifas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTarifas.BackgroundColor = Color.White;
            dgvTarifas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTarifas.Columns.AddRange(new DataGridViewColumn[] { colEquipo, colEvento, colCliente, colPrecio, colDesde, colHasta });
            dgvTarifas.Dock = DockStyle.Fill;
            dgvTarifas.Location = new Point(3, 18);
            dgvTarifas.MultiSelect = false;
            dgvTarifas.Name = "dgvTarifas";
            dgvTarifas.ReadOnly = true;
            dgvTarifas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTarifas.Size = new Size(928, 338);
            dgvTarifas.TabIndex = 1;
            dgvTarifas.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvTarifas.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvTarifas.DefaultCellStyle = estiloFilas1;
            dgvTarifas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTarifas.ColumnHeadersHeight = 32;
            dgvTarifas.EnableHeadersVisualStyles = false;
            dgvTarifas.BorderStyle = BorderStyle.None;
            dgvTarifas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTarifas.GridColor = Color.FromArgb(225, 229, 236);
            dgvTarifas.RowHeadersVisible = false;
            dgvTarifas.AllowUserToResizeRows = false;
            dgvTarifas.RowTemplate.Height = 28;
            // 
            // colEquipo
            // 
            colEquipo.FillWeight = 22F;
            colEquipo.HeaderText = "Equipo";
            colEquipo.Name = "colEquipo";
            colEquipo.ReadOnly = true;
            // 
            // colEvento
            // 
            colEvento.FillWeight = 16F;
            colEvento.HeaderText = "Evento";
            colEvento.Name = "colEvento";
            colEvento.ReadOnly = true;
            // 
            // colCliente
            // 
            colCliente.FillWeight = 16F;
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";
            colCliente.ReadOnly = true;
            // 
            // colPrecio
            // 
            colPrecio.FillWeight = 12F;
            colPrecio.HeaderText = "Precio por día";
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            // 
            // colDesde
            // 
            colDesde.FillWeight = 13F;
            colDesde.HeaderText = "Desde";
            colDesde.Name = "colDesde";
            colDesde.ReadOnly = true;
            // 
            // colHasta
            // 
            colHasta.FillWeight = 13F;
            colHasta.HeaderText = "Hasta";
            colHasta.Name = "colHasta";
            colHasta.ReadOnly = true;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.TabIndex = 1;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(219, 25);
            lblTitulo.Text = "Registro de tarifas";
            lblTitulo.TabIndex = 0;
            // 
            // FrmRegistroTarifas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(tlpPrincipal);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroTarifas";
            Text = "Registro de tarifas";
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).EndInit();
            tlpPrincipal.ResumeLayout(false);
            tlpDatos.ResumeLayout(false);
            tlpDatos.PerformLayout();
            flpBotones.ResumeLayout(false);
            tlpLista.ResumeLayout(false);
            tlpLista.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private TableLayoutPanel tlpDatos;
        private FlowLayoutPanel flpBotones;
        private TableLayoutPanel tlpLista;
        private Label lblTipoEquipamiento;
        private Label lblTipoEvento;
        private Label lblTipoCliente;
        private Label lblDesde;
        private Label lblHasta;
        private Label lblPrecio;
        private Label lblTarifas;
        private ComboBox cbTipoEquipamiento;
        private ComboBox cbTipoEvento;
        private ComboBox cbTipoCliente;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private NumericUpDown nudPrecio;
        private Button btnRegistrar;
        private Button btnVolver;
        private DataGridView dgvTarifas;
        private DataGridViewTextBoxColumn colEquipo;
        private DataGridViewTextBoxColumn colEvento;
        private DataGridViewTextBoxColumn colCliente;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colDesde;
        private DataGridViewTextBoxColumn colHasta;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}