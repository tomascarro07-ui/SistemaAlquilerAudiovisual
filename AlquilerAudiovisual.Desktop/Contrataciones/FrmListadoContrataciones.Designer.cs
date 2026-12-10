namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    partial class FrmListadoContrataciones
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
            btnVolver = new Button();
            btnCompletarPreparacion = new Button();
            btnIniciarPreparacion = new Button();
            btnEntregar = new Button();
            btnRegistrarDevolucion = new Button();
            dgvContrataciones = new DataGridView();
            IdContratacion = new DataGridViewTextBoxColumn();
            IdSolicitud = new DataGridViewTextBoxColumn();
            Fecha = new DataGridViewTextBoxColumn();
            FechaInicioAlquiler = new DataGridViewTextBoxColumn();
            FechaFinAlquiler = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            btnAsignarEquipos = new Button();
            cbVerTipos = new ComboBox();
            lblVerSeparado = new Label();
            btnRegistrarPago = new Button();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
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
            btnVolver.TabIndex = 9;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnCompletarPreparacion
            // 
            btnCompletarPreparacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCompletarPreparacion.BackColor = Color.FromArgb(28, 100, 175);
            btnCompletarPreparacion.Cursor = Cursors.Hand;
            btnCompletarPreparacion.FlatAppearance.BorderSize = 0;
            btnCompletarPreparacion.FlatStyle = FlatStyle.Flat;
            btnCompletarPreparacion.ForeColor = Color.White;
            btnCompletarPreparacion.Location = new Point(329, 526);
            btnCompletarPreparacion.Name = "btnCompletarPreparacion";
            btnCompletarPreparacion.Size = new Size(168, 32);
            btnCompletarPreparacion.TabIndex = 5;
            btnCompletarPreparacion.Text = "&Completar preparación";
            btnCompletarPreparacion.UseVisualStyleBackColor = false;
            btnCompletarPreparacion.Click += btnCompletarPreparacion_Click;
            // 
            // btnIniciarPreparacion
            // 
            btnIniciarPreparacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIniciarPreparacion.BackColor = Color.FromArgb(28, 100, 175);
            btnIniciarPreparacion.Cursor = Cursors.Hand;
            btnIniciarPreparacion.FlatAppearance.BorderSize = 0;
            btnIniciarPreparacion.FlatStyle = FlatStyle.Flat;
            btnIniciarPreparacion.ForeColor = Color.White;
            btnIniciarPreparacion.Location = new Point(24, 526);
            btnIniciarPreparacion.Name = "btnIniciarPreparacion";
            btnIniciarPreparacion.Size = new Size(155, 32);
            btnIniciarPreparacion.TabIndex = 3;
            btnIniciarPreparacion.Text = "&Iniciar preparación";
            btnIniciarPreparacion.UseVisualStyleBackColor = false;
            btnIniciarPreparacion.Click += btnIniciarPreparacion_Click;
            // 
            // btnEntregar
            // 
            btnEntregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEntregar.BackColor = Color.FromArgb(28, 100, 175);
            btnEntregar.Cursor = Cursors.Hand;
            btnEntregar.FlatAppearance.BorderSize = 0;
            btnEntregar.FlatStyle = FlatStyle.Flat;
            btnEntregar.ForeColor = Color.White;
            btnEntregar.Location = new Point(507, 526);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(100, 32);
            btnEntregar.TabIndex = 6;
            btnEntregar.Text = "&Entregar";
            btnEntregar.UseVisualStyleBackColor = false;
            btnEntregar.Click += btnEntregar_Click;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegistrarDevolucion.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrarDevolucion.Cursor = Cursors.Hand;
            btnRegistrarDevolucion.FlatAppearance.BorderSize = 0;
            btnRegistrarDevolucion.FlatStyle = FlatStyle.Flat;
            btnRegistrarDevolucion.ForeColor = Color.White;
            btnRegistrarDevolucion.Location = new Point(822, 526);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(162, 32);
            btnRegistrarDevolucion.TabIndex = 7;
            btnRegistrarDevolucion.Text = "&Registrar devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = false;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.AllowUserToAddRows = false;
            dgvContrataciones.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 249, 252);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvContrataciones.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvContrataciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvContrataciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContrataciones.BackgroundColor = Color.White;
            dgvContrataciones.BorderStyle = BorderStyle.None;
            dgvContrataciones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvContrataciones.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvContrataciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvContrataciones.ColumnHeadersHeight = 32;
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvContrataciones.Columns.AddRange(new DataGridViewColumn[] { IdContratacion, IdSolicitud, Fecha, FechaInicioAlquiler, FechaFinAlquiler, Estado });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvContrataciones.DefaultCellStyle = dataGridViewCellStyle3;
            dgvContrataciones.EnableHeadersVisualStyles = false;
            dgvContrataciones.GridColor = Color.FromArgb(225, 229, 236);
            dgvContrataciones.Location = new Point(24, 104);
            dgvContrataciones.MultiSelect = false;
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.RowHeadersVisible = false;
            dgvContrataciones.RowTemplate.Height = 28;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.Size = new Size(960, 410);
            dgvContrataciones.TabIndex = 2;
            // 
            // IdContratacion
            // 
            IdContratacion.DataPropertyName = "IdContratacion";
            IdContratacion.HeaderText = "Id Contratacion";
            IdContratacion.Name = "IdContratacion";
            IdContratacion.ReadOnly = true;
            // 
            // IdSolicitud
            // 
            IdSolicitud.DataPropertyName = "IdSolicitud";
            IdSolicitud.HeaderText = "Id Solicitud";
            IdSolicitud.Name = "IdSolicitud";
            IdSolicitud.ReadOnly = true;
            // 
            // Fecha
            // 
            Fecha.DataPropertyName = "Fecha";
            Fecha.HeaderText = "Fecha";
            Fecha.Name = "Fecha";
            Fecha.ReadOnly = true;
            // 
            // FechaInicioAlquiler
            // 
            FechaInicioAlquiler.DataPropertyName = "FechaInicioAlquiler";
            FechaInicioAlquiler.HeaderText = "Fecha de inicio del alquiler";
            FechaInicioAlquiler.Name = "FechaInicioAlquiler";
            FechaInicioAlquiler.ReadOnly = true;
            // 
            // FechaFinAlquiler
            // 
            FechaFinAlquiler.DataPropertyName = "FechaFinAlquiler";
            FechaFinAlquiler.HeaderText = "Fecha de fin del alquiler";
            FechaFinAlquiler.Name = "FechaFinAlquiler";
            FechaFinAlquiler.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // btnAsignarEquipos
            // 
            btnAsignarEquipos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAsignarEquipos.BackColor = Color.FromArgb(28, 100, 175);
            btnAsignarEquipos.Cursor = Cursors.Hand;
            btnAsignarEquipos.FlatAppearance.BorderSize = 0;
            btnAsignarEquipos.FlatStyle = FlatStyle.Flat;
            btnAsignarEquipos.ForeColor = Color.White;
            btnAsignarEquipos.Location = new Point(189, 526);
            btnAsignarEquipos.Name = "btnAsignarEquipos";
            btnAsignarEquipos.Size = new Size(130, 32);
            btnAsignarEquipos.TabIndex = 4;
            btnAsignarEquipos.Text = "&Asignar equipos";
            btnAsignarEquipos.UseVisualStyleBackColor = false;
            btnAsignarEquipos.Click += btnAsignarEquipos_Click;
            // 
            // cbVerTipos
            // 
            cbVerTipos.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Items.AddRange(new object[] { "Todas", "PendientePreparacion", "EnPreparacion", "Entregada", "Finalizada", "PreparacionCompletada" });
            cbVerTipos.Location = new Point(78, 72);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(200, 23);
            cbVerTipos.TabIndex = 1;
            cbVerTipos.SelectedIndexChanged += cbVerTipos_SelectedIndexChanged;
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.ForeColor = Color.FromArgb(70, 80, 98);
            lblVerSeparado.Location = new Point(24, 76);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(45, 15);
            lblVerSeparado.TabIndex = 0;
            lblVerSeparado.Text = "Estado:";
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegistrarPago.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrarPago.Cursor = Cursors.Hand;
            btnRegistrarPago.FlatAppearance.BorderSize = 0;
            btnRegistrarPago.FlatStyle = FlatStyle.Flat;
            btnRegistrarPago.ForeColor = Color.White;
            btnRegistrarPago.Location = new Point(689, 526);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(123, 32);
            btnRegistrarPago.TabIndex = 8;
            btnRegistrarPago.Text = "&Registrar pago";
            btnRegistrarPago.UseVisualStyleBackColor = false;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.TabIndex = 10;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(146, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Contrataciones";
            // 
            // FrmListadoContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistrarPago);
            Controls.Add(btnRegistrarDevolucion);
            Controls.Add(btnEntregar);
            Controls.Add(btnCompletarPreparacion);
            Controls.Add(btnAsignarEquipos);
            Controls.Add(btnIniciarPreparacion);
            Controls.Add(dgvContrataciones);
            Controls.Add(cbVerTipos);
            Controls.Add(lblVerSeparado);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoContrataciones";
            Text = "Contrataciones";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Button btnCompletarPreparacion;
        private Button btnIniciarPreparacion;
        private Button btnEntregar;
        private Button btnRegistrarDevolucion;
        private DataGridView dgvContrataciones;
        private DataGridViewTextBoxColumn IdContratacion;
        private DataGridViewTextBoxColumn IdSolicitud;
        private DataGridViewTextBoxColumn Fecha;
        private DataGridViewTextBoxColumn FechaInicioAlquiler;
        private DataGridViewTextBoxColumn FechaFinAlquiler;
        private DataGridViewTextBoxColumn Estado;
        private Button btnAsignarEquipos;
        private ComboBox cbVerTipos;
        private Label lblVerSeparado;
        private Button btnRegistrarPago;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}