namespace AlquilerAudiovisual.Desktop.Clientes
{
    partial class FrmRegistroClientes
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
            txtDocumento = new TextBox();
            lblDocumento = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtDireccion = new TextBox();
            lblDireccion = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            cbTipoCliente = new ComboBox();
            lblTipoCliente = new Label();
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
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            lblNombre.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(30, 50);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(640, 23);
            txtNombre.TabIndex = 1;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(30, 107);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(310, 23);
            txtDocumento.TabIndex = 3;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(30, 87);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(73, 15);
            lblDocumento.TabIndex = 2;
            lblDocumento.Text = "Documento:";
            lblDocumento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(30, 164);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(310, 23);
            txtTelefono.TabIndex = 7;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(30, 144);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 6;
            lblTelefono.Text = "Telefono:";
            lblTelefono.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(360, 164);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(310, 23);
            txtCorreo.TabIndex = 9;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(360, 144);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(46, 15);
            lblCorreo.TabIndex = 8;
            lblCorreo.Text = "Correo:";
            lblCorreo.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(30, 221);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(640, 23);
            txtDireccion.TabIndex = 11;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(30, 201);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(60, 15);
            lblDireccion.TabIndex = 10;
            lblDireccion.Text = "Direccion:";
            lblDireccion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(570, 262);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            btnGuardar.BackColor = Color.FromArgb(28, 100, 175);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(460, 262);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            // 
            // cbTipoCliente
            // 
            cbTipoCliente.FormattingEnabled = true;
            cbTipoCliente.Location = new Point(360, 107);
            cbTipoCliente.Name = "cbTipoCliente";
            cbTipoCliente.Size = new Size(310, 23);
            cbTipoCliente.TabIndex = 5;
            cbTipoCliente.SelectedIndexChanged += cbTipoCliente_SelectedIndexChanged;
            // 
            // lblTipoCliente
            // 
            lblTipoCliente.AutoSize = true;
            lblTipoCliente.Location = new Point(360, 87);
            lblTipoCliente.Name = "lblTipoCliente";
            lblTipoCliente.Size = new Size(90, 15);
            lblTipoCliente.TabIndex = 4;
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
            lblTitulo.Size = new Size(197, 25);
            lblTitulo.Text = "Registrar cliente";
            lblTitulo.TabIndex = 0;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(700, 324);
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
            pnlTarjeta.Controls.Add(txtDocumento);
            pnlTarjeta.Controls.Add(lblDocumento);
            pnlTarjeta.Controls.Add(txtNombre);
            pnlTarjeta.Controls.Add(lblNombre);
            // 
            // FrmRegistroClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroClientes";
            Text = "Registrar cliente";
            pnlEncabezado.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private TextBox txtDocumento;
        private Label lblDocumento;
        private TextBox txtTelefono;
        private Label lblTelefono;
        private TextBox txtCorreo;
        private Label lblCorreo;
        private TextBox txtDireccion;
        private Label lblDireccion;
        private Button btnGuardar;
        private Button btnCancelar;
        private ComboBox cbTipoCliente;
        private Label lblTipoCliente;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}