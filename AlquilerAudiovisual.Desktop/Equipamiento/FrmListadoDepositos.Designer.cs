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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnVolver = new Button();
            btnAgregarDeposito = new Button();
            dgvDepositos = new DataGridView();
            IdDeposito = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Direccion = new DataGridViewTextBoxColumn();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).BeginInit();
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
            // btnAgregarDeposito
            // 
            btnAgregarDeposito.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarDeposito.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarDeposito.Cursor = Cursors.Hand;
            btnAgregarDeposito.FlatAppearance.BorderSize = 0;
            btnAgregarDeposito.FlatStyle = FlatStyle.Flat;
            btnAgregarDeposito.ForeColor = Color.White;
            btnAgregarDeposito.Location = new Point(134, 566);
            btnAgregarDeposito.Name = "btnAgregarDeposito";
            btnAgregarDeposito.Size = new Size(136, 32);
            btnAgregarDeposito.TabIndex = 2;
            btnAgregarDeposito.Text = "&Agregar deposito";
            btnAgregarDeposito.UseVisualStyleBackColor = false;
            btnAgregarDeposito.Click += btnAgregarDeposito_Click;
            // 
            // dgvDepositos
            // 
            dgvDepositos.AllowUserToAddRows = false;
            dgvDepositos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 249, 252);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvDepositos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDepositos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDepositos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepositos.BackgroundColor = Color.White;
            dgvDepositos.BorderStyle = BorderStyle.None;
            dgvDepositos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDepositos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDepositos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDepositos.ColumnHeadersHeight = 32;
            dgvDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDepositos.Columns.AddRange(new DataGridViewColumn[] { IdDeposito, Nombre, Direccion });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDepositos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDepositos.EnableHeadersVisualStyles = false;
            dgvDepositos.GridColor = Color.FromArgb(225, 229, 236);
            dgvDepositos.Location = new Point(24, 104);
            dgvDepositos.MultiSelect = false;
            dgvDepositos.Name = "dgvDepositos";
            dgvDepositos.ReadOnly = true;
            dgvDepositos.RowHeadersVisible = false;
            dgvDepositos.RowTemplate.Height = 28;
            dgvDepositos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepositos.Size = new Size(960, 450);
            dgvDepositos.TabIndex = 0;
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
            lblTitulo.Size = new Size(100, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Depósitos";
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
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoDepositos";
            Text = "Depósitos";
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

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