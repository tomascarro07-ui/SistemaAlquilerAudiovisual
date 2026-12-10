namespace AlquilerAudiovisual.Desktop.Clientes
{
    partial class FrmActualizarClientes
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
            txtDireccion = new TextBox();
            lblDireccion = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            cbTipoCliente = new ComboBox();
            lblTipoCliente = new Label();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlTarjeta = new Panel();
            pnlEncabezado.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(460, 205);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(570, 205);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            btnGuardar.BackColor = Color.FromArgb(28, 100, 175);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(30, 164);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(640, 23);
            txtDireccion.TabIndex = 9;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(30, 144);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(60, 15);
            lblDireccion.TabIndex = 8;
            lblDireccion.Text = "Direccion:";
            lblDireccion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(360, 107);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(310, 23);
            txtCorreo.TabIndex = 7;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(360, 87);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(46, 15);
            lblCorreo.TabIndex = 6;
            lblCorreo.Text = "Correo:";
            lblCorreo.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(30, 107);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(310, 23);
            txtTelefono.TabIndex = 5;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(30, 87);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Telefono:";
            lblTelefono.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(30, 50);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(310, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            lblNombre.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // cbTipoCliente
            // 
            cbTipoCliente.FormattingEnabled = true;
            cbTipoCliente.Location = new Point(360, 50);
            cbTipoCliente.Name = "cbTipoCliente";
            cbTipoCliente.Size = new Size(310, 23);
            cbTipoCliente.TabIndex = 3;
            // 
            // lblTipoCliente
            // 
            lblTipoCliente.AutoSize = true;
            lblTipoCliente.Location = new Point(360, 30);
            lblTipoCliente.Name = "lblTipoCliente";
            lblTipoCliente.Size = new Size(90, 15);
            lblTipoCliente.TabIndex = 2;
            lblTipoCliente.Text = "Tipo de Cliente:";
            lblTipoCliente.ForeColor = Color.FromArgb(70, 80, 98);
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
            lblTitulo.Size = new Size(274, 25);
            lblTitulo.Text = "Editar datos del cliente";
            lblTitulo.TabIndex = 0;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(700, 267);
            pnlTarjeta.Location = new Point(154, 80);
            pnlTarjeta.Anchor = AnchorStyles.None;
            pnlTarjeta.TabIndex = 0;
            pnlTarjeta.Controls.Add(btnCancelar);
            pnlTarjeta.Controls.Add(btnGuardar);
            pnlTarjeta.Controls.Add(txtDireccion);
            pnlTarjeta.Controls.Add(lblDireccion);
            pnlTarjeta.Controls.Add(txtCorreo);
            pnlTarjeta.Controls.Add(lblCorreo);
            pnlTarjeta.Controls.Add(txtTelefono);
            pnlTarjeta.Controls.Add(lblTelefono);
            pnlTarjeta.Controls.Add(cbTipoCliente);
            pnlTarjeta.Controls.Add(lblTipoCliente);
            pnlTarjeta.Controls.Add(txtNombre);
            pnlTarjeta.Controls.Add(lblNombre);
            // 
            // FrmActualizarClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmActualizarClientes";
            Text = "Editar datos del cliente";
            pnlEncabezado.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnCancelar;
        private Button btnGuardar;
        private TextBox txtDireccion;
        private Label lblDireccion;
        private TextBox txtCorreo;
        private Label lblCorreo;
        private TextBox txtTelefono;
        private Label lblTelefono;
        private TextBox txtNombre;
        private Label lblNombre;
        private ComboBox cbTipoCliente;
        private Label lblTipoCliente;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}