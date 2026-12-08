namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    partial class FrmPreparacionEquipamiento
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
            lblContratacion = new Label();
            lblNumeroContratacion = new Label();
            lblNumeroPreparacion = new Label();
            lblPreparacion = new Label();
            lblEquiposContratados = new Label();
            lblEquiposDisponibles = new Label();
            dgvContratados = new DataGridView();
            dgvDisponibles = new DataGridView();
            IdEquipo = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            TipoEquipamiento = new DataGridViewTextBoxColumn();
            Deposito = new DataGridViewTextBoxColumn();
            labelEquiposAsignados = new Label();
            dgvAsignados = new DataGridView();
            btnVolver = new Button();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            btnAsignar = new Button();
            btnSustituir = new Button();
            txtMotivo = new TextBox();
            lblMotivo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvContratados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Location = new Point(23, 18);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(79, 15);
            lblContratacion.TabIndex = 0;
            lblContratacion.Text = "Contratación:";
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumeroContratacion.Location = new Point(98, 19);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(131, 15);
            lblNumeroContratacion.TabIndex = 1;
            lblNumeroContratacion.Text = "#NumeroContratacion";
            lblNumeroContratacion.Click += lblNumeroContratacion_Click;
            // 
            // lblNumeroPreparacion
            // 
            lblNumeroPreparacion.AutoSize = true;
            lblNumeroPreparacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumeroPreparacion.Location = new Point(451, 19);
            lblNumeroPreparacion.Name = "lblNumeroPreparacion";
            lblNumeroPreparacion.Size = new Size(126, 15);
            lblNumeroPreparacion.TabIndex = 3;
            lblNumeroPreparacion.Text = "#NumeroPreparacion";
            // 
            // lblPreparacion
            // 
            lblPreparacion.AutoSize = true;
            lblPreparacion.Location = new Point(382, 18);
            lblPreparacion.Name = "lblPreparacion";
            lblPreparacion.Size = new Size(73, 15);
            lblPreparacion.TabIndex = 2;
            lblPreparacion.Text = "Preparación:";
            // 
            // lblEquiposContratados
            // 
            lblEquiposContratados.AutoSize = true;
            lblEquiposContratados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEquiposContratados.Location = new Point(23, 49);
            lblEquiposContratados.Name = "lblEquiposContratados";
            lblEquiposContratados.Size = new Size(118, 15);
            lblEquiposContratados.TabIndex = 4;
            lblEquiposContratados.Text = "Equipos contratados";
            // 
            // lblEquiposDisponibles
            // 
            lblEquiposDisponibles.AutoSize = true;
            lblEquiposDisponibles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEquiposDisponibles.Location = new Point(382, 49);
            lblEquiposDisponibles.Name = "lblEquiposDisponibles";
            lblEquiposDisponibles.Size = new Size(113, 15);
            lblEquiposDisponibles.TabIndex = 5;
            lblEquiposDisponibles.Text = "Equipos disponibles";
            // 
            // dgvContratados
            // 
            dgvContratados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvContratados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContratados.BackgroundColor = SystemColors.ButtonFace;
            dgvContratados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContratados.Location = new Point(23, 67);
            dgvContratados.Name = "dgvContratados";
            dgvContratados.Size = new Size(339, 150);
            dgvContratados.TabIndex = 6;
            // 
            // dgvDisponibles
            // 
            dgvDisponibles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDisponibles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDisponibles.BackgroundColor = SystemColors.ButtonFace;
            dgvDisponibles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDisponibles.Columns.AddRange(new DataGridViewColumn[] { IdEquipo, Marca, Modelo, Descripcion, Estado, TipoEquipamiento, Deposito });
            dgvDisponibles.Location = new Point(382, 67);
            dgvDisponibles.Name = "dgvDisponibles";
            dgvDisponibles.Size = new Size(390, 150);
            dgvDisponibles.TabIndex = 7;
            dgvDisponibles.CellContentClick += dgvDisponibles_CellContentClick;
            // 
            // IdEquipo
            // 
            IdEquipo.DataPropertyName = "IdEquipo";
            IdEquipo.HeaderText = "IdEquipo";
            IdEquipo.Name = "IdEquipo";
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
            // Descripcion
            // 
            Descripcion.DataPropertyName = "Descripcion";
            Descripcion.HeaderText = "Descripcion";
            Descripcion.Name = "Descripcion";
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            // 
            // TipoEquipamiento
            // 
            TipoEquipamiento.DataPropertyName = "TipoEquipamiento";
            TipoEquipamiento.HeaderText = "Tipo de equipamiento";
            TipoEquipamiento.Name = "TipoEquipamiento";
            // 
            // Deposito
            // 
            Deposito.DataPropertyName = "Deposito";
            Deposito.HeaderText = "Deposito";
            Deposito.Name = "Deposito";
            // 
            // labelEquiposAsignados
            // 
            labelEquiposAsignados.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelEquiposAsignados.AutoSize = true;
            labelEquiposAsignados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelEquiposAsignados.Location = new Point(23, 265);
            labelEquiposAsignados.Name = "labelEquiposAsignados";
            labelEquiposAsignados.Size = new Size(212, 15);
            labelEquiposAsignados.TabIndex = 8;
            labelEquiposAsignados.Text = "Equipos asignados a esta preparación:";
            // 
            // dgvAsignados
            // 
            dgvAsignados.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAsignados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsignados.BackgroundColor = SystemColors.ButtonFace;
            dgvAsignados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsignados.Location = new Point(23, 283);
            dgvAsignados.MultiSelect = false;
            dgvAsignados.Name = "dgvAsignados";
            dgvAsignados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignados.Size = new Size(750, 106);
            dgvAsignados.TabIndex = 9;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(23, 410);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(587, 238);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(76, 23);
            nudCantidad.TabIndex = 11;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(527, 242);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 12;
            lblCantidad.Text = "Cantidad";
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(697, 238);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(75, 23);
            btnAsignar.TabIndex = 13;
            btnAsignar.Text = "&Asignar";
            btnAsignar.UseVisualStyleBackColor = true;
            btnAsignar.Click += btnAsignar_Click;
            // 
            // btnSustituir
            // 
            btnSustituir.Location = new Point(681, 410);
            btnSustituir.Name = "btnSustituir";
            btnSustituir.Size = new Size(92, 23);
            btnSustituir.TabIndex = 14;
            btnSustituir.Text = "&Sustituir";
            btnSustituir.UseVisualStyleBackColor = true;
            btnSustituir.Click += btnSustituir_Click;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(279, 410);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(396, 23);
            txtMotivo.TabIndex = 15;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(225, 414);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(48, 15);
            lblMotivo.TabIndex = 16;
            lblMotivo.Text = "Motivo:";
            // 
            // FrmPreparacionEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMotivo);
            Controls.Add(txtMotivo);
            Controls.Add(btnSustituir);
            Controls.Add(btnAsignar);
            Controls.Add(lblCantidad);
            Controls.Add(nudCantidad);
            Controls.Add(btnVolver);
            Controls.Add(dgvAsignados);
            Controls.Add(labelEquiposAsignados);
            Controls.Add(dgvDisponibles);
            Controls.Add(dgvContratados);
            Controls.Add(lblEquiposDisponibles);
            Controls.Add(lblEquiposContratados);
            Controls.Add(lblNumeroPreparacion);
            Controls.Add(lblPreparacion);
            Controls.Add(lblNumeroContratacion);
            Controls.Add(lblContratacion);
            Name = "FrmPreparacionEquipamiento";
            Text = "FrmPreparacionEquipamiento";
            Load += FrmPreparacionEquipamiento_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContratados).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignados).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContratacion;
        private Label lblNumeroContratacion;
        private Label lblNumeroPreparacion;
        private Label lblPreparacion;
        private Label lblEquiposContratados;
        private Label lblEquiposDisponibles;
        private DataGridView dgvContratados;
        private DataGridView dgvDisponibles;
        private Label labelEquiposAsignados;
        private DataGridView dgvAsignados;
        private Button btnVolver;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private Button btnAsignar;
        private DataGridViewTextBoxColumn IdEquipo;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn TipoEquipamiento;
        private DataGridViewTextBoxColumn Deposito;
        private Button btnSustituir;
        private TextBox txtMotivo;
        private Label lblMotivo;
    }
}