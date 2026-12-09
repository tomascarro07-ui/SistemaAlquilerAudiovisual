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
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();
            // 
            // lblMarca
            // 
            lblMarca.Anchor = AnchorStyles.None;
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(185, 14);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 14;
            lblMarca.Text = "Marca:";
            // 
            // txtMarca
            // 
            txtMarca.Anchor = AnchorStyles.None;
            txtMarca.Location = new Point(185, 32);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(410, 23);
            txtMarca.TabIndex = 15;
            // 
            // lblModelo
            // 
            lblModelo.Anchor = AnchorStyles.None;
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(185, 74);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 16;
            lblModelo.Text = "Modelo:";
            // 
            // txtModelo
            // 
            txtModelo.Anchor = AnchorStyles.None;
            txtModelo.Location = new Point(185, 92);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(410, 23);
            txtModelo.TabIndex = 17;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Anchor = AnchorStyles.None;
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(183, 138);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 18;
            lblDescripcion.Text = "Descripcion:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.None;
            txtDescripcion.Location = new Point(185, 156);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(410, 65);
            txtDescripcion.TabIndex = 19;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.None;
            btnGuardar.Location = new Point(596, 522);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(117, 23);
            btnGuardar.TabIndex = 24;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.None;
            btnCancelar.Location = new Point(460, 522);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(117, 23);
            btnCancelar.TabIndex = 25;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTipoEquipamiento
            // 
            lblTipoEquipamiento.Anchor = AnchorStyles.None;
            lblTipoEquipamiento.AutoSize = true;
            lblTipoEquipamiento.Location = new Point(474, 237);
            lblTipoEquipamiento.Name = "lblTipoEquipamiento";
            lblTipoEquipamiento.Size = new Size(127, 15);
            lblTipoEquipamiento.TabIndex = 27;
            lblTipoEquipamiento.Text = "Tipo de equipamiento:";
            // 
            // cbTipoEquipamiento
            // 
            cbTipoEquipamiento.FormattingEnabled = true;
            cbTipoEquipamiento.Location = new Point(474, 255);
            cbTipoEquipamiento.Name = "cbTipoEquipamiento";
            cbTipoEquipamiento.Size = new Size(121, 23);
            cbTipoEquipamiento.TabIndex = 28;
            // 
            // cbDeposito
            // 
            cbDeposito.FormattingEnabled = true;
            cbDeposito.Location = new Point(183, 255);
            cbDeposito.Name = "cbDeposito";
            cbDeposito.Size = new Size(121, 23);
            cbDeposito.TabIndex = 29;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Location = new Point(183, 237);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(57, 15);
            lblDeposito.TabIndex = 30;
            lblDeposito.Text = "Deposito:";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(185, 311);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(39, 15);
            lblStock.TabIndex = 32;
            lblStock.Text = "Stock:";
            // 
            // nudStock
            // 
            nudStock.Location = new Point(185, 330);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(121, 23);
            nudStock.TabIndex = 33;
            nudStock.TextAlign = HorizontalAlignment.Right;
            // 
            // lblNumeroSerie
            // 
            lblNumeroSerie.AutoSize = true;
            lblNumeroSerie.Location = new Point(333, 311);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(97, 15);
            lblNumeroSerie.TabIndex = 34;
            lblNumeroSerie.Text = "Numero de serie:";
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.Location = new Point(333, 329);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(121, 23);
            txtNumeroSerie.TabIndex = 35;
            // 
            // txtCodigoInterno
            // 
            txtCodigoInterno.Location = new Point(474, 329);
            txtCodigoInterno.Name = "txtCodigoInterno";
            txtCodigoInterno.Size = new Size(121, 23);
            txtCodigoInterno.TabIndex = 36;
            // 
            // lblCodigoInterno
            // 
            lblCodigoInterno.AutoSize = true;
            lblCodigoInterno.Location = new Point(474, 311);
            lblCodigoInterno.Name = "lblCodigoInterno";
            lblCodigoInterno.Size = new Size(90, 15);
            lblCodigoInterno.TabIndex = 37;
            lblCodigoInterno.Text = "Codigo interno:";
            // 
            // cbModalidad
            // 
            cbModalidad.FormattingEnabled = true;
            cbModalidad.Location = new Point(333, 255);
            cbModalidad.Name = "cbModalidad";
            cbModalidad.Size = new Size(121, 23);
            cbModalidad.TabIndex = 38;
            cbModalidad.SelectedIndexChanged += cbModalidad_SelectedIndexChanged;
            // 
            // lblModalidad
            // 
            lblModalidad.AutoSize = true;
            lblModalidad.Location = new Point(333, 237);
            lblModalidad.Name = "lblModalidad";
            lblModalidad.Size = new Size(67, 15);
            lblModalidad.TabIndex = 39;
            lblModalidad.Text = "Modalidad:";
            // 
            // lbCaracteristica
            // 
            lbCaracteristica.AutoSize = true;
            lbCaracteristica.Location = new Point(183, 385);
            lbCaracteristica.Name = "lbCaracteristica";
            lbCaracteristica.Size = new Size(81, 15);
            lbCaracteristica.TabIndex = 40;
            lbCaracteristica.Text = "Caracteristica:";
            // 
            // lblValorCaracteristica
            // 
            lblValorCaracteristica.AutoSize = true;
            lblValorCaracteristica.Location = new Point(460, 385);
            lblValorCaracteristica.Name = "lblValorCaracteristica";
            lblValorCaracteristica.Size = new Size(36, 15);
            lblValorCaracteristica.TabIndex = 41;
            lblValorCaracteristica.Text = "Valor:";
            // 
            // txtCaracteristica
            // 
            txtCaracteristica.Location = new Point(185, 403);
            txtCaracteristica.Multiline = true;
            txtCaracteristica.Name = "txtCaracteristica";
            txtCaracteristica.Size = new Size(204, 63);
            txtCaracteristica.TabIndex = 42;
            // 
            // txtValorCaracteristica
            // 
            txtValorCaracteristica.Location = new Point(460, 403);
            txtValorCaracteristica.Multiline = true;
            txtValorCaracteristica.Name = "txtValorCaracteristica";
            txtValorCaracteristica.Size = new Size(204, 63);
            txtValorCaracteristica.TabIndex = 43;
            // 
            // FrmRegistroEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 613);
            Controls.Add(txtValorCaracteristica);
            Controls.Add(txtCaracteristica);
            Controls.Add(lblValorCaracteristica);
            Controls.Add(lbCaracteristica);
            Controls.Add(lblModalidad);
            Controls.Add(cbModalidad);
            Controls.Add(lblCodigoInterno);
            Controls.Add(txtCodigoInterno);
            Controls.Add(txtNumeroSerie);
            Controls.Add(lblNumeroSerie);
            Controls.Add(nudStock);
            Controls.Add(lblStock);
            Controls.Add(lblDeposito);
            Controls.Add(cbDeposito);
            Controls.Add(cbTipoEquipamiento);
            Controls.Add(lblTipoEquipamiento);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(txtModelo);
            Controls.Add(lblModelo);
            Controls.Add(txtMarca);
            Controls.Add(lblMarca);
            Name = "FrmRegistroEquipos";
            Text = "FrmRegistroEquipos";
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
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
    }
}