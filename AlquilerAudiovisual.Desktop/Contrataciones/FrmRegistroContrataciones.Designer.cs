namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    partial class FrmRegistroContrataciones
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
            lblCliente = new Label();
            txtCliente = new TextBox();
            lblTipoEvento = new Label();
            lblUbicacion = new Label();
            lblFechaInicio = new Label();
            lblFechaFin = new Label();
            txtTipoEvento = new TextBox();
            txtUbicacion = new TextBox();
            txtFechaInicioEvento = new TextBox();
            txtFechaFinEvento = new TextBox();
            lblFechaInicioAlquiler = new Label();
            txtHoraFinEvento = new TextBox();
            txtHoraInicioEvento = new TextBox();
            lblHoraFinEvento = new Label();
            lblHoraInicioEvento = new Label();
            dtpFechaInicioAlquiler = new DateTimePicker();
            dtpFechaFinAlquiler = new DateTimePicker();
            lblFechaInicAlquiler = new Label();
            lblFechaFinAlquiler = new Label();
            btnConfirmarContratacion = new Button();
            btnCancelar = new Button();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlTarjeta = new Panel();
            pnlEncabezado.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 30);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            lblCliente.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(30, 50);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(310, 23);
            txtCliente.TabIndex = 1;
            txtCliente.ReadOnly = true;
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Location = new Point(360, 30);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(89, 15);
            lblTipoEvento.TabIndex = 2;
            lblTipoEvento.Text = "Tipo de evento:";
            lblTipoEvento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(30, 201);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(63, 15);
            lblUbicacion.TabIndex = 12;
            lblUbicacion.Text = "Ubicacion:";
            lblUbicacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(30, 87);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(147, 15);
            lblFechaInicio.TabIndex = 4;
            lblFechaInicio.Text = "Fecha de inicio del evento:";
            lblFechaInicio.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(360, 87);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(178, 15);
            lblFechaFin.TabIndex = 6;
            lblFechaFin.Text = "Fecha de finalizacion del evento:";
            lblFechaFin.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtTipoEvento
            // 
            txtTipoEvento.Location = new Point(360, 50);
            txtTipoEvento.Name = "txtTipoEvento";
            txtTipoEvento.Size = new Size(310, 23);
            txtTipoEvento.TabIndex = 3;
            txtTipoEvento.ReadOnly = true;
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(30, 221);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(640, 23);
            txtUbicacion.TabIndex = 13;
            txtUbicacion.ReadOnly = true;
            // 
            // txtFechaInicioEvento
            // 
            txtFechaInicioEvento.Location = new Point(30, 107);
            txtFechaInicioEvento.Name = "txtFechaInicioEvento";
            txtFechaInicioEvento.Size = new Size(310, 23);
            txtFechaInicioEvento.TabIndex = 5;
            txtFechaInicioEvento.ReadOnly = true;
            // 
            // txtFechaFinEvento
            // 
            txtFechaFinEvento.Location = new Point(360, 107);
            txtFechaFinEvento.Name = "txtFechaFinEvento";
            txtFechaFinEvento.Size = new Size(310, 23);
            txtFechaFinEvento.TabIndex = 7;
            txtFechaFinEvento.ReadOnly = true;
            // 
            // lblFechaInicioAlquiler
            // 
            lblFechaInicioAlquiler.AutoSize = true;
            lblFechaInicioAlquiler.Location = new Point(0, 0);
            lblFechaInicioAlquiler.Name = "lblFechaInicioAlquiler";
            lblFechaInicioAlquiler.Size = new Size(0, 15);
            lblFechaInicioAlquiler.TabIndex = 20;
            lblFechaInicioAlquiler.Visible = false;
            // 
            // txtHoraFinEvento
            // 
            txtHoraFinEvento.Location = new Point(360, 164);
            txtHoraFinEvento.Name = "txtHoraFinEvento";
            txtHoraFinEvento.Size = new Size(310, 23);
            txtHoraFinEvento.TabIndex = 11;
            txtHoraFinEvento.ReadOnly = true;
            // 
            // txtHoraInicioEvento
            // 
            txtHoraInicioEvento.Location = new Point(30, 164);
            txtHoraInicioEvento.Name = "txtHoraInicioEvento";
            txtHoraInicioEvento.Size = new Size(310, 23);
            txtHoraInicioEvento.TabIndex = 9;
            txtHoraInicioEvento.ReadOnly = true;
            // 
            // lblHoraFinEvento
            // 
            lblHoraFinEvento.AutoSize = true;
            lblHoraFinEvento.Location = new Point(360, 144);
            lblHoraFinEvento.Name = "lblHoraFinEvento";
            lblHoraFinEvento.Size = new Size(173, 15);
            lblHoraFinEvento.TabIndex = 10;
            lblHoraFinEvento.Text = "Hora de finalizacion del evento:";
            lblHoraFinEvento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblHoraInicioEvento
            // 
            lblHoraInicioEvento.AutoSize = true;
            lblHoraInicioEvento.Location = new Point(30, 144);
            lblHoraInicioEvento.Name = "lblHoraInicioEvento";
            lblHoraInicioEvento.Size = new Size(142, 15);
            lblHoraInicioEvento.TabIndex = 8;
            lblHoraInicioEvento.Text = "Hora de inicio del evento:";
            lblHoraInicioEvento.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // dtpFechaInicioAlquiler
            // 
            dtpFechaInicioAlquiler.Format = DateTimePickerFormat.Short;
            dtpFechaInicioAlquiler.Location = new Point(30, 278);
            dtpFechaInicioAlquiler.Name = "dtpFechaInicioAlquiler";
            dtpFechaInicioAlquiler.Size = new Size(310, 23);
            dtpFechaInicioAlquiler.TabIndex = 15;
            // 
            // dtpFechaFinAlquiler
            // 
            dtpFechaFinAlquiler.Format = DateTimePickerFormat.Short;
            dtpFechaFinAlquiler.Location = new Point(360, 278);
            dtpFechaFinAlquiler.Name = "dtpFechaFinAlquiler";
            dtpFechaFinAlquiler.Size = new Size(310, 23);
            dtpFechaFinAlquiler.TabIndex = 17;
            // 
            // lblFechaInicAlquiler
            // 
            lblFechaInicAlquiler.AutoSize = true;
            lblFechaInicAlquiler.Location = new Point(30, 258);
            lblFechaInicAlquiler.Name = "lblFechaInicAlquiler";
            lblFechaInicAlquiler.Size = new Size(150, 15);
            lblFechaInicAlquiler.TabIndex = 14;
            lblFechaInicAlquiler.Text = "Fecha de inicio del alquiler:";
            lblFechaInicAlquiler.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblFechaFinAlquiler
            // 
            lblFechaFinAlquiler.AutoSize = true;
            lblFechaFinAlquiler.Location = new Point(360, 258);
            lblFechaFinAlquiler.Name = "lblFechaFinAlquiler";
            lblFechaFinAlquiler.Size = new Size(135, 15);
            lblFechaFinAlquiler.TabIndex = 16;
            lblFechaFinAlquiler.Text = "Fecha de fin del alquiler:";
            lblFechaFinAlquiler.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // btnConfirmarContratacion
            // 
            btnConfirmarContratacion.Location = new Point(496, 319);
            btnConfirmarContratacion.Name = "btnConfirmarContratacion";
            btnConfirmarContratacion.Size = new Size(174, 32);
            btnConfirmarContratacion.TabIndex = 18;
            btnConfirmarContratacion.Text = "&Confirmar contratacion";
            btnConfirmarContratacion.UseVisualStyleBackColor = false;
            btnConfirmarContratacion.Click += btnConfirmarContratacion_Click;
            btnConfirmarContratacion.BackColor = Color.FromArgb(28, 100, 175);
            btnConfirmarContratacion.ForeColor = Color.White;
            btnConfirmarContratacion.FlatStyle = FlatStyle.Flat;
            btnConfirmarContratacion.FlatAppearance.BorderSize = 0;
            btnConfirmarContratacion.Cursor = Cursors.Hand;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(386, 319);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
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
            lblTitulo.Size = new Size(252, 25);
            lblTitulo.Text = "Confirmar contratación";
            lblTitulo.TabIndex = 0;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(700, 381);
            pnlTarjeta.Location = new Point(154, 80);
            pnlTarjeta.Anchor = AnchorStyles.None;
            pnlTarjeta.TabIndex = 0;
            pnlTarjeta.Controls.Add(lblFechaInicioAlquiler);
            pnlTarjeta.Controls.Add(btnCancelar);
            pnlTarjeta.Controls.Add(btnConfirmarContratacion);
            pnlTarjeta.Controls.Add(dtpFechaFinAlquiler);
            pnlTarjeta.Controls.Add(lblFechaFinAlquiler);
            pnlTarjeta.Controls.Add(dtpFechaInicioAlquiler);
            pnlTarjeta.Controls.Add(lblFechaInicAlquiler);
            pnlTarjeta.Controls.Add(txtUbicacion);
            pnlTarjeta.Controls.Add(lblUbicacion);
            pnlTarjeta.Controls.Add(txtHoraFinEvento);
            pnlTarjeta.Controls.Add(lblHoraFinEvento);
            pnlTarjeta.Controls.Add(txtHoraInicioEvento);
            pnlTarjeta.Controls.Add(lblHoraInicioEvento);
            pnlTarjeta.Controls.Add(txtFechaFinEvento);
            pnlTarjeta.Controls.Add(lblFechaFin);
            pnlTarjeta.Controls.Add(txtFechaInicioEvento);
            pnlTarjeta.Controls.Add(lblFechaInicio);
            pnlTarjeta.Controls.Add(txtTipoEvento);
            pnlTarjeta.Controls.Add(lblTipoEvento);
            pnlTarjeta.Controls.Add(txtCliente);
            pnlTarjeta.Controls.Add(lblCliente);
            // 
            // FrmRegistroContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlEncabezado);
            Name = "FrmRegistroContrataciones";
            Text = "Confirmar contratación";
            pnlEncabezado.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private TextBox txtCliente;
        private Label lblTipoEvento;
        private Label lblUbicacion;
        private Label lblFechaInicio;
        private Label lblFechaFin;
        private TextBox txtTipoEvento;
        private TextBox txtUbicacion;
        private TextBox txtFechaInicioEvento;
        private TextBox txtFechaFinEvento;
        private Label lblFechaInicioAlquiler;
        private TextBox txtHoraFinEvento;
        private TextBox txtHoraInicioEvento;
        private Label lblHoraFinEvento;
        private Label lblHoraInicioEvento;
        private DateTimePicker dtpFechaInicioAlquiler;
        private DateTimePicker dtpFechaFinAlquiler;
        private Label lblFechaInicAlquiler;
        private Label lblFechaFinAlquiler;
        private Button btnConfirmarContratacion;
        private Button btnCancelar;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}