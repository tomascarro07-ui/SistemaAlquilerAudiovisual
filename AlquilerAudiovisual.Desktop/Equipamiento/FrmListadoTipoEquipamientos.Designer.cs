namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmListadoTipoEquipamientos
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
            lblVerSeparado = new Label();
            cbVerTipos = new ComboBox();
            btnVolver = new Button();
            btnAgregarTipoEquipamiento = new Button();
            dgvTipoEquipamiento = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTipoEquipamiento).BeginInit();
            SuspendLayout();
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(586, 10);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 46;
            lblVerSeparado.Text = "Ver:";
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(618, 7);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(170, 23);
            cbVerTipos.TabIndex = 45;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(12, 523);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 44;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnAgregarTipoEquipamiento
            // 
            btnAgregarTipoEquipamiento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarTipoEquipamiento.Location = new Point(12, 472);
            btnAgregarTipoEquipamiento.Name = "btnAgregarTipoEquipamiento";
            btnAgregarTipoEquipamiento.Size = new Size(178, 23);
            btnAgregarTipoEquipamiento.TabIndex = 43;
            btnAgregarTipoEquipamiento.Text = "&Agregar tipo de equipamiento";
            btnAgregarTipoEquipamiento.UseVisualStyleBackColor = true;
            btnAgregarTipoEquipamiento.Click += btnAgregarTipoEquipamiento_Click;
            // 
            // dgvTipoEquipamiento
            // 
            dgvTipoEquipamiento.AllowUserToAddRows = false;
            dgvTipoEquipamiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTipoEquipamiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipoEquipamiento.BackgroundColor = SystemColors.Window;
            dgvTipoEquipamiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTipoEquipamiento.Columns.AddRange(new DataGridViewColumn[] { ID, Nombre, Descripcion });
            dgvTipoEquipamiento.Location = new Point(12, 49);
            dgvTipoEquipamiento.MultiSelect = false;
            dgvTipoEquipamiento.Name = "dgvTipoEquipamiento";
            dgvTipoEquipamiento.ReadOnly = true;
            dgvTipoEquipamiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipoEquipamiento.Size = new Size(776, 417);
            dgvTipoEquipamiento.TabIndex = 42;
            // 
            // ID
            // 
            ID.DataPropertyName = "IdTipoEquipamiento";
            ID.HeaderText = "Tipo de equipamiento";
            ID.Name = "ID";
            ID.ReadOnly = true;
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
            Descripcion.HeaderText = "Direccion";
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            // 
            // FrmListadoTipoEquipamientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 559);
            Controls.Add(lblVerSeparado);
            Controls.Add(cbVerTipos);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregarTipoEquipamiento);
            Controls.Add(dgvTipoEquipamiento);
            Name = "FrmListadoTipoEquipamientos";
            Text = "FrmListadoTipoEquipamientos";
            ((System.ComponentModel.ISupportInitialize)dgvTipoEquipamiento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
        private Button btnVolver;
        private Button btnAgregarTipoEquipamiento;
        private DataGridView dgvTipoEquipamiento;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Descripcion;
    }
}