namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmCambioEstadoEquipo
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
            dgvEquipos = new DataGridView();
            IdEquipo = new DataGridViewTextBoxColumn();
            TipoEquipamiento = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            cbEstado = new ComboBox();
            lblNuevoEstado = new Label();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            btnCambiarEstado = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = SystemColors.ButtonFace;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { IdEquipo, TipoEquipamiento, Marca, Modelo, Estado });
            dgvEquipos.Location = new Point(40, 39);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.Size = new Size(783, 226);
            dgvEquipos.TabIndex = 0;
            // 
            // IdEquipo
            // 
            IdEquipo.DataPropertyName = "IdEquipo";
            IdEquipo.HeaderText = "ID";
            IdEquipo.Name = "IdEquipo";
            // 
            // TipoEquipamiento
            // 
            TipoEquipamiento.DataPropertyName = "TipoEquipamiento";
            TipoEquipamiento.HeaderText = "Tipo";
            TipoEquipamiento.Name = "TipoEquipamiento";
            // 
            // Marca
            // 
            Marca.DataPropertyName = "Marca";
            Marca.HeaderText = "Marca";
            Marca.Name = "Marca";
            // 
            // Modelo
            // 
            Modelo.DataPropertyName = "Modelo";
            Modelo.HeaderText = "Modelo";
            Modelo.Name = "Modelo";
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado actual";
            Estado.Name = "Estado";
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Location = new Point(40, 308);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(158, 23);
            cbEstado.TabIndex = 1;
            // 
            // lblNuevoEstado
            // 
            lblNuevoEstado.AutoSize = true;
            lblNuevoEstado.Location = new Point(40, 290);
            lblNuevoEstado.Name = "lblNuevoEstado";
            lblNuevoEstado.Size = new Size(83, 15);
            lblNuevoEstado.TabIndex = 2;
            lblNuevoEstado.Text = "Nuevo estado:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(40, 371);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(783, 64);
            txtObservaciones.TabIndex = 3;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(40, 353);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(87, 15);
            lblObservaciones.TabIndex = 4;
            lblObservaciones.Text = "Observaciones:";
            // 
            // btnCambiarEstado
            // 
            btnCambiarEstado.Location = new Point(720, 467);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(103, 23);
            btnCambiarEstado.TabIndex = 5;
            btnCambiarEstado.Text = "&Cambiar estado";
            btnCambiarEstado.UseVisualStyleBackColor = true;
            btnCambiarEstado.Click += btnCambiarEstado_Click;
            // 
            // FrmCambioEstadoEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(863, 502);
            Controls.Add(btnCambiarEstado);
            Controls.Add(lblObservaciones);
            Controls.Add(txtObservaciones);
            Controls.Add(lblNuevoEstado);
            Controls.Add(cbEstado);
            Controls.Add(dgvEquipos);
            Name = "FrmCambioEstadoEquipo";
            Text = "FrmCambioEstadoEquipo";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEquipos;
        private DataGridViewTextBoxColumn IdEquipo;
        private DataGridViewTextBoxColumn TipoEquipamiento;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Estado;
        private ComboBox cbEstado;
        private Label lblNuevoEstado;
        private TextBox txtObservaciones;
        private Label lblObservaciones;
        private Button btnCambiarEstado;
    }
}