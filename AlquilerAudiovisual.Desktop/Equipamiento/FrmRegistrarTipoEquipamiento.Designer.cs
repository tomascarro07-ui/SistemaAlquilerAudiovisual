namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmRegistrarTipoEquipamiento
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
            txtDescripcion = new TextBox();
            lblDireccion = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlTarjeta = new Panel();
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
            btnCancelar.Location = new Point(280, 148);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "&Cancelar";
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
            btnGuardar.Location = new Point(390, 148);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(30, 107);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(460, 23);
            txtDescripcion.TabIndex = 3;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.ForeColor = Color.FromArgb(70, 80, 98);
            lblDireccion.Location = new Point(30, 87);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(72, 15);
            lblDireccion.TabIndex = 2;
            lblDireccion.Text = "Descripción:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(30, 50);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(460, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.ForeColor = Color.FromArgb(70, 80, 98);
            lblNombre.Location = new Point(30, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(190, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del tipo de equipamiento:";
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
            lblTitulo.Size = new Size(289, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar tipo de equipamiento";
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.Anchor = AnchorStyles.None;
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Controls.Add(btnCancelar);
            pnlTarjeta.Controls.Add(btnGuardar);
            pnlTarjeta.Controls.Add(txtDescripcion);
            pnlTarjeta.Controls.Add(lblDireccion);
            pnlTarjeta.Controls.Add(txtNombre);
            pnlTarjeta.Controls.Add(lblNombre);
            pnlTarjeta.Location = new Point(244, 80);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(520, 210);
            pnlTarjeta.TabIndex = 0;
            // 
            // FrmRegistrarTipoEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistrarTipoEquipamiento";
            Text = "Registrar tipo de equipamiento";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlTarjeta.ResumeLayout(false);
            pnlTarjeta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCancelar;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private Label lblDireccion;
        private TextBox txtNombre;
        private Label lblNombre;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}