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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnVolver = new Button();
            btnAgregarTipoEquipamiento = new Button();
            dgvTipoEquipamiento = new DataGridView();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTipoEquipamiento).BeginInit();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnAgregarTipoEquipamiento
            // 
            btnAgregarTipoEquipamiento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarTipoEquipamiento.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarTipoEquipamiento.Cursor = Cursors.Hand;
            btnAgregarTipoEquipamiento.FlatAppearance.BorderSize = 0;
            btnAgregarTipoEquipamiento.FlatStyle = FlatStyle.Flat;
            btnAgregarTipoEquipamiento.ForeColor = Color.White;
            btnAgregarTipoEquipamiento.Location = new Point(134, 566);
            btnAgregarTipoEquipamiento.Name = "btnAgregarTipoEquipamiento";
            btnAgregarTipoEquipamiento.Size = new Size(213, 32);
            btnAgregarTipoEquipamiento.TabIndex = 2;
            btnAgregarTipoEquipamiento.Text = "&Agregar tipo de equipamiento";
            btnAgregarTipoEquipamiento.UseVisualStyleBackColor = false;
            btnAgregarTipoEquipamiento.Click += btnAgregarTipoEquipamiento_Click;
            // 
            // dgvTipoEquipamiento
            // 
            dgvTipoEquipamiento.AllowUserToAddRows = false;
            dgvTipoEquipamiento.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 249, 252);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvTipoEquipamiento.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTipoEquipamiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTipoEquipamiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipoEquipamiento.BackgroundColor = Color.White;
            dgvTipoEquipamiento.BorderStyle = BorderStyle.None;
            dgvTipoEquipamiento.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTipoEquipamiento.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTipoEquipamiento.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTipoEquipamiento.ColumnHeadersHeight = 32;
            dgvTipoEquipamiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTipoEquipamiento.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTipoEquipamiento.EnableHeadersVisualStyles = false;
            dgvTipoEquipamiento.GridColor = Color.FromArgb(225, 229, 236);
            dgvTipoEquipamiento.Location = new Point(24, 104);
            dgvTipoEquipamiento.MultiSelect = false;
            dgvTipoEquipamiento.Name = "dgvTipoEquipamiento";
            dgvTipoEquipamiento.ReadOnly = true;
            dgvTipoEquipamiento.RowHeadersVisible = false;
            dgvTipoEquipamiento.RowTemplate.Height = 28;
            dgvTipoEquipamiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipoEquipamiento.Size = new Size(960, 450);
            dgvTipoEquipamiento.TabIndex = 0;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(216, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Tipos de equipamiento";
            // 
            // FrmListadoTipoEquipamientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnAgregarTipoEquipamiento);
            Controls.Add(btnVolver);
            Controls.Add(dgvTipoEquipamiento);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoTipoEquipamientos";
            Text = "Tipos de equipamiento";
            ((System.ComponentModel.ISupportInitialize)dgvTipoEquipamiento).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private Button btnAgregarTipoEquipamiento;
        private DataGridView dgvTipoEquipamiento;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}