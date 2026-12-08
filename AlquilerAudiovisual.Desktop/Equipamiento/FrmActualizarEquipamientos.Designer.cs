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
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.None;
            btnCancelar.Location = new Point(410, 401);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(117, 23);
            btnCancelar.TabIndex = 47;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.None;
            btnGuardar.Location = new Point(546, 401);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(117, 23);
            btnGuardar.TabIndex = 46;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // nudStock
            // 
            nudStock.Location = new Point(288, 238);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(121, 23);
            nudStock.TabIndex = 61;
            nudStock.TextAlign = HorizontalAlignment.Right;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(288, 219);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(39, 15);
            lblStock.TabIndex = 60;
            lblStock.Text = "Stock:";
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Location = new Point(140, 152);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(57, 15);
            lblDeposito.TabIndex = 59;
            lblDeposito.Text = "Deposito:";
            // 
            // cbDeposito
            // 
            cbDeposito.FormattingEnabled = true;
            cbDeposito.Location = new Point(140, 170);
            cbDeposito.Name = "cbDeposito";
            cbDeposito.Size = new Size(410, 23);
            cbDeposito.TabIndex = 58;
            // 
            // txtModelo
            // 
            txtModelo.Anchor = AnchorStyles.None;
            txtModelo.Location = new Point(140, 105);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(410, 23);
            txtModelo.TabIndex = 51;
            // 
            // lblModelo
            // 
            lblModelo.Anchor = AnchorStyles.None;
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(140, 87);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 50;
            lblModelo.Text = "Modelo:";
            // 
            // txtMarca
            // 
            txtMarca.Anchor = AnchorStyles.None;
            txtMarca.Location = new Point(140, 45);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(410, 23);
            txtMarca.TabIndex = 49;
            // 
            // lblMarca
            // 
            lblMarca.Anchor = AnchorStyles.None;
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(140, 27);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 48;
            lblMarca.Text = "Marca:";
            // 
            // FrmActualizarEquipamientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(nudStock);
            Controls.Add(lblStock);
            Controls.Add(lblDeposito);
            Controls.Add(cbDeposito);
            Controls.Add(txtModelo);
            Controls.Add(lblModelo);
            Controls.Add(txtMarca);
            Controls.Add(lblMarca);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Name = "FrmActualizarEquipamientos";
            Text = "FrmActualizarEquipamientos";
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
    }
}