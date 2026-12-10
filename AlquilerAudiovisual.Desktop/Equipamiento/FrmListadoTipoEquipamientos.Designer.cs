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
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvTipoEquipamiento).BeginInit();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(24, 76);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 0;
            lblVerSeparado.Text = "Ver:";
            lblVerSeparado.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(58, 72);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(200, 23);
            cbVerTipos.TabIndex = 1;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 3;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // btnAgregarTipoEquipamiento
            // 
            btnAgregarTipoEquipamiento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarTipoEquipamiento.Location = new Point(134, 566);
            btnAgregarTipoEquipamiento.Name = "btnAgregarTipoEquipamiento";
            btnAgregarTipoEquipamiento.Size = new Size(213, 32);
            btnAgregarTipoEquipamiento.TabIndex = 4;
            btnAgregarTipoEquipamiento.Text = "&Agregar tipo de equipamiento";
            btnAgregarTipoEquipamiento.UseVisualStyleBackColor = false;
            btnAgregarTipoEquipamiento.Click += btnAgregarTipoEquipamiento_Click;
            btnAgregarTipoEquipamiento.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarTipoEquipamiento.ForeColor = Color.White;
            btnAgregarTipoEquipamiento.FlatStyle = FlatStyle.Flat;
            btnAgregarTipoEquipamiento.FlatAppearance.BorderSize = 0;
            btnAgregarTipoEquipamiento.Cursor = Cursors.Hand;
            // 
            // dgvTipoEquipamiento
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
            dgvTipoEquipamiento.AllowUserToAddRows = false;
            dgvTipoEquipamiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTipoEquipamiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipoEquipamiento.BackgroundColor = Color.White;
            dgvTipoEquipamiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTipoEquipamiento.Location = new Point(24, 104);
            dgvTipoEquipamiento.MultiSelect = false;
            dgvTipoEquipamiento.Name = "dgvTipoEquipamiento";
            dgvTipoEquipamiento.ReadOnly = true;
            dgvTipoEquipamiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipoEquipamiento.Size = new Size(960, 450);
            dgvTipoEquipamiento.TabIndex = 2;
            dgvTipoEquipamiento.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvTipoEquipamiento.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvTipoEquipamiento.DefaultCellStyle = estiloFilas1;
            dgvTipoEquipamiento.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTipoEquipamiento.ColumnHeadersHeight = 32;
            dgvTipoEquipamiento.EnableHeadersVisualStyles = false;
            dgvTipoEquipamiento.BorderStyle = BorderStyle.None;
            dgvTipoEquipamiento.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTipoEquipamiento.GridColor = Color.FromArgb(225, 229, 236);
            dgvTipoEquipamiento.RowHeadersVisible = false;
            dgvTipoEquipamiento.AllowUserToResizeRows = false;
            dgvTipoEquipamiento.RowTemplate.Height = 28;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 5;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(241, 25);
            lblTitulo.Text = "Tipos de equipamiento";
            lblTitulo.TabIndex = 0;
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
            Controls.Add(cbVerTipos);
            Controls.Add(lblVerSeparado);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoTipoEquipamientos";
            Text = "Tipos de equipamiento";
            ((System.ComponentModel.ISupportInitialize)dgvTipoEquipamiento).EndInit();
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
        private Button btnVolver;
        private Button btnAgregarTipoEquipamiento;
        private DataGridView dgvTipoEquipamiento;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}