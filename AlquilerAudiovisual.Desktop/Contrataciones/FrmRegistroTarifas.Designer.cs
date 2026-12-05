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
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).BeginInit();
            tlpPrincipal.SuspendLayout();
            tlpDatos.SuspendLayout();
            flpBotones.SuspendLayout();
            tlpLista.SuspendLayout();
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
            tlpPrincipal.Padding = new Padding(30, 20, 30, 20);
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
            // 
            // lblTarifas
            // 
            lblTarifas.AutoSize = true;
            lblTarifas.Location = new Point(3, 0);
            lblTarifas.Name = "lblTarifas";
            lblTarifas.Size = new Size(100, 15);
            lblTarifas.TabIndex = 0;
            lblTarifas.Text = "Tarifas cargadas:";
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
            btnRegistrar.Size = new Size(130, 30);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "&Registrar tarifa";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(139, 3);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(110, 30);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvTarifas
            // 
            dgvTarifas.AllowUserToAddRows = false;
            dgvTarifas.AllowUserToDeleteRows = false;
            dgvTarifas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTarifas.BackgroundColor = SystemColors.ButtonFace;
            dgvTarifas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTarifas.Columns.AddRange(new DataGridViewColumn[] { colEquipo, colEvento, colCliente, colPrecio, colDesde, colHasta });
            dgvTarifas.Dock = DockStyle.Fill;
            dgvTarifas.Location = new Point(3, 18);
            dgvTarifas.MultiSelect = false;
            dgvTarifas.Name = "dgvTarifas";
            dgvTarifas.ReadOnly = true;
            dgvTarifas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTarifas.Size = new Size(928, 338);
            dgvTarifas.TabIndex = 1;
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
            // FrmRegistroTarifas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 600);
            Controls.Add(tlpPrincipal);
            Name = "FrmRegistroTarifas";
            Text = "FrmRegistroTarifas";
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).EndInit();
            tlpPrincipal.ResumeLayout(false);
            tlpDatos.ResumeLayout(false);
            tlpDatos.PerformLayout();
            flpBotones.ResumeLayout(false);
            tlpLista.ResumeLayout(false);
            tlpLista.PerformLayout();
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
    }
}
