namespace AlquilerAudiovisual.Desktop.Devoluciones
{
    partial class FrmRegistroDevolucion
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
            lblNumeroContratacion = new Label();
            lblValorNumeroContratacion = new Label();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            lblLugar = new Label();
            cbLugar = new ComboBox();
            dtpHora = new DateTimePicker();
            lblHora = new Label();
            dgvEquipos = new DataGridView();
            ColEquipo = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewComboBoxColumn();
            colObservaciones = new DataGridViewTextBoxColumn();
            colMonto = new DataGridViewTextBoxColumn();
            colMotivo = new DataGridViewTextBoxColumn();
            btnVolver = new Button();
            btnRegistrarDevolucion = new Button();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlResumen = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlResumen.SuspendLayout();
            SuspendLayout();
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.ForeColor = Color.FromArgb(70, 80, 98);
            lblNumeroContratacion.Location = new Point(20, 14);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(96, 15);
            lblNumeroContratacion.TabIndex = 0;
            lblNumeroContratacion.Text = "Contratación N°:";
            // 
            // lblValorNumeroContratacion
            // 
            lblValorNumeroContratacion.AutoSize = true;
            lblValorNumeroContratacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorNumeroContratacion.ForeColor = Color.FromArgb(70, 80, 98);
            lblValorNumeroContratacion.Location = new Point(20, 38);
            lblValorNumeroContratacion.Name = "lblValorNumeroContratacion";
            lblValorNumeroContratacion.Size = new Size(14, 15);
            lblValorNumeroContratacion.TabIndex = 1;
            lblValorNumeroContratacion.Text = "#";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(220, 34);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(170, 23);
            dtpFecha.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = Color.FromArgb(70, 80, 98);
            lblFecha.Location = new Point(220, 14);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";
            // 
            // lblLugar
            // 
            lblLugar.AutoSize = true;
            lblLugar.ForeColor = Color.FromArgb(70, 80, 98);
            lblLugar.Location = new Point(550, 14);
            lblLugar.Name = "lblLugar";
            lblLugar.Size = new Size(40, 15);
            lblLugar.TabIndex = 6;
            lblLugar.Text = "Lugar:";
            // 
            // cbLugar
            // 
            cbLugar.FormattingEnabled = true;
            cbLugar.Location = new Point(550, 34);
            cbLugar.Name = "cbLugar";
            cbLugar.Size = new Size(200, 23);
            cbLugar.TabIndex = 7;
            // 
            // dtpHora
            // 
            dtpHora.CustomFormat = "HH:mm";
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.Location = new Point(410, 34);
            dtpHora.Name = "dtpHora";
            dtpHora.Size = new Size(120, 23);
            dtpHora.TabIndex = 5;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.ForeColor = Color.FromArgb(70, 80, 98);
            lblHora.Location = new Point(410, 14);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(36, 15);
            lblHora.TabIndex = 4;
            lblHora.Text = "Hora:";
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 249, 252);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvEquipos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEquipos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = Color.White;
            dgvEquipos.BorderStyle = BorderStyle.None;
            dgvEquipos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEquipos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvEquipos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEquipos.ColumnHeadersHeight = 32;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { ColEquipo, colCantidad, colEstado, colObservaciones, colMonto, colMotivo });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvEquipos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvEquipos.EnableHeadersVisualStyles = false;
            dgvEquipos.GridColor = Color.FromArgb(225, 229, 236);
            dgvEquipos.Location = new Point(24, 164);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.RowHeadersVisible = false;
            dgvEquipos.RowTemplate.Height = 28;
            dgvEquipos.Size = new Size(960, 382);
            dgvEquipos.TabIndex = 1;
            // 
            // ColEquipo
            // 
            ColEquipo.DataPropertyName = "Equipo";
            ColEquipo.HeaderText = "Equipo";
            ColEquipo.Name = "ColEquipo";
            ColEquipo.ReadOnly = true;
            // 
            // colCantidad
            // 
            colCantidad.DataPropertyName = "Cantidad";
            colCantidad.HeaderText = "Cantidad";
            colCantidad.Name = "colCantidad";
            colCantidad.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Items.AddRange(new object[] { "Correcto", "Daño", "Faltante", "Requiere mantenimiento" });
            colEstado.Name = "colEstado";
            // 
            // colObservaciones
            // 
            colObservaciones.DataPropertyName = "Observaciones";
            colObservaciones.HeaderText = "Observaciones";
            colObservaciones.Name = "colObservaciones";
            // 
            // colMonto
            // 
            colMonto.DataPropertyName = "Monto";
            colMonto.HeaderText = "Monto";
            colMonto.Name = "colMonto";
            // 
            // colMotivo
            // 
            colMotivo.DataPropertyName = "Motivo";
            colMotivo.HeaderText = "Motivo";
            colMotivo.Name = "colMotivo";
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
            btnVolver.TabIndex = 2;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegistrarDevolucion.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrarDevolucion.Cursor = Cursors.Hand;
            btnRegistrarDevolucion.FlatAppearance.BorderSize = 0;
            btnRegistrarDevolucion.FlatStyle = FlatStyle.Flat;
            btnRegistrarDevolucion.ForeColor = Color.White;
            btnRegistrarDevolucion.Location = new Point(822, 566);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(162, 32);
            btnRegistrarDevolucion.TabIndex = 3;
            btnRegistrarDevolucion.Text = "&Registrar devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = false;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.TabIndex = 4;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(217, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registro de devolución";
            // 
            // pnlResumen
            // 
            pnlResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlResumen.BackColor = Color.FromArgb(255, 255, 255);
            pnlResumen.Controls.Add(cbLugar);
            pnlResumen.Controls.Add(lblLugar);
            pnlResumen.Controls.Add(dtpHora);
            pnlResumen.Controls.Add(lblHora);
            pnlResumen.Controls.Add(dtpFecha);
            pnlResumen.Controls.Add(lblFecha);
            pnlResumen.Controls.Add(lblValorNumeroContratacion);
            pnlResumen.Controls.Add(lblNumeroContratacion);
            pnlResumen.Location = new Point(24, 72);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(960, 76);
            pnlResumen.TabIndex = 0;
            // 
            // FrmRegistroDevolucion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnRegistrarDevolucion);
            Controls.Add(btnVolver);
            Controls.Add(dgvEquipos);
            Controls.Add(pnlResumen);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroDevolucion";
            Text = "Registro de devolución";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNumeroContratacion;
        private Label lblValorNumeroContratacion;
        private DateTimePicker dtpFecha;
        private Label lblFecha;
        private Label lblLugar;
        private ComboBox cbLugar;
        private DateTimePicker dtpHora;
        private Label lblHora;
        private DataGridView dgvEquipos;
        private Button btnVolver;
        private Button btnRegistrarDevolucion;
        private DataGridViewTextBoxColumn ColEquipo;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewComboBoxColumn colEstado;
        private DataGridViewTextBoxColumn colObservaciones;
        private DataGridViewTextBoxColumn colMonto;
        private DataGridViewTextBoxColumn colMotivo;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlResumen;
    }
}