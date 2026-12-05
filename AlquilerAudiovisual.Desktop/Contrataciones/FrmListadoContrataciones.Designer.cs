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
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(12, 483);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnCompletarPreparacion
            // 
            btnCompletarPreparacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCompletarPreparacion.Location = new Point(424, 447);
            btnCompletarPreparacion.Name = "btnCompletarPreparacion";
            btnCompletarPreparacion.Size = new Size(141, 23);
            btnCompletarPreparacion.TabIndex = 19;
            btnCompletarPreparacion.Text = "&Completar preparación";
            btnCompletarPreparacion.UseVisualStyleBackColor = true;
            btnCompletarPreparacion.Click += btnCompletarPreparacion_Click;
            // 
            // btnIniciarPreparacion
            // 
            btnIniciarPreparacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIniciarPreparacion.Location = new Point(12, 447);
            btnIniciarPreparacion.Name = "btnIniciarPreparacion";
            btnIniciarPreparacion.Size = new Size(118, 23);
            btnIniciarPreparacion.TabIndex = 18;
            btnIniciarPreparacion.Text = "&Iniciar preparación";
            btnIniciarPreparacion.UseVisualStyleBackColor = true;
            btnIniciarPreparacion.Click += btnIniciarPreparacion_Click;
            // 
            // btnEntregar
            // 
            btnEntregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEntregar.Location = new Point(571, 447);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(77, 23);
            btnEntregar.TabIndex = 17;
            btnEntregar.Text = "&Entregar";
            btnEntregar.UseVisualStyleBackColor = true;
            btnEntregar.Click += btnEntregar_Click;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegistrarDevolucion.Location = new Point(654, 447);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(134, 23);
            btnRegistrarDevolucion.TabIndex = 16;
            btnRegistrarDevolucion.Text = "&Registrar devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = true;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.AllowUserToAddRows = false;
            dgvContrataciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvContrataciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContrataciones.BackgroundColor = SystemColors.Window;
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContrataciones.Columns.AddRange(new DataGridViewColumn[] { IdContratacion, IdSolicitud, Fecha, FechaInicioAlquiler, FechaFinAlquiler, Estado });
            dgvContrataciones.Location = new Point(12, 59);
            dgvContrataciones.MultiSelect = false;
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.Size = new Size(776, 382);
            dgvContrataciones.TabIndex = 15;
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
            btnAsignarEquipos.Location = new Point(136, 447);
            btnAsignarEquipos.Name = "btnAsignarEquipos";
            btnAsignarEquipos.Size = new Size(103, 23);
            btnAsignarEquipos.TabIndex = 21;
            btnAsignarEquipos.Text = "&Asignar equipos";
            btnAsignarEquipos.UseVisualStyleBackColor = true;
            btnAsignarEquipos.Click += btnAsignarEquipos_Click;
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(618, 12);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(170, 23);
            cbVerTipos.TabIndex = 22;
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(586, 15);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 23;
            lblVerSeparado.Text = "Ver:";
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Location = new Point(245, 447);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(94, 23);
            btnRegistrarPago.TabIndex = 24;
            btnRegistrarPago.Text = "&Registrar pago";
            btnRegistrarPago.UseVisualStyleBackColor = true;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // FrmListadoContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 525);
            Controls.Add(btnRegistrarPago);
            Controls.Add(lblVerSeparado);
            Controls.Add(cbVerTipos);
            Controls.Add(btnAsignarEquipos);
            Controls.Add(btnVolver);
            Controls.Add(btnCompletarPreparacion);
            Controls.Add(btnIniciarPreparacion);
            Controls.Add(btnEntregar);
            Controls.Add(btnRegistrarDevolucion);
            Controls.Add(dgvContrataciones);
            Name = "FrmListadoContrataciones";
            Text = "FrmListadoContrataciones";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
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
    }
}