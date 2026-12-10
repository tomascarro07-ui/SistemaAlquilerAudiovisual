namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    partial class FrmPreparacionEquipamiento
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
            lblContratacion = new Label();
            lblNumeroContratacion = new Label();
            lblNumeroPreparacion = new Label();
            lblPreparacion = new Label();
            lblEquiposContratados = new Label();
            lblEquiposDisponibles = new Label();
            dgvContratados = new DataGridView();
            dgvDisponibles = new DataGridView();
            IdEquipo = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            TipoEquipamiento = new DataGridViewTextBoxColumn();
            Deposito = new DataGridViewTextBoxColumn();
            labelEquiposAsignados = new Label();
            dgvAsignados = new DataGridView();
            btnVolver = new Button();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            btnAsignar = new Button();
            btnSustituir = new Button();
            txtMotivo = new TextBox();
            lblMotivo = new Label();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            pnlResumen = new Panel();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloEncabezado2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas2 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloEncabezado3 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas3 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas3 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvContratados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlResumen.SuspendLayout();
            SuspendLayout();
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Location = new Point(20, 14);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(79, 15);
            lblContratacion.TabIndex = 0;
            lblContratacion.Text = "Contratación:";
            lblContratacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblNumeroContratacion
            // 
            lblNumeroContratacion.AutoSize = true;
            lblNumeroContratacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroContratacion.Location = new Point(100, 14);
            lblNumeroContratacion.Name = "lblNumeroContratacion";
            lblNumeroContratacion.Size = new Size(131, 15);
            lblNumeroContratacion.TabIndex = 1;
            lblNumeroContratacion.Text = "#NumeroContratacion";
            lblNumeroContratacion.Click += lblNumeroContratacion_Click;
            lblNumeroContratacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblNumeroPreparacion
            // 
            lblNumeroPreparacion.AutoSize = true;
            lblNumeroPreparacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroPreparacion.Location = new Point(398, 14);
            lblNumeroPreparacion.Name = "lblNumeroPreparacion";
            lblNumeroPreparacion.Size = new Size(126, 15);
            lblNumeroPreparacion.TabIndex = 3;
            lblNumeroPreparacion.Text = "#NumeroPreparacion";
            lblNumeroPreparacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblPreparacion
            // 
            lblPreparacion.AutoSize = true;
            lblPreparacion.Location = new Point(320, 14);
            lblPreparacion.Name = "lblPreparacion";
            lblPreparacion.Size = new Size(73, 15);
            lblPreparacion.TabIndex = 2;
            lblPreparacion.Text = "Preparación:";
            lblPreparacion.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblEquiposContratados
            // 
            lblEquiposContratados.AutoSize = true;
            lblEquiposContratados.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquiposContratados.Location = new Point(24, 130);
            lblEquiposContratados.Name = "lblEquiposContratados";
            lblEquiposContratados.Size = new Size(118, 15);
            lblEquiposContratados.TabIndex = 1;
            lblEquiposContratados.Text = "Equipos contratados";
            lblEquiposContratados.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // lblEquiposDisponibles
            // 
            lblEquiposDisponibles.AutoSize = true;
            lblEquiposDisponibles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquiposDisponibles.Location = new Point(480, 130);
            lblEquiposDisponibles.Name = "lblEquiposDisponibles";
            lblEquiposDisponibles.Size = new Size(113, 15);
            lblEquiposDisponibles.TabIndex = 2;
            lblEquiposDisponibles.Text = "Equipos disponibles";
            lblEquiposDisponibles.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // dgvContratados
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
            dgvContratados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContratados.BackgroundColor = Color.White;
            dgvContratados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvContratados.Location = new Point(24, 150);
            dgvContratados.Name = "dgvContratados";
            dgvContratados.Size = new Size(440, 180);
            dgvContratados.TabIndex = 3;
            dgvContratados.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvContratados.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvContratados.DefaultCellStyle = estiloFilas1;
            dgvContratados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvContratados.ColumnHeadersHeight = 32;
            dgvContratados.EnableHeadersVisualStyles = false;
            dgvContratados.BorderStyle = BorderStyle.None;
            dgvContratados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvContratados.GridColor = Color.FromArgb(225, 229, 236);
            dgvContratados.RowHeadersVisible = false;
            dgvContratados.AllowUserToAddRows = false;
            dgvContratados.AllowUserToResizeRows = false;
            dgvContratados.RowTemplate.Height = 28;
            dgvContratados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContratados.MultiSelect = false;
            dgvContratados.ReadOnly = true;
            // 
            // dgvDisponibles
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
            dgvDisponibles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDisponibles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDisponibles.BackgroundColor = Color.White;
            dgvDisponibles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDisponibles.Columns.AddRange(new DataGridViewColumn[] { IdEquipo, Marca, Modelo, Descripcion, Estado, TipoEquipamiento, Deposito });
            dgvDisponibles.Location = new Point(480, 150);
            dgvDisponibles.Name = "dgvDisponibles";
            dgvDisponibles.Size = new Size(504, 180);
            dgvDisponibles.TabIndex = 4;
            dgvDisponibles.CellContentClick += dgvDisponibles_CellContentClick;
            dgvDisponibles.AlternatingRowsDefaultCellStyle = estiloAlternas2;
            dgvDisponibles.ColumnHeadersDefaultCellStyle = estiloEncabezado2;
            dgvDisponibles.DefaultCellStyle = estiloFilas2;
            dgvDisponibles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDisponibles.ColumnHeadersHeight = 32;
            dgvDisponibles.EnableHeadersVisualStyles = false;
            dgvDisponibles.BorderStyle = BorderStyle.None;
            dgvDisponibles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDisponibles.GridColor = Color.FromArgb(225, 229, 236);
            dgvDisponibles.RowHeadersVisible = false;
            dgvDisponibles.AllowUserToAddRows = false;
            dgvDisponibles.AllowUserToResizeRows = false;
            dgvDisponibles.RowTemplate.Height = 28;
            dgvDisponibles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDisponibles.MultiSelect = false;
            dgvDisponibles.ReadOnly = true;
            // 
            // IdEquipo
            // 
            IdEquipo.DataPropertyName = "IdEquipo";
            IdEquipo.HeaderText = "IdEquipo";
            IdEquipo.Name = "IdEquipo";
            // 
            // Marca
            // 
            Marca.DataPropertyName = "Marca";
            Marca.HeaderText = "Marca";
            Marca.Name = "Marca";
            // 
            // Modelo
            // 
            Modelo.DataPropertyName = "Modelo";
            Modelo.HeaderText = "Modelo";
            Modelo.Name = "Modelo";
            // 
            // Descripcion
            // 
            Descripcion.DataPropertyName = "Descripcion";
            Descripcion.HeaderText = "Descripcion";
            Descripcion.Name = "Descripcion";
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            // 
            // TipoEquipamiento
            // 
            TipoEquipamiento.DataPropertyName = "TipoEquipamiento";
            TipoEquipamiento.HeaderText = "Tipo de equipamiento";
            TipoEquipamiento.Name = "TipoEquipamiento";
            // 
            // Deposito
            // 
            Deposito.DataPropertyName = "Deposito";
            Deposito.HeaderText = "Deposito";
            Deposito.Name = "Deposito";
            // 
            // labelEquiposAsignados
            // 
            labelEquiposAsignados.AutoSize = true;
            labelEquiposAsignados.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEquiposAsignados.Location = new Point(24, 384);
            labelEquiposAsignados.Name = "labelEquiposAsignados";
            labelEquiposAsignados.Size = new Size(212, 15);
            labelEquiposAsignados.TabIndex = 8;
            labelEquiposAsignados.Text = "Equipos asignados a esta preparación:";
            labelEquiposAsignados.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // dgvAsignados
            // 
            estiloEncabezado3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloEncabezado3.BackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estiloEncabezado3.ForeColor = Color.White;
            estiloEncabezado3.SelectionBackColor = Color.FromArgb(24, 48, 92);
            estiloEncabezado3.SelectionForeColor = Color.White;
            estiloEncabezado3.WrapMode = DataGridViewTriState.True;
            estiloFilas3.BackColor = Color.White;
            estiloFilas3.ForeColor = Color.FromArgb(40, 50, 70);
            estiloFilas3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloFilas3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas3.BackColor = Color.FromArgb(247, 249, 252);
            estiloAlternas3.ForeColor = Color.FromArgb(40, 50, 70);
            estiloAlternas3.SelectionBackColor = Color.FromArgb(200, 220, 245);
            estiloAlternas3.SelectionForeColor = Color.FromArgb(40, 50, 70);
            dgvAsignados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAsignados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsignados.BackgroundColor = Color.White;
            dgvAsignados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAsignados.Location = new Point(24, 404);
            dgvAsignados.MultiSelect = false;
            dgvAsignados.Name = "dgvAsignados";
            dgvAsignados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignados.Size = new Size(960, 100);
            dgvAsignados.TabIndex = 9;
            dgvAsignados.AlternatingRowsDefaultCellStyle = estiloAlternas3;
            dgvAsignados.ColumnHeadersDefaultCellStyle = estiloEncabezado3;
            dgvAsignados.DefaultCellStyle = estiloFilas3;
            dgvAsignados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvAsignados.ColumnHeadersHeight = 32;
            dgvAsignados.EnableHeadersVisualStyles = false;
            dgvAsignados.BorderStyle = BorderStyle.None;
            dgvAsignados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAsignados.GridColor = Color.FromArgb(225, 229, 236);
            dgvAsignados.RowHeadersVisible = false;
            dgvAsignados.AllowUserToAddRows = false;
            dgvAsignados.AllowUserToResizeRows = false;
            dgvAsignados.RowTemplate.Height = 28;
            dgvAsignados.ReadOnly = true;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(794, 343);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 23);
            nudCantidad.TabIndex = 6;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            nudCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(732, 347);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 7;
            lblCantidad.Text = "Cantidad";
            lblCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCantidad.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(884, 338);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(100, 32);
            btnAsignar.TabIndex = 5;
            btnAsignar.Text = "&Asignar";
            btnAsignar.UseVisualStyleBackColor = false;
            btnAsignar.Click += btnAsignar_Click;
            btnAsignar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAsignar.BackColor = Color.FromArgb(28, 100, 175);
            btnAsignar.ForeColor = Color.White;
            btnAsignar.FlatStyle = FlatStyle.Flat;
            btnAsignar.FlatAppearance.BorderSize = 0;
            btnAsignar.Cursor = Cursors.Hand;
            // 
            // btnSustituir
            // 
            btnSustituir.Location = new Point(884, 516);
            btnSustituir.Name = "btnSustituir";
            btnSustituir.Size = new Size(100, 32);
            btnSustituir.TabIndex = 11;
            btnSustituir.Text = "&Sustituir";
            btnSustituir.UseVisualStyleBackColor = false;
            btnSustituir.Click += btnSustituir_Click;
            btnSustituir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSustituir.BackColor = Color.FromArgb(28, 100, 175);
            btnSustituir.ForeColor = Color.White;
            btnSustituir.FlatStyle = FlatStyle.Flat;
            btnSustituir.FlatAppearance.BorderSize = 0;
            btnSustituir.Cursor = Cursors.Hand;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(80, 520);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(794, 23);
            txtMotivo.TabIndex = 12;
            txtMotivo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(24, 525);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(48, 15);
            lblMotivo.TabIndex = 10;
            lblMotivo.Text = "Motivo:";
            lblMotivo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMotivo.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 14;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(307, 25);
            lblTitulo.Text = "Preparación de equipamiento";
            lblTitulo.TabIndex = 0;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(255, 255, 255);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(960, 44);
            pnlResumen.Location = new Point(24, 72);
            pnlResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlResumen.TabIndex = 0;
            pnlResumen.Controls.Add(lblNumeroPreparacion);
            pnlResumen.Controls.Add(lblPreparacion);
            pnlResumen.Controls.Add(lblNumeroContratacion);
            pnlResumen.Controls.Add(lblContratacion);
            // 
            // FrmPreparacionEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnVolver);
            Controls.Add(txtMotivo);
            Controls.Add(btnSustituir);
            Controls.Add(lblMotivo);
            Controls.Add(dgvAsignados);
            Controls.Add(labelEquiposAsignados);
            Controls.Add(lblCantidad);
            Controls.Add(nudCantidad);
            Controls.Add(btnAsignar);
            Controls.Add(dgvDisponibles);
            Controls.Add(dgvContratados);
            Controls.Add(lblEquiposDisponibles);
            Controls.Add(lblEquiposContratados);
            Controls.Add(pnlResumen);
            Controls.Add(pnlEncabezado);
            Name = "FrmPreparacionEquipamiento";
            Text = "Preparación de equipamiento";
            ((System.ComponentModel.ISupportInitialize)dgvContratados).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignados).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContratacion;
        private Label lblNumeroContratacion;
        private Label lblNumeroPreparacion;
        private Label lblPreparacion;
        private Label lblEquiposContratados;
        private Label lblEquiposDisponibles;
        private DataGridView dgvContratados;
        private DataGridView dgvDisponibles;
        private Label labelEquiposAsignados;
        private DataGridView dgvAsignados;
        private Button btnVolver;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private Button btnAsignar;
        private DataGridViewTextBoxColumn IdEquipo;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn TipoEquipamiento;
        private DataGridViewTextBoxColumn Deposito;
        private Button btnSustituir;
        private TextBox txtMotivo;
        private Label lblMotivo;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlResumen;
    }
}