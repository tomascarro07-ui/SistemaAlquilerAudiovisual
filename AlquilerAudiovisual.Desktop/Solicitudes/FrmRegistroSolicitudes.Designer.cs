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
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlDatos = new Panel();
            pnlEquipos = new Panel();
            lblTipos = new Label();
            lblDetalles = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloEncabezado2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas2 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEquipo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlDatos.SuspendLayout();
            pnlEquipos.SuspendLayout();
            SuspendLayout();
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(30, 254);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(63, 15);
            lblUbicacion.TabIndex = 14;
            lblUbicacion.Text = "Ubicacion:";
            lblUbicacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(30, 142);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(89, 15);
            lblFechaInicio.TabIndex = 6;
            lblFechaInicio.Text = "Fecha de inicio:";
            lblFechaInicio.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(245, 142);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(120, 15);
            lblFechaFin.TabIndex = 8;
            lblFechaFin.Text = "Fecha de finalización:";
            lblFechaFin.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(30, 198);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(84, 15);
            lblHoraInicio.TabIndex = 10;
            lblHoraInicio.Text = "Hora de inicio:";
            lblHoraInicio.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblHoraFinalizacion
            // 
            lblHoraFinalizacion.AutoSize = true;
            lblHoraFinalizacion.Location = new Point(245, 198);
            lblHoraFinalizacion.Name = "lblHoraFinalizacion";
            lblHoraFinalizacion.Size = new Size(115, 15);
            lblHoraFinalizacion.TabIndex = 12;
            lblHoraFinalizacion.Text = "Hora de finalización:";
            lblHoraFinalizacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblCantidadAsistentes
            // 
            lblCantidadAsistentes.AutoSize = true;
            lblCantidadAsistentes.Location = new Point(245, 86);
            lblCantidadAsistentes.Name = "lblCantidadAsistentes";
            lblCantidadAsistentes.Size = new Size(128, 15);
            lblCantidadAsistentes.TabIndex = 4;
            lblCantidadAsistentes.Text = "Cantidad de asistentes:";
            lblCantidadAsistentes.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Location = new Point(30, 86);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(89, 15);
            lblTipoEvento.TabIndex = 2;
            lblTipoEvento.Text = "Tipo de evento:";
            lblTipoEvento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(30, 274);
            txtUbicacion.Multiline = true;
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(410, 62);
            txtUbicacion.TabIndex = 15;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(30, 162);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(195, 23);
            dtpFechaInicio.TabIndex = 7;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(245, 162);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(195, 23);
            dtpFechaFin.TabIndex = 9;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(30, 218);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(195, 23);
            dtpHoraInicio.TabIndex = 11;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(245, 218);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(195, 23);
            dtpHoraFin.TabIndex = 13;
            // 
            // cbTipoEvento
            // 
            cbTipoEvento.FormattingEnabled = true;
            cbTipoEvento.Location = new Point(30, 106);
            cbTipoEvento.Name = "cbTipoEvento";
            cbTipoEvento.Size = new Size(195, 23);
            cbTipoEvento.TabIndex = 3;
            // 
            // nudAsistentes
            // 
            nudAsistentes.Location = new Point(245, 106);
            nudAsistentes.Name = "nudAsistentes";
            nudAsistentes.Size = new Size(195, 23);
            nudAsistentes.TabIndex = 5;
            nudAsistentes.TextAlign = HorizontalAlignment.Right;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardar.Location = new Point(884, 462);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            btnGuardar.BackColor = Color.FromArgb(28, 100, 175);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelar.Location = new Point(774, 462);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            // 
            // cbClientes
            // 
            cbClientes.FormattingEnabled = true;
            cbClientes.Location = new Point(30, 50);
            cbClientes.Name = "cbClientes";
            cbClientes.Size = new Size(410, 23);
            cbClientes.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 30);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(123, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente de la solicitud:";
            lblCliente.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // dgvTipos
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
            dgvTipos.AllowUserToAddRows = false;
            dgvTipos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipos.BackgroundColor = Color.White;
            dgvTipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTipos.Columns.AddRange(new DataGridViewColumn[] { IdTipoEquipamiento, Nombre, Descripcion });
            dgvTipos.Location = new Point(30, 50);
            dgvTipos.MultiSelect = false;
            dgvTipos.Name = "dgvTipos";
            dgvTipos.ReadOnly = true;
            dgvTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipos.Size = new Size(414, 110);
            dgvTipos.TabIndex = 1;
            dgvTipos.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvTipos.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvTipos.DefaultCellStyle = estiloFilas1;
            dgvTipos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTipos.ColumnHeadersHeight = 32;
            dgvTipos.EnableHeadersVisualStyles = false;
            dgvTipos.BorderStyle = BorderStyle.None;
            dgvTipos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTipos.GridColor = Color.FromArgb(225, 229, 236);
            dgvTipos.RowHeadersVisible = false;
            dgvTipos.AllowUserToResizeRows = false;
            dgvTipos.RowTemplate.Height = 28;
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
            nudCantidadEquipo.Location = new Point(30, 176);
            nudCantidadEquipo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidadEquipo.Name = "nudCantidadEquipo";
            nudCantidadEquipo.Size = new Size(100, 23);
            nudCantidadEquipo.TabIndex = 2;
            nudCantidadEquipo.TextAlign = HorizontalAlignment.Right;
            nudCantidadEquipo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Location = new Point(144, 171);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(100, 32);
            btnAgregarDetalle.TabIndex = 3;
            btnAgregarDetalle.Text = "&Agregar";
            btnAgregarDetalle.UseVisualStyleBackColor = false;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            btnAgregarDetalle.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarDetalle.ForeColor = Color.White;
            btnAgregarDetalle.FlatStyle = FlatStyle.Flat;
            btnAgregarDetalle.FlatAppearance.BorderSize = 0;
            btnAgregarDetalle.Cursor = Cursors.Hand;
            // 
            // dgvDetalles
            // 
            estiloEncabezado2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloEncabezado2.BackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estiloEncabezado2.ForeColor = Color.White;
            estiloEncabezado2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado2.SelectionForeColor = Color.White;
            estiloEncabezado2.WrapMode = DataGridViewTriState.True;
            estiloFilas2.BackColor = Color.White;
            estiloFilas2.ForeColor = Color.FromArgb(40, 50, 70);
            estiloFilas2.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloFilas2.SelectionForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas2.BackColor = Color.FromArgb(247, 249, 252);
            estiloAlternas2.ForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas2.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloAlternas2.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalles.Location = new Point(30, 238);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.Size = new Size(414, 98);
            dgvDetalles.TabIndex = 5;
            dgvDetalles.AlternatingRowsDefaultCellStyle = estiloAlternas2;
            dgvDetalles.ColumnHeadersDefaultCellStyle = estiloEncabezado2;
            dgvDetalles.DefaultCellStyle = estiloFilas2;
            dgvDetalles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDetalles.ColumnHeadersHeight = 32;
            dgvDetalles.EnableHeadersVisualStyles = false;
            dgvDetalles.BorderStyle = BorderStyle.None;
            dgvDetalles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalles.GridColor = Color.FromArgb(225, 229, 236);
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.AllowUserToResizeRows = false;
            dgvDetalles.RowTemplate.Height = 28;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.MultiSelect = false;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 4;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(219, 25);
            lblTitulo.Text = "Registrar solicitud";
            lblTitulo.TabIndex = 0;
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(255, 255, 255);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(470, 366);
            pnlDatos.Location = new Point(24, 80);
            pnlDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDatos.TabIndex = 0;
            pnlDatos.Controls.Add(txtUbicacion);
            pnlDatos.Controls.Add(lblUbicacion);
            pnlDatos.Controls.Add(dtpHoraFin);
            pnlDatos.Controls.Add(lblHoraFinalizacion);
            pnlDatos.Controls.Add(dtpHoraInicio);
            pnlDatos.Controls.Add(lblHoraInicio);
            pnlDatos.Controls.Add(dtpFechaFin);
            pnlDatos.Controls.Add(lblFechaFin);
            pnlDatos.Controls.Add(dtpFechaInicio);
            pnlDatos.Controls.Add(lblFechaInicio);
            pnlDatos.Controls.Add(nudAsistentes);
            pnlDatos.Controls.Add(lblCantidadAsistentes);
            pnlDatos.Controls.Add(cbTipoEvento);
            pnlDatos.Controls.Add(lblTipoEvento);
            pnlDatos.Controls.Add(cbClientes);
            pnlDatos.Controls.Add(lblCliente);
            // 
            // pnlEquipos
            // 
            pnlEquipos.BackColor = Color.FromArgb(255, 255, 255);
            pnlEquipos.Name = "pnlEquipos";
            pnlEquipos.Size = new Size(474, 366);
            pnlEquipos.Location = new Point(510, 80);
            pnlEquipos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlEquipos.TabIndex = 1;
            pnlEquipos.Controls.Add(dgvDetalles);
            pnlEquipos.Controls.Add(lblDetalles);
            pnlEquipos.Controls.Add(btnAgregarDetalle);
            pnlEquipos.Controls.Add(nudCantidadEquipo);
            pnlEquipos.Controls.Add(dgvTipos);
            pnlEquipos.Controls.Add(lblTipos);
            // 
            // lblTipos
            // 
            lblTipos.AutoSize = true;
            lblTipos.Name = "lblTipos";
            lblTipos.Text = "Tipos de equipamiento:";
            lblTipos.Size = new Size(140, 15);
            lblTipos.Location = new Point(30, 30);
            lblTipos.ForeColor = Color.FromArgb(70, 80, 98);
            lblTipos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipos.TabIndex = 0;
            // 
            // lblDetalles
            // 
            lblDetalles.AutoSize = true;
            lblDetalles.Name = "lblDetalles";
            lblDetalles.Text = "Equipamiento solicitado:";
            lblDetalles.Size = new Size(153, 15);
            lblDetalles.Location = new Point(30, 218);
            lblDetalles.ForeColor = Color.FromArgb(70, 80, 98);
            lblDetalles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetalles.TabIndex = 4;
            // 
            // FrmRegistroSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(pnlEquipos);
            Controls.Add(pnlDatos);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroSolicitudes";
            Text = "Registrar solicitud";
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEquipo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlDatos.ResumeLayout(false);
            pnlEquipos.ResumeLayout(false);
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
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlDatos;
        private Panel pnlEquipos;
        private Label lblTipos;
        private Label lblDetalles;
    }
}