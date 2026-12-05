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
            lblNumeroContratacion = new Label();
            lblValorNumeroContratacion = new Label();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            lblLugar = new Label();
            cbLugar = new ComboBox();
            dtpHora = new DateTimePicker();
            lblHora = new Label();
            dgvEquipos = new DataGridView();
            btnVolver = new Button();
            btnRegistrarDevolucion = new Button();
            ColEquipo = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewComboBoxColumn();
            colObservaciones = new DataGridViewTextBoxColumn();
            colMonto = new DataGridViewTextBoxColumn();
            colMotivo = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.Location = new Point(26, 23);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(96, 15);
            lblNumeroContratacion.TabIndex = 0;
            lblNumeroContratacion.Text = "Contratación N°:";
            // 
            // lblValorNumeroContratacion
            // 
            lblValorNumeroContratacion.AutoSize = true;
            lblValorNumeroContratacion.Location = new Point(128, 23);
            lblValorNumeroContratacion.Name = "lblValorNumeroContratacion";
            lblValorNumeroContratacion.Size = new Size(14, 15);
            lblValorNumeroContratacion.TabIndex = 1;
            lblValorNumeroContratacion.Text = "#";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(128, 46);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 2;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(26, 52);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha:";
            // 
            // lblLugar
            // 
            lblLugar.AutoSize = true;
            lblLugar.Location = new Point(568, 23);
            lblLugar.Name = "lblLugar";
            lblLugar.Size = new Size(40, 15);
            lblLugar.TabIndex = 4;
            lblLugar.Text = "Lugar:";
            // 
            // cbLugar
            // 
            cbLugar.FormattingEnabled = true;
            cbLugar.Location = new Point(614, 20);
            cbLugar.Name = "cbLugar";
            cbLugar.Size = new Size(160, 23);
            cbLugar.TabIndex = 5;
            // 
            // dtpHora
            // 
            dtpHora.CustomFormat = "HH:mm";
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.Location = new Point(574, 52);
            dtpHora.Name = "dtpHora";
            dtpHora.Size = new Size(200, 23);
            dtpHora.TabIndex = 6;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(532, 56);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(36, 15);
            lblHora.TabIndex = 7;
            lblHora.Text = "Hora:";
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = SystemColors.ButtonFace;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { ColEquipo, colCantidad, colEstado, colObservaciones, colMonto, colMotivo });
            dgvEquipos.Location = new Point(26, 117);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.Size = new Size(748, 221);
            dgvEquipos.TabIndex = 8;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(26, 415);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 9;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.Location = new Point(647, 415);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(127, 23);
            btnRegistrarDevolucion.TabIndex = 10;
            btnRegistrarDevolucion.Text = "&Registrar devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = true;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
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
            // FrmRegistroDevolucion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegistrarDevolucion);
            Controls.Add(btnVolver);
            Controls.Add(dgvEquipos);
            Controls.Add(lblHora);
            Controls.Add(dtpHora);
            Controls.Add(cbLugar);
            Controls.Add(lblLugar);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(lblValorNumeroContratacion);
            Controls.Add(lblNumeroContratacion);
            Name = "FrmRegistroDevolucion";
            Text = "FrmRegistroDevolucion";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
    }
}