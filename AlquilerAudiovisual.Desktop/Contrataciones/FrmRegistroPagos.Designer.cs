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
            ((System.ComponentModel.ISupportInitialize)nudImporte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCobros).BeginInit();
            SuspendLayout();
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumeroContratacion.Location = new Point(115, 26);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(131, 15);
            lblNumeroContratacion.TabIndex = 3;
            lblNumeroContratacion.Text = "#NumeroContratacion";
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Location = new Point(40, 25);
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
            // cbMetodo
            // 
            cbMetodo.FormattingEnabled = true;
            cbMetodo.Location = new Point(191, 124);
            cbMetodo.Name = "cbMetodo";
            cbMetodo.Size = new Size(121, 23);
            cbMetodo.TabIndex = 6;
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(191, 106);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(98, 15);
            lblMetodoPago.TabIndex = 7;
            lblMetodoPago.Text = "Metodo de pago:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(392, 402);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(117, 23);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "&Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(249, 402);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(117, 23);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvPagos
            // 
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.BackgroundColor = SystemColors.ButtonFace;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(42, 166);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.Size = new Size(270, 150);
            dgvPagos.TabIndex = 12;
            // 
            // lblTotalPagado
            // 
            lblTotalPagado.AutoSize = true;
            lblTotalPagado.Location = new Point(40, 376);
            lblTotalPagado.Name = "lblTotalPagado";
            lblTotalPagado.Size = new Size(79, 15);
            lblTotalPagado.TabIndex = 13;
            lblTotalPagado.Text = "Total pagado:";
            // 
            // lblPagadoValor
            // 
            lblPagadoValor.AutoSize = true;
            lblPagadoValor.Location = new Point(117, 377);
            lblPagadoValor.Name = "lblPagadoValor";
            lblPagadoValor.Size = new Size(13, 15);
            lblPagadoValor.TabIndex = 14;
            lblPagadoValor.Text = "$";
            // 
            // lblSaldoValor
            // 
            lblSaldoValor.AutoSize = true;
            lblSaldoValor.Location = new Point(77, 350);
            lblSaldoValor.Name = "lblSaldoValor";
            lblSaldoValor.Size = new Size(13, 15);
            lblSaldoValor.TabIndex = 16;
            lblSaldoValor.Text = "$";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(40, 350);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(39, 15);
            lblSaldo.TabIndex = 15;
            lblSaldo.Text = "Saldo:";
            // 
            // dgvCobros
            // 
            dgvCobros.AllowUserToAddRows = false;
            dgvCobros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCobros.BackgroundColor = SystemColors.ButtonFace;
            dgvCobros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCobros.Columns.AddRange(new DataGridViewColumn[] { Producto, Cantidad, PrecioAplicado, Subtotal });
            dgvCobros.Location = new Point(417, 166);
            dgvCobros.Name = "dgvCobros";
            dgvCobros.ReadOnly = true;
            dgvCobros.Size = new Size(371, 150);
            dgvCobros.TabIndex = 17;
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
            lblTotalValor.Location = new Point(77, 328);
            lblTotalValor.Name = "lblTotalValor";
            lblTotalValor.Size = new Size(13, 15);
            lblTotalValor.TabIndex = 19;
            lblTotalValor.Text = "$";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(41, 328);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 15);
            lblTotal.TabIndex = 18;
            lblTotal.Text = "Total:";
            // 
            // FrmRegistroPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotalValor);
            Controls.Add(lblTotal);
            Controls.Add(dgvCobros);
            Controls.Add(lblSaldoValor);
            Controls.Add(lblSaldo);
            Controls.Add(lblPagadoValor);
            Controls.Add(lblTotalPagado);
            Controls.Add(dgvPagos);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistrar);
            Controls.Add(lblMetodoPago);
            Controls.Add(cbMetodo);
            Controls.Add(lblImporte);
            Controls.Add(nudImporte);
            Controls.Add(lblNumeroContratacion);
            Controls.Add(lblContratacion);
            Name = "FrmRegistroPagos";
            Text = "FrmRegistroPagos";
            ((System.ComponentModel.ISupportInitialize)nudImporte).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCobros).EndInit();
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
    }
}