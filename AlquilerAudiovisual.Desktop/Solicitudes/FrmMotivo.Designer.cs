namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    partial class FrmMotivo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(20, 15);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(46, 15);
            lblMotivo.TabIndex = 0;
            lblMotivo.Text = "Motivo:";
            lblMotivo.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(20, 35);
            txtMotivo.MaxLength = 200;
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(340, 80);
            txtMotivo.TabIndex = 1;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(165, 128);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(95, 30);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "&Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            btnAceptar.BackColor = Color.FromArgb(28, 100, 175);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Cursor = Cursors.Hand;
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(265, 128);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(95, 30);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            // 
            // FrmMotivo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(380, 170);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMotivo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmMotivo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMotivo;
        private TextBox txtMotivo;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}