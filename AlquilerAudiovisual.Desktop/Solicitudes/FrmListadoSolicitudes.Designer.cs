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
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(12, 507);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 12;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarUsuario.Location = new Point(173, 451);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(115, 23);
            btnAgregarUsuario.TabIndex = 11;
            btnAgregarUsuario.Text = "&Agregar solicitud";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            btnAgregarUsuario.Click += btnAgregarUsuario_Click;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditarDatos.Location = new Point(12, 451);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(155, 23);
            btnEditarDatos.TabIndex = 10;
            btnEditarDatos.Text = "&Editar datos de solicitud";
            btnEditarDatos.UseVisualStyleBackColor = true;
            btnEditarDatos.Click += btnEditarDatos_Click;
            // 
            // btnAceptarSolicitud
            // 
            btnAceptarSolicitud.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAceptarSolicitud.Location = new Point(567, 451);
            btnAceptarSolicitud.Name = "btnAceptarSolicitud";
            btnAceptarSolicitud.Size = new Size(105, 23);
            btnAceptarSolicitud.TabIndex = 9;
            btnAceptarSolicitud.Text = "&Aceptar solicitud";
            btnAceptarSolicitud.UseVisualStyleBackColor = true;
            btnAceptarSolicitud.Click += btnAceptarSolicitud_Click;
            // 
            // btnRechazarSolicitud
            // 
            btnRechazarSolicitud.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRechazarSolicitud.Location = new Point(678, 451);
            btnRechazarSolicitud.Name = "btnRechazarSolicitud";
            btnRechazarSolicitud.Size = new Size(110, 23);
            btnRechazarSolicitud.TabIndex = 8;
            btnRechazarSolicitud.Text = "&Rechazar solicitud";
            btnRechazarSolicitud.UseVisualStyleBackColor = true;
            btnRechazarSolicitud.Click += btnRechazarSolicitud_Click;
            // 
            // dgvSolicitudes
            // 
            dgvSolicitudes.AllowUserToAddRows = false;
            dgvSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSolicitudes.BackgroundColor = SystemColors.Window;
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitudes.Columns.AddRange(new DataGridViewColumn[] { IdSolicitud, FechaSolicitud, Ubicacion, FechaInicio, FechaFin, HoraInicio, HoraFin, CantidadAsistentes, Estado, TipoEvento });
            dgvSolicitudes.Location = new Point(12, 50);
            dgvSolicitudes.MultiSelect = false;
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.ReadOnly = true;
            dgvSolicitudes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSolicitudes.Size = new Size(776, 395);
            dgvSolicitudes.TabIndex = 7;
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
            btnCancelarSolicitud.Location = new Point(450, 451);
            btnCancelarSolicitud.Name = "btnCancelarSolicitud";
            btnCancelarSolicitud.Size = new Size(111, 23);
            btnCancelarSolicitud.TabIndex = 13;
            btnCancelarSolicitud.Text = "&Cancelar solicitud";
            btnCancelarSolicitud.UseVisualStyleBackColor = true;
            btnCancelarSolicitud.Click += btnCancelarSolicitud_Click;
            // 
            // btnGenerarContratacion
            // 
            btnGenerarContratacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGenerarContratacion.Location = new Point(654, 507);
            btnGenerarContratacion.Name = "btnGenerarContratacion";
            btnGenerarContratacion.Size = new Size(134, 23);
            btnGenerarContratacion.TabIndex = 14;
            btnGenerarContratacion.Text = "&Generar contratacion";
            btnGenerarContratacion.UseVisualStyleBackColor = true;
            btnGenerarContratacion.Click += btnGenerarContratacion_Click;
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(586, 15);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 25;
            lblVerSeparado.Text = "Ver:";
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(618, 12);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(170, 23);
            cbVerTipos.TabIndex = 24;
            // 
            // FrmListadoSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 549);
            Controls.Add(lblVerSeparado);
            Controls.Add(cbVerTipos);
            Controls.Add(btnGenerarContratacion);
            Controls.Add(btnCancelarSolicitud);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnAceptarSolicitud);
            Controls.Add(btnRechazarSolicitud);
            Controls.Add(dgvSolicitudes);
            Name = "FrmListadoSolicitudes";
            Text = "FrmListadoSolicitudes";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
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
    }
}