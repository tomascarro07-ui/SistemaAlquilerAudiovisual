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
            btnGenerarContratacion = new Button();
            btnCancelarSolicitud = new Button();
            btnVolver = new Button();
            btnAgregarUsuario = new Button();
            btnEditarDatos = new Button();
            btnAceptarSolicitud = new Button();
            btnRechazarSolicitud = new Button();
            dgvContrataciones = new DataGridView();
            IdContratacion = new DataGridViewTextBoxColumn();
            IdSolicitud = new DataGridViewTextBoxColumn();
            Fecha = new DataGridViewTextBoxColumn();
            FechaInicioAlquiler = new DataGridViewTextBoxColumn();
            FechaFinAlquiler = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            SuspendLayout();
            // 
            // btnGenerarContratacion
            // 
            btnGenerarContratacion.Location = new Point(654, 451);
            btnGenerarContratacion.Name = "btnGenerarContratacion";
            btnGenerarContratacion.Size = new Size(134, 23);
            btnGenerarContratacion.TabIndex = 22;
            btnGenerarContratacion.Text = "&Generar contratacion";
            btnGenerarContratacion.UseVisualStyleBackColor = true;
            // 
            // btnCancelarSolicitud
            // 
            btnCancelarSolicitud.Location = new Point(450, 395);
            btnCancelarSolicitud.Name = "btnCancelarSolicitud";
            btnCancelarSolicitud.Size = new Size(111, 23);
            btnCancelarSolicitud.TabIndex = 21;
            btnCancelarSolicitud.Text = "&Cancelar solicitud";
            btnCancelarSolicitud.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(12, 451);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Location = new Point(173, 395);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(115, 23);
            btnAgregarUsuario.TabIndex = 19;
            btnAgregarUsuario.Text = "&Agregar solicitud";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Location = new Point(12, 395);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(155, 23);
            btnEditarDatos.TabIndex = 18;
            btnEditarDatos.Text = "&Editar datos de solicitud";
            btnEditarDatos.UseVisualStyleBackColor = true;
            // 
            // btnAceptarSolicitud
            // 
            btnAceptarSolicitud.Location = new Point(567, 395);
            btnAceptarSolicitud.Name = "btnAceptarSolicitud";
            btnAceptarSolicitud.Size = new Size(105, 23);
            btnAceptarSolicitud.TabIndex = 17;
            btnAceptarSolicitud.Text = "&Aceptar solicitud";
            btnAceptarSolicitud.UseVisualStyleBackColor = true;
            // 
            // btnRechazarSolicitud
            // 
            btnRechazarSolicitud.Location = new Point(678, 395);
            btnRechazarSolicitud.Name = "btnRechazarSolicitud";
            btnRechazarSolicitud.Size = new Size(110, 23);
            btnRechazarSolicitud.TabIndex = 16;
            btnRechazarSolicitud.Text = "&Rechazar solicitud";
            btnRechazarSolicitud.UseVisualStyleBackColor = true;
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.AllowUserToAddRows = false;
            dgvContrataciones.BackgroundColor = SystemColors.Window;
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContrataciones.Columns.AddRange(new DataGridViewColumn[] { IdContratacion, IdSolicitud, Fecha, FechaInicioAlquiler, FechaFinAlquiler, Estado });
            dgvContrataciones.Location = new Point(12, 12);
            dgvContrataciones.MultiSelect = false;
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.Size = new Size(776, 377);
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
            // FrmListadoContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 493);
            Controls.Add(btnGenerarContratacion);
            Controls.Add(btnCancelarSolicitud);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnAceptarSolicitud);
            Controls.Add(btnRechazarSolicitud);
            Controls.Add(dgvContrataciones);
            Name = "FrmListadoContrataciones";
            Text = "FrmListadoContrataciones";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnGenerarContratacion;
        private Button btnCancelarSolicitud;
        private Button btnVolver;
        private Button btnAgregarUsuario;
        private Button btnEditarDatos;
        private Button btnAceptarSolicitud;
        private Button btnRechazarSolicitud;
        private DataGridView dgvContrataciones;
        private DataGridViewTextBoxColumn IdContratacion;
        private DataGridViewTextBoxColumn IdSolicitud;
        private DataGridViewTextBoxColumn Fecha;
        private DataGridViewTextBoxColumn FechaInicioAlquiler;
        private DataGridViewTextBoxColumn FechaFinAlquiler;
        private DataGridViewTextBoxColumn Estado;
    }
}