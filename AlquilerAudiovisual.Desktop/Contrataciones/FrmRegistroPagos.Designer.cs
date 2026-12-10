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
            cbMetodo = new ComboBox();
            lblMetodoPago = new Label();
            btnRegistrar = new Button();
            btnVolver = new Button();
            dgvPagos = new DataGridView();
            lblTotalPagado = new Label();
            lblPagadoValor = new Label();
            lblSaldoValor = new Label();
            lblSaldo = new Label();
            dgvCobros = new DataGridView();
            Producto = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            PrecioAplicado = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            lblTotalValor = new Label();
            lblTotal = new Label();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlResumen = new Panel();
            pnlTarjeta = new Panel();
            lblTituloCobros = new Label();
            lblTituloPagos = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloEncabezado2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas2 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)nudImporte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCobros).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroContratacion.Location = new Point(100, 17);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(131, 15);
            lblNumeroContratacion.TabIndex = 1;
            lblNumeroContratacion.Text = "#NumeroContratacion";
            lblNumeroContratacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Location = new Point(20, 17);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(79, 15);
            lblContratacion.TabIndex = 0;
            lblContratacion.Text = "Contratación:";
            lblContratacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // nudImporte
            // 
            nudImporte.Location = new Point(20, 40);
            nudImporte.Maximum = new decimal(new int[] { -1486618625, 232830643, 0, 0 });
            nudImporte.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudImporte.Name = "nudImporte";
            nudImporte.Size = new Size(260, 23);
            nudImporte.TabIndex = 1;
            nudImporte.TextAlign = HorizontalAlignment.Right;
            nudImporte.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Location = new Point(20, 20);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(52, 15);
            lblImporte.TabIndex = 0;
            lblImporte.Text = "Importe:";
            lblImporte.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // cbMetodo
            // 
            cbMetodo.FormattingEnabled = true;
            cbMetodo.Location = new Point(20, 96);
            cbMetodo.Name = "cbMetodo";
            cbMetodo.Size = new Size(260, 23);
            cbMetodo.TabIndex = 3;
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(20, 76);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(98, 15);
            lblMetodoPago.TabIndex = 2;
            lblMetodoPago.Text = "Metodo de pago:";
            lblMetodoPago.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(20, 140);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(100, 32);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "&Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            btnRegistrar.BackColor = Color.FromArgb(28, 100, 175);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Cursor = Cursors.Hand;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // dgvPagos
            // 
            estiloEncabezado2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloEncabezado2.BackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estiloEncabezado2.ForeColor = Color.White;
            estiloEncabezado2.SelectionBackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado2.SelectionForeColor = Color.White;
            estiloEncabezado2.WrapMode = DataGridViewTriState.True;
            estiloFilas2.BackColor = Color.White;
            estiloFilas2.ForeColor = Color.FromArgb(40, 50, 70);
            estiloFilas2.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloFilas2.SelectionForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas2.BackColor = Color.FromArgb(247, 249, 252);
            estiloAlternas2.ForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas2.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloAlternas2.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.BackgroundColor = Color.White;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPagos.Location = new Point(340, 362);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.Size = new Size(644, 184);
            dgvPagos.TabIndex = 5;
            dgvPagos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPagos.AlternatingRowsDefaultCellStyle = estiloAlternas2;
            dgvPagos.ColumnHeadersDefaultCellStyle = estiloEncabezado2;
            dgvPagos.DefaultCellStyle = estiloFilas2;
            dgvPagos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPagos.ColumnHeadersHeight = 32;
            dgvPagos.EnableHeadersVisualStyles = false;
            dgvPagos.BorderStyle = BorderStyle.None;
            dgvPagos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPagos.GridColor = Color.FromArgb(225, 229, 236);
            dgvPagos.RowHeadersVisible = false;
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.AllowUserToResizeRows = false;
            dgvPagos.RowTemplate.Height = 28;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.MultiSelect = false;
            dgvPagos.ReadOnly = true;
            // 
            // lblTotalPagado
            // 
            lblTotalPagado.AutoSize = true;
            lblTotalPagado.Location = new Point(480, 17);
            lblTotalPagado.Name = "lblTotalPagado";
            lblTotalPagado.Size = new Size(79, 15);
            lblTotalPagado.TabIndex = 4;
            lblTotalPagado.Text = "Total pagado:";
            lblTotalPagado.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblPagadoValor
            // 
            lblPagadoValor.AutoSize = true;
            lblPagadoValor.Location = new Point(565, 17);
            lblPagadoValor.Name = "lblPagadoValor";
            lblPagadoValor.Size = new Size(13, 15);
            lblPagadoValor.TabIndex = 5;
            lblPagadoValor.Text = "$";
            lblPagadoValor.ForeColor = Color.FromArgb(70, 80, 98);
            lblPagadoValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            // 
            // lblSaldoValor
            // 
            lblSaldoValor.AutoSize = true;
            lblSaldoValor.Location = new Point(785, 17);
            lblSaldoValor.Name = "lblSaldoValor";
            lblSaldoValor.Size = new Size(13, 15);
            lblSaldoValor.TabIndex = 7;
            lblSaldoValor.Text = "$";
            lblSaldoValor.ForeColor = Color.FromArgb(70, 80, 98);
            lblSaldoValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(740, 17);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(39, 15);
            lblSaldo.TabIndex = 6;
            lblSaldo.Text = "Saldo:";
            lblSaldo.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // dgvCobros
            // 
            estiloEncabezado1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloEncabezado1.BackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estiloEncabezado1.ForeColor = Color.White;
            estiloEncabezado1.SelectionBackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado1.SelectionForeColor = Color.White;
            estiloEncabezado1.WrapMode = DataGridViewTriState.True;
            estiloFilas1.BackColor = Color.White;
            estiloFilas1.ForeColor = Color.FromArgb(40, 50, 70);
            estiloFilas1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloFilas1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas1.BackColor = Color.FromArgb(247, 249, 252);
            estiloAlternas1.ForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas1.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloAlternas1.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvCobros.AllowUserToAddRows = false;
            dgvCobros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCobros.BackgroundColor = Color.White;
            dgvCobros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCobros.Columns.AddRange(new DataGridViewColumn[] { Producto, Cantidad, PrecioAplicado, Subtotal });
            dgvCobros.Location = new Point(340, 158);
            dgvCobros.Name = "dgvCobros";
            dgvCobros.ReadOnly = true;
            dgvCobros.Size = new Size(644, 170);
            dgvCobros.TabIndex = 3;
            dgvCobros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCobros.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvCobros.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvCobros.DefaultCellStyle = estiloFilas1;
            dgvCobros.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCobros.ColumnHeadersHeight = 32;
            dgvCobros.EnableHeadersVisualStyles = false;
            dgvCobros.BorderStyle = BorderStyle.None;
            dgvCobros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCobros.GridColor = Color.FromArgb(225, 229, 236);
            dgvCobros.RowHeadersVisible = false;
            dgvCobros.AllowUserToResizeRows = false;
            dgvCobros.RowTemplate.Height = 28;
            dgvCobros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCobros.MultiSelect = false;
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // PrecioAplicado
            // 
            PrecioAplicado.HeaderText = "Precio aplicado";
            PrecioAplicado.Name = "PrecioAplicado";
            PrecioAplicado.ReadOnly = true;
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.Name = "Subtotal";
            Subtotal.ReadOnly = true;
            // 
            // lblTotalValor
            // 
            lblTotalValor.AutoSize = true;
            lblTotalValor.Location = new Point(290, 17);
            lblTotalValor.Name = "lblTotalValor";
            lblTotalValor.Size = new Size(13, 15);
            lblTotalValor.TabIndex = 3;
            lblTotalValor.Text = "$";
            lblTotalValor.ForeColor = Color.FromArgb(70, 80, 98);
            lblTotalValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(250, 17);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 15);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total:";
            lblTotal.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 7;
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
            lblTitulo.Text = "Registro de pagos";
            lblTitulo.TabIndex = 0;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(255, 255, 255);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(960, 48);
            pnlResumen.Location = new Point(24, 72);
            pnlResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlResumen.TabIndex = 0;
            pnlResumen.Controls.Add(lblSaldoValor);
            pnlResumen.Controls.Add(lblSaldo);
            pnlResumen.Controls.Add(lblPagadoValor);
            pnlResumen.Controls.Add(lblTotalPagado);
            pnlResumen.Controls.Add(lblTotalValor);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblNumeroContratacion);
            pnlResumen.Controls.Add(lblContratacion);
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(300, 200);
            pnlTarjeta.Location = new Point(24, 136);
            pnlTarjeta.TabIndex = 1;
            pnlTarjeta.Controls.Add(btnRegistrar);
            pnlTarjeta.Controls.Add(cbMetodo);
            pnlTarjeta.Controls.Add(lblMetodoPago);
            pnlTarjeta.Controls.Add(nudImporte);
            pnlTarjeta.Controls.Add(lblImporte);
            // 
            // lblTituloCobros
            // 
            lblTituloCobros.AutoSize = true;
            lblTituloCobros.Name = "lblTituloCobros";
            lblTituloCobros.Text = "Detalle a pagar";
            lblTituloCobros.Size = new Size(96, 15);
            lblTituloCobros.ForeColor = Color.FromArgb(70, 80, 98);
            lblTituloCobros.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloCobros.Location = new Point(340, 138);
            lblTituloCobros.TabIndex = 2;
            // 
            // lblTituloPagos
            // 
            lblTituloPagos.AutoSize = true;
            lblTituloPagos.Name = "lblTituloPagos";
            lblTituloPagos.Text = "Pagos registrados";
            lblTituloPagos.Size = new Size(108, 15);
            lblTituloPagos.ForeColor = Color.FromArgb(70, 80, 98);
            lblTituloPagos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPagos.Location = new Point(340, 342);
            lblTituloPagos.TabIndex = 4;
            // 
            // FrmRegistroPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnVolver);
            Controls.Add(dgvPagos);
            Controls.Add(lblTituloPagos);
            Controls.Add(dgvCobros);
            Controls.Add(lblTituloCobros);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlResumen);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroPagos";
            Text = "Registro de pagos";
            ((System.ComponentModel.ISupportInitialize)nudImporte).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCobros).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumeroContratacion;
        private Label lblContratacion;
        private NumericUpDown nudImporte;
        private Label lblImporte;
        private ComboBox cbMetodo;
        private Label lblMetodoPago;
        private Button btnRegistrar;
        private Button btnVolver;
        private DataGridView dgvPagos;
        private Label lblTotalPagado;
        private Label lblPagadoValor;
        private Label lblSaldoValor;
        private Label lblSaldo;
        private DataGridView dgvCobros;
        private Label lblTotalValor;
        private Label lblTotal;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn PrecioAplicado;
        private DataGridViewTextBoxColumn Subtotal;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlResumen;
        private Panel pnlTarjeta;
        private Label lblTituloCobros;
        private Label lblTituloPagos;
    }
}