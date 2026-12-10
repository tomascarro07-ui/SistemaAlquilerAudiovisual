namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmRegistrarDepositos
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlTarjeta = new Panel();
            pnlEncabezado.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(122, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del deposito:";
            lblNombre.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(30, 50);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(460, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(30, 87);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(128, 15);
            lblDireccion.TabIndex = 2;
            lblDireccion.Text = "Dirección del deposito:";
            lblDireccion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(30, 107);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(460, 23);
            txtDireccion.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(390, 148);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click_1;
            btnGuardar.BackColor = Color.FromArgb(28, 100, 175);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(280, 148);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 1;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(208, 25);
            lblTitulo.Text = "Registrar depósito";
            lblTitulo.TabIndex = 0;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(520, 210);
            pnlTarjeta.Location = new Point(244, 80);
            pnlTarjeta.Anchor = AnchorStyles.None;
            pnlTarjeta.TabIndex = 0;
            pnlTarjeta.Controls.Add(btnCancelar);
            pnlTarjeta.Controls.Add(btnGuardar);
            pnlTarjeta.Controls.Add(txtDireccion);
            pnlTarjeta.Controls.Add(lblDireccion);
            pnlTarjeta.Controls.Add(txtNombre);
            pnlTarjeta.Controls.Add(lblNombre);
            // 
            // FrmRegistrarDepositos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistrarDepositos";
            Text = "Registrar depósito";
            pnlEncabezado.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Button btnGuardar;
        private Button btnCancelar;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}