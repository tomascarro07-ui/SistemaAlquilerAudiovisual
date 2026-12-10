namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmListadoDepositos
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
            btnAgregarDeposito = new Button();
            dgvDepositos = new DataGridView();
            IdDeposito = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Direccion = new DataGridViewTextBoxColumn();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).BeginInit();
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
            // btnAgregarDeposito
            // 
            btnAgregarDeposito.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarDeposito.Location = new Point(134, 566);
            btnAgregarDeposito.Name = "btnAgregarDeposito";
            btnAgregarDeposito.Size = new Size(136, 32);
            btnAgregarDeposito.TabIndex = 4;
            btnAgregarDeposito.Text = "&Agregar deposito";
            btnAgregarDeposito.UseVisualStyleBackColor = false;
            btnAgregarDeposito.Click += btnAgregarDeposito_Click;
            btnAgregarDeposito.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarDeposito.ForeColor = Color.White;
            btnAgregarDeposito.FlatStyle = FlatStyle.Flat;
            btnAgregarDeposito.FlatAppearance.BorderSize = 0;
            btnAgregarDeposito.Cursor = Cursors.Hand;
            // 
            // dgvDepositos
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
            dgvDepositos.AllowUserToAddRows = false;
            dgvDepositos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDepositos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepositos.BackgroundColor = Color.White;
            dgvDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDepositos.Columns.AddRange(new DataGridViewColumn[] { IdDeposito, Nombre, Direccion });
            dgvDepositos.Location = new Point(24, 104);
            dgvDepositos.MultiSelect = false;
            dgvDepositos.Name = "dgvDepositos";
            dgvDepositos.ReadOnly = true;
            dgvDepositos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepositos.Size = new Size(960, 450);
            dgvDepositos.TabIndex = 2;
            dgvDepositos.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvDepositos.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvDepositos.DefaultCellStyle = estiloFilas1;
            dgvDepositos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDepositos.ColumnHeadersHeight = 32;
            dgvDepositos.EnableHeadersVisualStyles = false;
            dgvDepositos.BorderStyle = BorderStyle.None;
            dgvDepositos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDepositos.GridColor = Color.FromArgb(225, 229, 236);
            dgvDepositos.RowHeadersVisible = false;
            dgvDepositos.AllowUserToResizeRows = false;
            dgvDepositos.RowTemplate.Height = 28;
            // 
            // IdDeposito
            // 
            IdDeposito.DataPropertyName = "IdDeposito";
            IdDeposito.HeaderText = "Deposito";
            IdDeposito.Name = "IdDeposito";
            IdDeposito.ReadOnly = true;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Direccion
            // 
            Direccion.DataPropertyName = "Direccion";
            Direccion.HeaderText = "Direccion";
            Direccion.Name = "Direccion";
            Direccion.ReadOnly = true;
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
            lblTitulo.Size = new Size(109, 25);
            lblTitulo.Text = "Depósitos";
            lblTitulo.TabIndex = 0;
            // 
            // FrmListadoDepositos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnAgregarDeposito);
            Controls.Add(btnVolver);
            Controls.Add(dgvDepositos);
            Controls.Add(cbVerTipos);
            Controls.Add(lblVerSeparado);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoDepositos";
            Text = "Depósitos";
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).EndInit();
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
        private Button btnVolver;
        private Button btnAgregarDeposito;
        private DataGridView dgvDepositos;
        private DataGridViewTextBoxColumn IdDeposito;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Direccion;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}