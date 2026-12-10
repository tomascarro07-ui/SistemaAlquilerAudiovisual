namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmActualizarEquipamientos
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
            btnCancelar = new Button();
            btnGuardar = new Button();
            nudStock = new NumericUpDown();
            lblStock = new Label();
            lblDeposito = new Label();
            cbDeposito = new ComboBox();
            txtModelo = new TextBox();
            lblModelo = new Label();
            txtMarca = new TextBox();
            lblMarca = new Label();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlTarjeta = new Panel();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.Location = new Point(460, 148);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(28, 100, 175);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(570, 148);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // nudStock
            // 
            nudStock.Location = new Point(360, 107);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(310, 23);
            nudStock.TabIndex = 7;
            nudStock.TextAlign = HorizontalAlignment.Right;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.ForeColor = Color.FromArgb(70, 80, 98);
            lblStock.Location = new Point(360, 87);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(39, 15);
            lblStock.TabIndex = 6;
            lblStock.Text = "Stock:";
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.ForeColor = Color.FromArgb(70, 80, 98);
            lblDeposito.Location = new Point(30, 87);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(57, 15);
            lblDeposito.TabIndex = 4;
            lblDeposito.Text = "Deposito:";
            // 
            // cbDeposito
            // 
            cbDeposito.FormattingEnabled = true;
            cbDeposito.Location = new Point(30, 107);
            cbDeposito.Name = "cbDeposito";
            cbDeposito.Size = new Size(310, 23);
            cbDeposito.TabIndex = 5;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(360, 50);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(310, 23);
            txtModelo.TabIndex = 3;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.ForeColor = Color.FromArgb(70, 80, 98);
            lblModelo.Location = new Point(360, 30);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 2;
            lblModelo.Text = "Modelo:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(30, 50);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(310, 23);
            txtMarca.TabIndex = 1;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.ForeColor = Color.FromArgb(70, 80, 98);
            lblMarca.Location = new Point(30, 30);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca:";
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(218, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Editar datos del equipo";
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.Anchor = AnchorStyles.None;
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Controls.Add(btnCancelar);
            pnlTarjeta.Controls.Add(btnGuardar);
            pnlTarjeta.Controls.Add(nudStock);
            pnlTarjeta.Controls.Add(lblStock);
            pnlTarjeta.Controls.Add(cbDeposito);
            pnlTarjeta.Controls.Add(lblDeposito);
            pnlTarjeta.Controls.Add(txtModelo);
            pnlTarjeta.Controls.Add(lblModelo);
            pnlTarjeta.Controls.Add(txtMarca);
            pnlTarjeta.Controls.Add(lblMarca);
            pnlTarjeta.Location = new Point(154, 80);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(700, 210);
            pnlTarjeta.TabIndex = 0;
            // 
            // FrmActualizarEquipamientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmActualizarEquipamientos";
            Text = "Editar datos del equipo";
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlTarjeta.ResumeLayout(false);
            pnlTarjeta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnCancelar;
        private Button btnGuardar;
        private NumericUpDown nudStock;
        private Label lblStock;
        private Label lblDeposito;
        private ComboBox cbDeposito;
        private TextBox txtModelo;
        private Label lblModelo;
        private TextBox txtMarca;
        private Label lblMarca;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}