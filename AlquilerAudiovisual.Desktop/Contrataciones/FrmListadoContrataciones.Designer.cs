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
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 9;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // btnCompletarPreparacion
            // 
            btnCompletarPreparacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCompletarPreparacion.Location = new Point(329, 526);
            btnCompletarPreparacion.Name = "btnCompletarPreparacion";
            btnCompletarPreparacion.Size = new Size(168, 32);
            btnCompletarPreparacion.TabIndex = 5;
            btnCompletarPreparacion.Text = "&Completar preparación";
            btnCompletarPreparacion.UseVisualStyleBackColor = false;
            btnCompletarPreparacion.Click += btnCompletarPreparacion_Click;
            btnCompletarPreparacion.BackColor = Color.FromArgb(28, 100, 175);
            btnCompletarPreparacion.ForeColor = Color.White;
            btnCompletarPreparacion.FlatStyle = FlatStyle.Flat;
            btnCompletarPreparacion.FlatAppearance.BorderSize = 0;
            btnCompletarPreparacion.Cursor = Cursors.Hand;
            // 
            // btnIniciarPreparacion
            // 
            btnIniciarPreparacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIniciarPreparacion.Location = new Point(24, 526);
            btnIniciarPreparacion.Name = "btnIniciarPreparacion";
            btnIniciarPreparacion.Size = new Size(155, 32);
            btnIniciarPreparacion.TabIndex = 3;
            btnIniciarPreparacion.Text = "&Iniciar preparación";
            btnIniciarPreparacion.UseVisualStyleBackColor = false;
            btnIniciarPreparacion.Click += btnIniciarPreparacion_Click;
            btnIniciarPreparacion.BackColor = Color.FromArgb(28, 100, 175);
            btnIniciarPreparacion.ForeColor = Color.White;
            btnIniciarPreparacion.FlatStyle = FlatStyle.Flat;
            btnIniciarPreparacion.FlatAppearance.BorderSize = 0;
            btnIniciarPreparacion.Cursor = Cursors.Hand;
            // 
            // btnEntregar
            // 
            btnEntregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEntregar.Location = new Point(507, 526);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(100, 32);
            btnEntregar.TabIndex = 6;
            btnEntregar.Text = "&Entregar";
            btnEntregar.UseVisualStyleBackColor = false;
            btnEntregar.Click += btnEntregar_Click;
            btnEntregar.BackColor = Color.FromArgb(28, 100, 175);
            btnEntregar.ForeColor = Color.White;
            btnEntregar.FlatStyle = FlatStyle.Flat;
            btnEntregar.FlatAppearance.BorderSize = 0;
            btnEntregar.Cursor = Cursors.Hand;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegistrarDevolucion.Location = new Point(822, 526);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(162, 32);
            btnRegistrarDevolucion.TabIndex = 7;
            btnRegistrarDevolucion.Text = "&Registrar devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = false;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
            btnRegistrarDevolucion.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrarDevolucion.ForeColor = Color.White;
            btnRegistrarDevolucion.FlatStyle = FlatStyle.Flat;
            btnRegistrarDevolucion.FlatAppearance.BorderSize = 0;
            btnRegistrarDevolucion.Cursor = Cursors.Hand;
            // 
            // dgvContrataciones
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
            dgvContrataciones.AllowUserToAddRows = false;
            dgvContrataciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvContrataciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContrataciones.BackgroundColor = Color.White;
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvContrataciones.Columns.AddRange(new DataGridViewColumn[] { IdContratacion, IdSolicitud, Fecha, FechaInicioAlquiler, FechaFinAlquiler, Estado });
            dgvContrataciones.Location = new Point(24, 104);
            dgvContrataciones.MultiSelect = false;
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.Size = new Size(960, 410);
            dgvContrataciones.TabIndex = 2;
            dgvContrataciones.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvContrataciones.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvContrataciones.DefaultCellStyle = estiloFilas1;
            dgvContrataciones.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvContrataciones.ColumnHeadersHeight = 32;
            dgvContrataciones.EnableHeadersVisualStyles = false;
            dgvContrataciones.BorderStyle = BorderStyle.None;
            dgvContrataciones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvContrataciones.GridColor = Color.FromArgb(225, 229, 236);
            dgvContrataciones.RowHeadersVisible = false;
            dgvContrataciones.AllowUserToResizeRows = false;
            dgvContrataciones.RowTemplate.Height = 28;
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
            btnAsignarEquipos.Location = new Point(189, 526);
            btnAsignarEquipos.Name = "btnAsignarEquipos";
            btnAsignarEquipos.Size = new Size(130, 32);
            btnAsignarEquipos.TabIndex = 4;
            btnAsignarEquipos.Text = "&Asignar equipos";
            btnAsignarEquipos.UseVisualStyleBackColor = false;
            btnAsignarEquipos.Click += btnAsignarEquipos_Click;
            btnAsignarEquipos.BackColor = Color.FromArgb(28, 100, 175);
            btnAsignarEquipos.ForeColor = Color.White;
            btnAsignarEquipos.FlatStyle = FlatStyle.Flat;
            btnAsignarEquipos.FlatAppearance.BorderSize = 0;
            btnAsignarEquipos.Cursor = Cursors.Hand;
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Items.AddRange(new object[] { "Todas", "PendientePreparacion", "EnPreparacion", "Entregada", "Finalizada", "PreparacionCompletada" });
            cbVerTipos.Location = new Point(78, 72);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(200, 23);
            cbVerTipos.TabIndex = 1;
            cbVerTipos.SelectedIndexChanged += cbVerTipos_SelectedIndexChanged;
            cbVerTipos.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(24, 76);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 0;
            lblVerSeparado.Text = "Estado:";
            lblVerSeparado.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Location = new Point(689, 526);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(123, 32);
            btnRegistrarPago.TabIndex = 8;
            btnRegistrarPago.Text = "&Registrar pago";
            btnRegistrarPago.UseVisualStyleBackColor = false;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            btnRegistrarPago.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegistrarPago.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrarPago.ForeColor = Color.White;
            btnRegistrarPago.FlatStyle = FlatStyle.Flat;
            btnRegistrarPago.FlatAppearance.BorderSize = 0;
            btnRegistrarPago.Cursor = Cursors.Hand;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 10;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(164, 25);
            lblTitulo.Text = "Contrataciones";
            lblTitulo.TabIndex = 0;
            // 
            // FrmListadoContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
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
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Name = "FrmListadoContrataciones";
            Text = "Contrataciones";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            pnlEncabezado.ResumeLayout(false);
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