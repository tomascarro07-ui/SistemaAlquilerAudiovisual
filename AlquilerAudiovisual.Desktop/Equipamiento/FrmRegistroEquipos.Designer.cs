namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmRegistroEquipos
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
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblModelo = new Label();
            txtModelo = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblTipoEquipamiento = new Label();
            cbTipoEquipamiento = new ComboBox();
            cbDeposito = new ComboBox();
            lblDeposito = new Label();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblNumeroSerie = new Label();
            txtNumeroSerie = new TextBox();
            txtCodigoInterno = new TextBox();
            lblCodigoInterno = new Label();
            cbModalidad = new ComboBox();
            lblModalidad = new Label();
            lbCaracteristica = new Label();
            lblValorCaracteristica = new Label();
            txtCaracteristica = new TextBox();
            txtValorCaracteristica = new TextBox();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlTarjeta = new Panel();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(30, 30);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca:";
            lblMarca.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(30, 50);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(310, 23);
            txtMarca.TabIndex = 1;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(360, 30);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 2;
            lblModelo.Text = "Modelo:";
            lblModelo.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(360, 50);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(310, 23);
            txtModelo.TabIndex = 3;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(30, 87);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripcion:";
            lblDescripcion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(30, 107);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(640, 60);
            txtDescripcion.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(570, 356);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 32);
            btnGuardar.TabIndex = 18;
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
            btnCancelar.Location = new Point(460, 356);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.BackColor = Color.FromArgb(226, 231, 238);
            btnCancelar.ForeColor = Color.FromArgb(40, 50, 70);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            // 
            // lblTipoEquipamiento
            // 
            lblTipoEquipamiento.AutoSize = true;
            lblTipoEquipamiento.Location = new Point(250, 181);
            lblTipoEquipamiento.Name = "lblTipoEquipamiento";
            lblTipoEquipamiento.Size = new Size(127, 15);
            lblTipoEquipamiento.TabIndex = 8;
            lblTipoEquipamiento.Text = "Tipo de equipamiento:";
            lblTipoEquipamiento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // cbTipoEquipamiento
            // 
            cbTipoEquipamiento.FormattingEnabled = true;
            cbTipoEquipamiento.Location = new Point(250, 201);
            cbTipoEquipamiento.Name = "cbTipoEquipamiento";
            cbTipoEquipamiento.Size = new Size(200, 23);
            cbTipoEquipamiento.TabIndex = 9;
            // 
            // cbDeposito
            // 
            cbDeposito.FormattingEnabled = true;
            cbDeposito.Location = new Point(30, 201);
            cbDeposito.Name = "cbDeposito";
            cbDeposito.Size = new Size(200, 23);
            cbDeposito.TabIndex = 7;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Location = new Point(30, 181);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(57, 15);
            lblDeposito.TabIndex = 6;
            lblDeposito.Text = "Deposito:";
            lblDeposito.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(30, 238);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(39, 15);
            lblStock.TabIndex = 12;
            lblStock.Text = "Stock:";
            lblStock.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // nudStock
            // 
            nudStock.Location = new Point(30, 258);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(200, 23);
            nudStock.TabIndex = 13;
            nudStock.TextAlign = HorizontalAlignment.Right;
            // 
            // lblNumeroSerie
            // 
            lblNumeroSerie.AutoSize = true;
            lblNumeroSerie.Location = new Point(30, 238);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(97, 15);
            lblNumeroSerie.TabIndex = 20;
            lblNumeroSerie.Text = "Numero de serie:";
            lblNumeroSerie.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.Location = new Point(30, 258);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(200, 23);
            txtNumeroSerie.TabIndex = 21;
            // 
            // txtCodigoInterno
            // 
            txtCodigoInterno.Location = new Point(250, 258);
            txtCodigoInterno.Name = "txtCodigoInterno";
            txtCodigoInterno.Size = new Size(200, 23);
            txtCodigoInterno.TabIndex = 23;
            // 
            // lblCodigoInterno
            // 
            lblCodigoInterno.AutoSize = true;
            lblCodigoInterno.Location = new Point(250, 238);
            lblCodigoInterno.Name = "lblCodigoInterno";
            lblCodigoInterno.Size = new Size(90, 15);
            lblCodigoInterno.TabIndex = 22;
            lblCodigoInterno.Text = "Codigo interno:";
            lblCodigoInterno.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // cbModalidad
            // 
            cbModalidad.FormattingEnabled = true;
            cbModalidad.Location = new Point(470, 201);
            cbModalidad.Name = "cbModalidad";
            cbModalidad.Size = new Size(200, 23);
            cbModalidad.TabIndex = 11;
            cbModalidad.SelectedIndexChanged += cbModalidad_SelectedIndexChanged;
            // 
            // lblModalidad
            // 
            lblModalidad.AutoSize = true;
            lblModalidad.Location = new Point(470, 181);
            lblModalidad.Name = "lblModalidad";
            lblModalidad.Size = new Size(67, 15);
            lblModalidad.TabIndex = 10;
            lblModalidad.Text = "Modalidad:";
            lblModalidad.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lbCaracteristica
            // 
            lbCaracteristica.AutoSize = true;
            lbCaracteristica.Location = new Point(30, 295);
            lbCaracteristica.Name = "lbCaracteristica";
            lbCaracteristica.Size = new Size(81, 15);
            lbCaracteristica.TabIndex = 14;
            lbCaracteristica.Text = "Caracteristica:";
            lbCaracteristica.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblValorCaracteristica
            // 
            lblValorCaracteristica.AutoSize = true;
            lblValorCaracteristica.Location = new Point(360, 295);
            lblValorCaracteristica.Name = "lblValorCaracteristica";
            lblValorCaracteristica.Size = new Size(36, 15);
            lblValorCaracteristica.TabIndex = 16;
            lblValorCaracteristica.Text = "Valor:";
            lblValorCaracteristica.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtCaracteristica
            // 
            txtCaracteristica.Location = new Point(30, 315);
            txtCaracteristica.Name = "txtCaracteristica";
            txtCaracteristica.Size = new Size(310, 23);
            txtCaracteristica.TabIndex = 15;
            // 
            // txtValorCaracteristica
            // 
            txtValorCaracteristica.Location = new Point(360, 315);
            txtValorCaracteristica.Name = "txtValorCaracteristica";
            txtValorCaracteristica.Size = new Size(310, 23);
            txtValorCaracteristica.TabIndex = 17;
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
            lblTitulo.Size = new Size(186, 25);
            lblTitulo.Text = "Registrar equipo";
            lblTitulo.TabIndex = 0;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(700, 418);
            pnlTarjeta.Location = new Point(154, 80);
            pnlTarjeta.Anchor = AnchorStyles.None;
            pnlTarjeta.TabIndex = 0;
            pnlTarjeta.Controls.Add(txtCodigoInterno);
            pnlTarjeta.Controls.Add(lblCodigoInterno);
            pnlTarjeta.Controls.Add(txtNumeroSerie);
            pnlTarjeta.Controls.Add(lblNumeroSerie);
            pnlTarjeta.Controls.Add(btnCancelar);
            pnlTarjeta.Controls.Add(btnGuardar);
            pnlTarjeta.Controls.Add(txtValorCaracteristica);
            pnlTarjeta.Controls.Add(lblValorCaracteristica);
            pnlTarjeta.Controls.Add(txtCaracteristica);
            pnlTarjeta.Controls.Add(lbCaracteristica);
            pnlTarjeta.Controls.Add(nudStock);
            pnlTarjeta.Controls.Add(lblStock);
            pnlTarjeta.Controls.Add(cbModalidad);
            pnlTarjeta.Controls.Add(lblModalidad);
            pnlTarjeta.Controls.Add(cbTipoEquipamiento);
            pnlTarjeta.Controls.Add(lblTipoEquipamiento);
            pnlTarjeta.Controls.Add(cbDeposito);
            pnlTarjeta.Controls.Add(lblDeposito);
            pnlTarjeta.Controls.Add(txtDescripcion);
            pnlTarjeta.Controls.Add(lblDescripcion);
            pnlTarjeta.Controls.Add(txtModelo);
            pnlTarjeta.Controls.Add(lblModelo);
            pnlTarjeta.Controls.Add(txtMarca);
            pnlTarjeta.Controls.Add(lblMarca);
            // 
            // FrmRegistroEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroEquipos";
            Text = "Registrar equipo";
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTipoEquipamiento;
        private Button btnCancelar;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private TextBox txtModelo;
        private Label lblModelo;
        private TextBox txtMarca;
        private Label lblMarca;
        private ComboBox cbTipoEquipamiento;
        private ComboBox cbDeposito;
        private Label lblDeposito;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblNumeroSerie;
        private TextBox txtNumeroSerie;
        private TextBox txtCodigoInterno;
        private Label lblCodigoInterno;
        private ComboBox cbModalidad;
        private Label lblModalidad;
        private Label lbCaracteristica;
        private Label lblValorCaracteristica;
        private TextBox txtCaracteristica;
        private TextBox txtValorCaracteristica;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}