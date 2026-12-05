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
            dateTimePicker1 = new DateTimePicker();
            lblFecha = new Label();
            lblLugar = new Label();
            comboBox1 = new ComboBox();
            dateTimePicker2 = new DateTimePicker();
            lblHora = new Label();
            dgvEquipos = new DataGridView();
            btnVolver = new Button();
            btnRegistrarDevolucion = new Button();
            ColEquipo = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewComboBoxColumn();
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
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(128, 46);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 2;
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
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(614, 20);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(160, 23);
            comboBox1.TabIndex = 5;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(574, 52);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 6;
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
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = SystemColors.ButtonFace;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { ColEquipo, colCantidad, Estado, colObservaciones, colMonto, colMotivo });
            dgvEquipos.Location = new Point(26, 117);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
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
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Items.AddRange(new object[] { "Correcto", "Daño", "Faltante", "Requiere mantenimiento" });
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // colObservaciones
            // 
            colObservaciones.DataPropertyName = "Observaciones";
            colObservaciones.HeaderText = "Observaciones";
            colObservaciones.Name = "colObservaciones";
            colObservaciones.ReadOnly = true;
            // 
            // colMonto
            // 
            colMonto.DataPropertyName = "Monto";
            colMonto.HeaderText = "Monto";
            colMonto.Name = "colMonto";
            colMonto.ReadOnly = true;
            // 
            // colMotivo
            // 
            colMotivo.DataPropertyName = "Motivo";
            colMotivo.HeaderText = "Motivo";
            colMotivo.Name = "colMotivo";
            colMotivo.ReadOnly = true;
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
            Controls.Add(dateTimePicker2);
            Controls.Add(comboBox1);
            Controls.Add(lblLugar);
            Controls.Add(lblFecha);
            Controls.Add(dateTimePicker1);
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
        private DateTimePicker dateTimePicker1;
        private Label lblFecha;
        private Label lblLugar;
        private ComboBox comboBox1;
        private DateTimePicker dateTimePicker2;
        private Label lblHora;
        private DataGridView dgvEquipos;
        private Button btnVolver;
        private Button btnRegistrarDevolucion;
        private DataGridViewTextBoxColumn ColEquipo;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewComboBoxColumn Estado;
        private DataGridViewTextBoxColumn colObservaciones;
        private DataGridViewTextBoxColumn colMonto;
        private DataGridViewTextBoxColumn colMotivo;
    }
}