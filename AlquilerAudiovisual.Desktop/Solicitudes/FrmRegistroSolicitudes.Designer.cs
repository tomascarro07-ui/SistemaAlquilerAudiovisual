namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    partial class FrmRegistroSolicitudes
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
            lblUbicacion = new Label();
            lblFechaInicio = new Label();
            lblFechaFin = new Label();
            lblHoraInicio = new Label();
            lblHoraFinalizacion = new Label();
            lblCantidadAsistentes = new Label();
            lblTipoEvento = new Label();
            txtUbicacion = new TextBox();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            dtpHoraFin = new DateTimePicker();
            cbTipoEvento = new ComboBox();
            nudAsistentes = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            cbClientes = new ComboBox();
            lblCliente = new Label();
            dgvTipos = new DataGridView();
            IdTipoEquipamiento = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            nudCantidadEquipo = new NumericUpDown();
            btnAgregarDetalle = new Button();
            dgvDetalles = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEquipo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // lblUbicacion
            // 
            lblUbicacion.Anchor = AnchorStyles.None;
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(654, 232);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(63, 15);
            lblUbicacion.TabIndex = 1;
            lblUbicacion.Text = "Ubicacion:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.Anchor = AnchorStyles.None;
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(166, 99);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(89, 15);
            lblFechaInicio.TabIndex = 2;
            lblFechaInicio.Text = "Fecha de inicio:";
            // 
            // lblFechaFin
            // 
            lblFechaFin.Anchor = AnchorStyles.None;
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(652, 99);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(120, 15);
            lblFechaFin.TabIndex = 3;
            lblFechaFin.Text = "Fecha de finalización:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.Anchor = AnchorStyles.None;
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(164, 167);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(84, 15);
            lblHoraInicio.TabIndex = 4;
            lblHoraInicio.Text = "Hora de inicio:";
            // 
            // lblHoraFinalizacion
            // 
            lblHoraFinalizacion.Anchor = AnchorStyles.None;
            lblHoraFinalizacion.AutoSize = true;
            lblHoraFinalizacion.Location = new Point(654, 167);
            lblHoraFinalizacion.Name = "lblHoraFinalizacion";
            lblHoraFinalizacion.Size = new Size(115, 15);
            lblHoraFinalizacion.TabIndex = 5;
            lblHoraFinalizacion.Text = "Hora de finalización:";
            // 
            // lblCantidadAsistentes
            // 
            lblCantidadAsistentes.Anchor = AnchorStyles.None;
            lblCantidadAsistentes.AutoSize = true;
            lblCantidadAsistentes.Location = new Point(167, 36);
            lblCantidadAsistentes.Name = "lblCantidadAsistentes";
            lblCantidadAsistentes.Size = new Size(128, 15);
            lblCantidadAsistentes.TabIndex = 6;
            lblCantidadAsistentes.Text = "Cantidad de asistentes:";
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.Anchor = AnchorStyles.None;
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Location = new Point(653, 36);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(89, 15);
            lblTipoEvento.TabIndex = 7;
            lblTipoEvento.Text = "Tipo de evento:";
            // 
            // txtUbicacion
            // 
            txtUbicacion.Anchor = AnchorStyles.None;
            txtUbicacion.Location = new Point(654, 250);
            txtUbicacion.Multiline = true;
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(240, 23);
            txtUbicacion.TabIndex = 9;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Anchor = AnchorStyles.None;
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(167, 117);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(250, 23);
            dtpFechaInicio.TabIndex = 10;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Anchor = AnchorStyles.None;
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(653, 117);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(239, 23);
            dtpFechaFin.TabIndex = 11;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Anchor = AnchorStyles.None;
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(167, 185);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(250, 23);
            dtpHoraInicio.TabIndex = 12;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Anchor = AnchorStyles.None;
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(653, 185);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(239, 23);
            dtpHoraFin.TabIndex = 13;
            // 
            // cbTipoEvento
            // 
            cbTipoEvento.Anchor = AnchorStyles.None;
            cbTipoEvento.FormattingEnabled = true;
            cbTipoEvento.Location = new Point(653, 54);
            cbTipoEvento.Name = "cbTipoEvento";
            cbTipoEvento.Size = new Size(238, 23);
            cbTipoEvento.TabIndex = 14;
            // 
            // nudAsistentes
            // 
            nudAsistentes.Anchor = AnchorStyles.None;
            nudAsistentes.Location = new Point(167, 54);
            nudAsistentes.Name = "nudAsistentes";
            nudAsistentes.Size = new Size(250, 23);
            nudAsistentes.TabIndex = 15;
            nudAsistentes.TextAlign = HorizontalAlignment.Right;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.None;
            btnGuardar.Location = new Point(592, 512);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(102, 23);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.None;
            btnCancelar.Location = new Point(441, 512);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(102, 23);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // cbClientes
            // 
            cbClientes.Anchor = AnchorStyles.None;
            cbClientes.FormattingEnabled = true;
            cbClientes.Location = new Point(167, 250);
            cbClientes.Name = "cbClientes";
            cbClientes.Size = new Size(249, 23);
            cbClientes.TabIndex = 18;
            // 
            // lblCliente
            // 
            lblCliente.Anchor = AnchorStyles.None;
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(164, 231);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(123, 15);
            lblCliente.TabIndex = 19;
            lblCliente.Text = "Cliente de la solicitud:";
            // 
            // dgvTipos
            // 
            dgvTipos.AllowUserToAddRows = false;
            dgvTipos.Anchor = AnchorStyles.None;
            dgvTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipos.BackgroundColor = SystemColors.ButtonFace;
            dgvTipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTipos.Columns.AddRange(new DataGridViewColumn[] { IdTipoEquipamiento, Nombre, Descripcion });
            dgvTipos.Location = new Point(126, 313);
            dgvTipos.MultiSelect = false;
            dgvTipos.Name = "dgvTipos";
            dgvTipos.ReadOnly = true;
            dgvTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipos.Size = new Size(342, 150);
            dgvTipos.TabIndex = 20;
            // 
            // IdTipoEquipamiento
            // 
            IdTipoEquipamiento.DataPropertyName = "IdTipoEquipamiento";
            IdTipoEquipamiento.HeaderText = "Id";
            IdTipoEquipamiento.Name = "IdTipoEquipamiento";
            IdTipoEquipamiento.ReadOnly = true;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Descripcion
            // 
            Descripcion.DataPropertyName = "Descripcion";
            Descripcion.HeaderText = "Descripcion";
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            // 
            // nudCantidadEquipo
            // 
            nudCantidadEquipo.Anchor = AnchorStyles.None;
            nudCantidadEquipo.Location = new Point(503, 364);
            nudCantidadEquipo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidadEquipo.Name = "nudCantidadEquipo";
            nudCantidadEquipo.Size = new Size(120, 23);
            nudCantidadEquipo.TabIndex = 21;
            nudCantidadEquipo.TextAlign = HorizontalAlignment.Right;
            nudCantidadEquipo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Anchor = AnchorStyles.None;
            btnAgregarDetalle.Location = new Point(503, 403);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(120, 23);
            btnAgregarDetalle.TabIndex = 22;
            btnAgregarDetalle.Text = "&Agregar";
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
            dgvDetalles.Location = new Point(654, 313);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.Size = new Size(240, 150);
            dgvDetalles.TabIndex = 23;
            // 
            // FrmRegistroSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1136, 597);
            Controls.Add(dgvDetalles);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(nudCantidadEquipo);
            Controls.Add(dgvTipos);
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
            Name = "FrmRegistroSolicitudes";
            Text = "FrmRegistroSolicitudes";
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEquipo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblUbicacion;
        private Label lblFechaInicio;
        private Label lblFechaFin;
        private Label lblHoraInicio;
        private Label lblHoraFinalizacion;
        private Label lblCantidadAsistentes;
        private Label lblTipoEvento;
        private TextBox txtUbicacion;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpHoraFin;
        private ComboBox cbTipoEvento;
        private NumericUpDown nudAsistentes;
        private Button btnGuardar;
        private Button btnCancelar;
        private ComboBox cbClientes;
        private Label lblCliente;
        private DataGridView dgvTipos;
        private NumericUpDown nudCantidadEquipo;
        private Button btnAgregarDetalle;
        private DataGridView dgvDetalles;
        private DataGridViewTextBoxColumn IdTipoEquipamiento;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn TipoEquipamiento;
    }
}