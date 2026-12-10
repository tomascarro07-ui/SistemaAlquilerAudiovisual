namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    partial class FrmListadoSolicitudes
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
            btnAgregarUsuario = new Button();
            btnEditarDatos = new Button();
            btnAceptarSolicitud = new Button();
            btnRechazarSolicitud = new Button();
            dgvSolicitudes = new DataGridView();
            IdSolicitud = new DataGridViewTextBoxColumn();
            FechaSolicitud = new DataGridViewTextBoxColumn();
            Ubicacion = new DataGridViewTextBoxColumn();
            FechaInicio = new DataGridViewTextBoxColumn();
            FechaFin = new DataGridViewTextBoxColumn();
            HoraInicio = new DataGridViewTextBoxColumn();
            HoraFin = new DataGridViewTextBoxColumn();
            CantidadAsistentes = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            TipoEvento = new DataGridViewTextBoxColumn();
            btnCancelarSolicitud = new Button();
            btnGenerarContratacion = new Button();
            lblVerSeparado = new Label();
            cbVerTipos = new ComboBox();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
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
            btnVolver.TabIndex = 8;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarUsuario.Location = new Point(24, 526);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(142, 32);
            btnAgregarUsuario.TabIndex = 3;
            btnAgregarUsuario.Text = "&Agregar solicitud";
            btnAgregarUsuario.UseVisualStyleBackColor = false;
            btnAgregarUsuario.Click += btnAgregarUsuario_Click;
            btnAgregarUsuario.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarUsuario.ForeColor = Color.White;
            btnAgregarUsuario.FlatStyle = FlatStyle.Flat;
            btnAgregarUsuario.FlatAppearance.BorderSize = 0;
            btnAgregarUsuario.Cursor = Cursors.Hand;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditarDatos.Location = new Point(176, 526);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(194, 32);
            btnEditarDatos.TabIndex = 4;
            btnEditarDatos.Text = "&Editar datos de solicitud";
            btnEditarDatos.UseVisualStyleBackColor = false;
            btnEditarDatos.Click += btnEditarDatos_Click;
            btnEditarDatos.BackColor = Color.FromArgb(226, 231, 238);
            btnEditarDatos.ForeColor = Color.FromArgb(40, 50, 70);
            btnEditarDatos.FlatStyle = FlatStyle.Flat;
            btnEditarDatos.FlatAppearance.BorderSize = 0;
            btnEditarDatos.Cursor = Cursors.Hand;
            // 
            // btnAceptarSolicitud
            // 
            btnAceptarSolicitud.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAceptarSolicitud.Location = new Point(524, 526);
            btnAceptarSolicitud.Name = "btnAceptarSolicitud";
            btnAceptarSolicitud.Size = new Size(142, 32);
            btnAceptarSolicitud.TabIndex = 7;
            btnAceptarSolicitud.Text = "&Aceptar solicitud";
            btnAceptarSolicitud.UseVisualStyleBackColor = false;
            btnAceptarSolicitud.Click += btnAceptarSolicitud_Click;
            btnAceptarSolicitud.BackColor = Color.FromArgb(28, 100, 175);
            btnAceptarSolicitud.ForeColor = Color.White;
            btnAceptarSolicitud.FlatStyle = FlatStyle.Flat;
            btnAceptarSolicitud.FlatAppearance.BorderSize = 0;
            btnAceptarSolicitud.Cursor = Cursors.Hand;
            // 
            // btnRechazarSolicitud
            // 
            btnRechazarSolicitud.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRechazarSolicitud.Location = new Point(676, 526);
            btnRechazarSolicitud.Name = "btnRechazarSolicitud";
            btnRechazarSolicitud.Size = new Size(149, 32);
            btnRechazarSolicitud.TabIndex = 6;
            btnRechazarSolicitud.Text = "&Rechazar solicitud";
            btnRechazarSolicitud.UseVisualStyleBackColor = false;
            btnRechazarSolicitud.Click += btnRechazarSolicitud_Click;
            btnRechazarSolicitud.BackColor = Color.FromArgb(190, 60, 50);
            btnRechazarSolicitud.ForeColor = Color.White;
            btnRechazarSolicitud.FlatStyle = FlatStyle.Flat;
            btnRechazarSolicitud.FlatAppearance.BorderSize = 0;
            btnRechazarSolicitud.Cursor = Cursors.Hand;
            // 
            // dgvSolicitudes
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
            dgvSolicitudes.AllowUserToAddRows = false;
            dgvSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSolicitudes.BackgroundColor = Color.White;
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSolicitudes.Columns.AddRange(new DataGridViewColumn[] { IdSolicitud, FechaSolicitud, Ubicacion, FechaInicio, FechaFin, HoraInicio, HoraFin, CantidadAsistentes, Estado, TipoEvento });
            dgvSolicitudes.Location = new Point(24, 104);
            dgvSolicitudes.MultiSelect = false;
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.ReadOnly = true;
            dgvSolicitudes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSolicitudes.Size = new Size(960, 410);
            dgvSolicitudes.TabIndex = 2;
            dgvSolicitudes.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvSolicitudes.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvSolicitudes.DefaultCellStyle = estiloFilas1;
            dgvSolicitudes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSolicitudes.ColumnHeadersHeight = 32;
            dgvSolicitudes.EnableHeadersVisualStyles = false;
            dgvSolicitudes.BorderStyle = BorderStyle.None;
            dgvSolicitudes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSolicitudes.GridColor = Color.FromArgb(225, 229, 236);
            dgvSolicitudes.RowHeadersVisible = false;
            dgvSolicitudes.AllowUserToResizeRows = false;
            dgvSolicitudes.RowTemplate.Height = 28;
            // 
            // IdSolicitud
            // 
            IdSolicitud.DataPropertyName = "IdSolicitud";
            IdSolicitud.HeaderText = "ID";
            IdSolicitud.Name = "IdSolicitud";
            IdSolicitud.ReadOnly = true;
            // 
            // FechaSolicitud
            // 
            FechaSolicitud.DataPropertyName = "FechaSolicitud";
            FechaSolicitud.HeaderText = "Fecha de Solicitud";
            FechaSolicitud.Name = "FechaSolicitud";
            FechaSolicitud.ReadOnly = true;
            // 
            // Ubicacion
            // 
            Ubicacion.DataPropertyName = "Ubicacion";
            Ubicacion.HeaderText = "Ubicacion";
            Ubicacion.Name = "Ubicacion";
            Ubicacion.ReadOnly = true;
            // 
            // FechaInicio
            // 
            FechaInicio.DataPropertyName = "FechaInicio";
            FechaInicio.HeaderText = "Fecha de inicio";
            FechaInicio.Name = "FechaInicio";
            FechaInicio.ReadOnly = true;
            // 
            // FechaFin
            // 
            FechaFin.DataPropertyName = "FechaFin";
            FechaFin.HeaderText = "Fecha de finalizacion";
            FechaFin.Name = "FechaFin";
            FechaFin.ReadOnly = true;
            // 
            // HoraInicio
            // 
            HoraInicio.DataPropertyName = "HoraInicio";
            HoraInicio.HeaderText = "Hora de inicio";
            HoraInicio.Name = "HoraInicio";
            HoraInicio.ReadOnly = true;
            // 
            // HoraFin
            // 
            HoraFin.DataPropertyName = "HoraFin";
            HoraFin.HeaderText = "Hora de finalizacion";
            HoraFin.Name = "HoraFin";
            HoraFin.ReadOnly = true;
            // 
            // CantidadAsistentes
            // 
            CantidadAsistentes.DataPropertyName = "CantidadAsistentes";
            CantidadAsistentes.HeaderText = "Cantidad de asistentes";
            CantidadAsistentes.Name = "CantidadAsistentes";
            CantidadAsistentes.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // TipoEvento
            // 
            TipoEvento.DataPropertyName = "TipoEvento";
            TipoEvento.HeaderText = "Tipo de evento";
            TipoEvento.Name = "TipoEvento";
            TipoEvento.ReadOnly = true;
            // 
            // btnCancelarSolicitud
            // 
            btnCancelarSolicitud.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelarSolicitud.Location = new Point(835, 526);
            btnCancelarSolicitud.Name = "btnCancelarSolicitud";
            btnCancelarSolicitud.Size = new Size(149, 32);
            btnCancelarSolicitud.TabIndex = 5;
            btnCancelarSolicitud.Text = "&Cancelar solicitud";
            btnCancelarSolicitud.UseVisualStyleBackColor = false;
            btnCancelarSolicitud.Click += btnCancelarSolicitud_Click;
            btnCancelarSolicitud.BackColor = Color.FromArgb(190, 60, 50);
            btnCancelarSolicitud.ForeColor = Color.White;
            btnCancelarSolicitud.FlatStyle = FlatStyle.Flat;
            btnCancelarSolicitud.FlatAppearance.BorderSize = 0;
            btnCancelarSolicitud.Cursor = Cursors.Hand;
            // 
            // btnGenerarContratacion
            // 
            btnGenerarContratacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGenerarContratacion.Location = new Point(822, 566);
            btnGenerarContratacion.Name = "btnGenerarContratacion";
            btnGenerarContratacion.Size = new Size(162, 32);
            btnGenerarContratacion.TabIndex = 9;
            btnGenerarContratacion.Text = "&Generar contratacion";
            btnGenerarContratacion.UseVisualStyleBackColor = false;
            btnGenerarContratacion.Click += btnGenerarContratacion_Click;
            btnGenerarContratacion.BackColor = Color.FromArgb(28, 100, 175);
            btnGenerarContratacion.ForeColor = Color.White;
            btnGenerarContratacion.FlatStyle = FlatStyle.Flat;
            btnGenerarContratacion.FlatAppearance.BorderSize = 0;
            btnGenerarContratacion.Cursor = Cursors.Hand;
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
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Items.AddRange(new object[] { "Todas", "Pendiente", "Aceptada", "Modificada", "Rechazada", "Cancelada" });
            cbVerTipos.Location = new Point(78, 72);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(200, 23);
            cbVerTipos.TabIndex = 1;
            cbVerTipos.SelectedIndexChanged += cbVerTipos_SelectedIndexChanged;
            cbVerTipos.DropDownStyle = ComboBoxStyle.DropDownList;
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
            lblTitulo.Size = new Size(131, 25);
            lblTitulo.Text = "Solicitudes";
            lblTitulo.TabIndex = 0;
            // 
            // FrmListadoSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnGenerarContratacion);
            Controls.Add(btnVolver);
            Controls.Add(btnAceptarSolicitud);
            Controls.Add(btnRechazarSolicitud);
            Controls.Add(btnCancelarSolicitud);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(dgvSolicitudes);
            Controls.Add(cbVerTipos);
            Controls.Add(lblVerSeparado);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoSolicitudes";
            Text = "Solicitudes";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Button btnAgregarUsuario;
        private Button btnEditarDatos;
        private Button btnAceptarSolicitud;
        private Button btnRechazarSolicitud;
        private DataGridView dgvSolicitudes;
        private DataGridViewTextBoxColumn IdSolicitud;
        private DataGridViewTextBoxColumn FechaSolicitud;
        private DataGridViewTextBoxColumn Ubicacion;
        private DataGridViewTextBoxColumn FechaInicio;
        private DataGridViewTextBoxColumn FechaFin;
        private DataGridViewTextBoxColumn HoraInicio;
        private DataGridViewTextBoxColumn HoraFin;
        private DataGridViewTextBoxColumn CantidadAsistentes;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn TipoEvento;
        private Button btnCancelarSolicitud;
        private Button btnGenerarContratacion;
        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}