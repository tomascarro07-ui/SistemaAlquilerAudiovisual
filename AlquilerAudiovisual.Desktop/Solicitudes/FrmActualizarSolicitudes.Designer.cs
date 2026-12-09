namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    partial class FrmActualizarSolicitudes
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
            lblCliente = new Label();
            cbClientes = new ComboBox();
            btnCancelar = new Button();
            btnGuardar = new Button();
            nudAsistentes = new NumericUpDown();
            cbTipoEvento = new ComboBox();
            dtpHoraFin = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            txtUbicacion = new TextBox();
            lblTipoEvento = new Label();
            lblCantidadAsistentes = new Label();
            lblHoraFinalizacion = new Label();
            lblHoraInicio = new Label();
            lblFechaFin = new Label();
            lblFechaInicio = new Label();
            lblUbicacion = new Label();
            lblTipos = new Label();
            lblDetalles = new Label();
            dgvTipos = new DataGridView();
            nudCantidadEquipo = new NumericUpDown();
            btnAgregarDetalle = new Button();
            dgvDetalles = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEquipo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.Anchor = AnchorStyles.None; // CAMBIO
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(141, 229);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(123, 15);
            lblCliente.TabIndex = 37;
            lblCliente.Text = "Cliente de la solicitud:";
            // 
            // cbClientes
            // 
            cbClientes.Anchor = AnchorStyles.None; // CAMBIO
            cbClientes.FormattingEnabled = true;
            cbClientes.Location = new Point(144, 248);
            cbClientes.Name = "cbClientes";
            cbClientes.Size = new Size(199, 23);
            cbClientes.TabIndex = 36;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.None; // CAMBIO
            btnCancelar.Location = new Point(267, 505);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(102, 23);
            btnCancelar.TabIndex = 35;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.None; // CAMBIO
            btnGuardar.Location = new Point(418, 505);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(102, 23);
            btnGuardar.TabIndex = 34;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // nudAsistentes
            // 
            nudAsistentes.Anchor = AnchorStyles.None; // CAMBIO
            nudAsistentes.Location = new Point(144, 51);
            nudAsistentes.Name = "nudAsistentes";
            nudAsistentes.Size = new Size(200, 23);
            nudAsistentes.TabIndex = 33;
            nudAsistentes.TextAlign = HorizontalAlignment.Right;
            // 
            // cbTipoEvento
            // 
            cbTipoEvento.Anchor = AnchorStyles.None; // CAMBIO
            cbTipoEvento.FormattingEnabled = true;
            cbTipoEvento.Location = new Point(461, 51);
            cbTipoEvento.Name = "cbTipoEvento";
            cbTipoEvento.Size = new Size(199, 23);
            cbTipoEvento.TabIndex = 32;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Anchor = AnchorStyles.None; // CAMBIO
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(459, 182);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(200, 23);
            dtpHoraFin.TabIndex = 31;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Anchor = AnchorStyles.None; // CAMBIO
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(144, 182);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(200, 23);
            dtpHoraInicio.TabIndex = 30;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Anchor = AnchorStyles.None; // CAMBIO
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(460, 114);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(200, 23);
            dtpFechaFin.TabIndex = 29;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Anchor = AnchorStyles.None; // CAMBIO
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(143, 114);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(200, 23);
            dtpFechaInicio.TabIndex = 28;
            // 
            // txtUbicacion
            // 
            txtUbicacion.Anchor = AnchorStyles.None; // CAMBIO
            txtUbicacion.Location = new Point(459, 247);
            txtUbicacion.Multiline = true;
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(201, 57);
            txtUbicacion.TabIndex = 27;
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.Anchor = AnchorStyles.None; // CAMBIO
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Location = new Point(461, 33);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(89, 15);
            lblTipoEvento.TabIndex = 26;
            lblTipoEvento.Text = "Tipo de evento:";
            // 
            // lblCantidadAsistentes
            // 
            lblCantidadAsistentes.Anchor = AnchorStyles.None; // CAMBIO
            lblCantidadAsistentes.AutoSize = true;
            lblCantidadAsistentes.Location = new Point(144, 33);
            lblCantidadAsistentes.Name = "lblCantidadAsistentes";
            lblCantidadAsistentes.Size = new Size(128, 15);
            lblCantidadAsistentes.TabIndex = 25;
            lblCantidadAsistentes.Text = "Cantidad de asistentes:";
            // 
            // lblHoraFinalizacion
            // 
            lblHoraFinalizacion.Anchor = AnchorStyles.None; // CAMBIO
            lblHoraFinalizacion.AutoSize = true;
            lblHoraFinalizacion.Location = new Point(460, 164);
            lblHoraFinalizacion.Name = "lblHoraFinalizacion";
            lblHoraFinalizacion.Size = new Size(115, 15);
            lblHoraFinalizacion.TabIndex = 24;
            lblHoraFinalizacion.Text = "Hora de finalización:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.Anchor = AnchorStyles.None; // CAMBIO
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(141, 164);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(84, 15);
            lblHoraInicio.TabIndex = 23;
            lblHoraInicio.Text = "Hora de inicio:";
            // 
            // lblFechaFin
            // 
            lblFechaFin.Anchor = AnchorStyles.None; // CAMBIO
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(459, 96);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(120, 15);
            lblFechaFin.TabIndex = 22;
            lblFechaFin.Text = "Fecha de finalización:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.Anchor = AnchorStyles.None; // CAMBIO
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(142, 96);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(89, 15);
            lblFechaInicio.TabIndex = 21;
            lblFechaInicio.Text = "Fecha de inicio:";
            // 
            // lblUbicacion
            // 
            lblUbicacion.Anchor = AnchorStyles.None; // CAMBIO
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(459, 229);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(63, 15);
            lblUbicacion.TabIndex = 20;
            lblUbicacion.Text = "Ubicacion:";
            // 
            // lblTipos
            // 
            lblTipos.Anchor = AnchorStyles.None;
            lblTipos.AutoSize = true;
            lblTipos.Location = new Point(126, 312);
            lblTipos.Name = "lblTipos";
            lblTipos.Size = new Size(125, 15);
            lblTipos.TabIndex = 38;
            lblTipos.Text = "Tipos de equipamiento:";
            // 
            // lblDetalles
            // 
            lblDetalles.Anchor = AnchorStyles.None;
            lblDetalles.AutoSize = true;
            lblDetalles.Location = new Point(654, 312);
            lblDetalles.Name = "lblDetalles";
            lblDetalles.Size = new Size(141, 15);
            lblDetalles.TabIndex = 39;
            lblDetalles.Text = "Equipamiento solicitado:";
            // 
            // dgvTipos
            // 
            dgvTipos.AllowUserToAddRows = false;
            dgvTipos.Anchor = AnchorStyles.None;
            dgvTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipos.BackgroundColor = SystemColors.ButtonFace;
            dgvTipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTipos.Location = new Point(126, 330);
            dgvTipos.MultiSelect = false;
            dgvTipos.Name = "dgvTipos";
            dgvTipos.ReadOnly = true;
            dgvTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipos.Size = new Size(342, 150);
            dgvTipos.TabIndex = 40;
            // 
            // nudCantidadEquipo
            // 
            nudCantidadEquipo.Anchor = AnchorStyles.None;
            nudCantidadEquipo.Location = new Point(503, 381);
            nudCantidadEquipo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidadEquipo.Name = "nudCantidadEquipo";
            nudCantidadEquipo.Size = new Size(120, 23);
            nudCantidadEquipo.TabIndex = 41;
            nudCantidadEquipo.TextAlign = HorizontalAlignment.Right;
            nudCantidadEquipo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Anchor = AnchorStyles.None;
            btnAgregarDetalle.Location = new Point(503, 420);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(120, 23);
            btnAgregarDetalle.TabIndex = 42;
            btnAgregarDetalle.Text = "&Agregar / cambiar";
            btnAgregarDetalle.UseVisualStyleBackColor = true;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.Anchor = AnchorStyles.None;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.BackgroundColor = SystemColors.ButtonFace;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(654, 330);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.Size = new Size(240, 150);
            dgvDetalles.TabIndex = 43;
            // 
            // FrmActualizarSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1136, 560);
            Controls.Add(dgvDetalles);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(nudCantidadEquipo);
            Controls.Add(dgvTipos);
            Controls.Add(lblDetalles);
            Controls.Add(lblTipos);
            Controls.Add(lblCliente);
            Controls.Add(cbClientes);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(nudAsistentes);
            Controls.Add(cbTipoEvento);
            Controls.Add(dtpHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(txtUbicacion);
            Controls.Add(lblTipoEvento);
            Controls.Add(lblCantidadAsistentes);
            Controls.Add(lblHoraFinalizacion);
            Controls.Add(lblHoraInicio);
            Controls.Add(lblFechaFin);
            Controls.Add(lblFechaInicio);
            Controls.Add(lblUbicacion);
            Name = "FrmActualizarSolicitudes";
            Text = "FrmActualizarSolicitudes";
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEquipo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private ComboBox cbClientes;
        private Button btnCancelar;
        private Button btnGuardar;
        private NumericUpDown nudAsistentes;
        private ComboBox cbTipoEvento;
        private DateTimePicker dtpHoraFin;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpFechaInicio;
        private TextBox txtUbicacion;
        private Label lblTipoEvento;
        private Label lblCantidadAsistentes;
        private Label lblHoraFinalizacion;
        private Label lblHoraInicio;
        private Label lblFechaFin;
        private Label lblFechaInicio;
        private Label lblUbicacion;
        private Label lblTipos;
        private Label lblDetalles;
        private DataGridView dgvTipos;
        private NumericUpDown nudCantidadEquipo;
        private Button btnAgregarDetalle;
        private DataGridView dgvDetalles;
    }
}