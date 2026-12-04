namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    partial class FrmRegistroPagos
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
            lblNumeroContratacion = new Label();
            lblContratacion = new Label();
            nudImporte = new NumericUpDown();
            lblImporte = new Label();
            comboBox1 = new ComboBox();
            lblMetodoPago = new Label();
            ((System.ComponentModel.ISupportInitialize)nudImporte).BeginInit();
            SuspendLayout();
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumeroContratacion.Location = new Point(87, 9);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(131, 15);
            lblNumeroContratacion.TabIndex = 3;
            lblNumeroContratacion.Text = "#NumeroContratacion";
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Location = new Point(12, 8);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(79, 15);
            lblContratacion.TabIndex = 2;
            lblContratacion.Text = "Contratación:";
            // 
            // nudImporte
            // 
            nudImporte.Location = new Point(42, 124);
            nudImporte.Maximum = new decimal(new int[] { -1486618625, 232830643, 0, 0 });
            nudImporte.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudImporte.Name = "nudImporte";
            nudImporte.Size = new Size(120, 23);
            nudImporte.TabIndex = 4;
            nudImporte.TextAlign = HorizontalAlignment.Right;
            nudImporte.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Location = new Point(42, 106);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(52, 15);
            lblImporte.TabIndex = 5;
            lblImporte.Text = "Importe:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(206, 124);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 6;
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(206, 106);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(98, 15);
            lblMetodoPago.TabIndex = 7;
            lblMetodoPago.Text = "Metodo de pago:";
            // 
            // FrmRegistroPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMetodoPago);
            Controls.Add(comboBox1);
            Controls.Add(lblImporte);
            Controls.Add(nudImporte);
            Controls.Add(lblNumeroContratacion);
            Controls.Add(lblContratacion);
            Name = "FrmRegistroPagos";
            Text = "FrmRegistroPagos";
            ((System.ComponentModel.ISupportInitialize)nudImporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumeroContratacion;
        private Label lblContratacion;
        private NumericUpDown nudImporte;
        private Label lblImporte;
        private ComboBox comboBox1;
        private Label lblMetodoPago;
    }
}