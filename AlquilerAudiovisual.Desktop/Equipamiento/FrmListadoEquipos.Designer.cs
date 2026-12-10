namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmListadoEquipos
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
            lblVerSeparado = new Label();
            cbVerTipos = new ComboBox();
            btnVolver = new Button();
            btnAgregarEquipo = new Button();
            btnEditarDatos = new Button();
            dgvEquipos = new DataGridView();
            IdEquipo = new DataGridViewTextBoxColumn();
            colProducto = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            Deposito = new DataGridViewTextBoxColumn();
            colSerie = new DataGridViewTextBoxColumn();
            colCaracteristicas = new DataGridViewTextBoxColumn();
            colCodigo = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(24, 76);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 0;
            lblVerSeparado.Text = "Estado:";
            lblVerSeparado.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Items.AddRange(new object[] { "Todos", "Disponible", "Reservado", "EnPreparacion", "Alquilado", "EnMantenimiento", "FueraDeServicio" });
            cbVerTipos.Location = new Point(78, 72);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(200, 23);
            cbVerTipos.TabIndex = 1;
            cbVerTipos.SelectedIndexChanged += cbVerTipos_SelectedIndexChanged;
            cbVerTipos.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = Color.FromArgb(226, 231, 238);
            btnVolver.Location = new Point(24, 566);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 32);
            btnVolver.TabIndex = 3;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.ForeColor = Color.FromArgb(40, 50, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarEquipo.Location = new Point(134, 566);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(162, 32);
            btnAgregarEquipo.TabIndex = 4;
            btnAgregarEquipo.Text = "&Agregar equipamiento";
            btnAgregarEquipo.UseVisualStyleBackColor = false;
            btnAgregarEquipo.Click += btnAgregarEquipo_Click;
            btnAgregarEquipo.BackColor = Color.FromArgb(28, 100, 175);
            btnAgregarEquipo.ForeColor = Color.White;
            btnAgregarEquipo.FlatStyle = FlatStyle.Flat;
            btnAgregarEquipo.FlatAppearance.BorderSize = 0;
            btnAgregarEquipo.Cursor = Cursors.Hand;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditarDatos.Location = new Point(306, 566);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(181, 32);
            btnEditarDatos.TabIndex = 5;
            btnEditarDatos.Text = "&Editar datos del equipo";
            btnEditarDatos.UseVisualStyleBackColor = false;
            btnEditarDatos.Click += btnEditarDatos_Click;
            btnEditarDatos.BackColor = Color.FromArgb(226, 231, 238);
            btnEditarDatos.ForeColor = Color.FromArgb(40, 50, 70);
            btnEditarDatos.FlatStyle = FlatStyle.Flat;
            btnEditarDatos.FlatAppearance.BorderSize = 0;
            btnEditarDatos.Cursor = Cursors.Hand;
            // 
            // dgvEquipos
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
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = Color.White;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { IdEquipo, colProducto, Marca, Modelo, Estado, Deposito, colSerie, colCaracteristicas, colCodigo, colStock });
            dgvEquipos.Location = new Point(24, 104);
            dgvEquipos.MultiSelect = false;
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.Size = new Size(960, 450);
            dgvEquipos.TabIndex = 2;
            dgvEquipos.AlternatingRowsDefaultCellStyle = estiloAlternas1;
            dgvEquipos.ColumnHeadersDefaultCellStyle = estiloEncabezado1;
            dgvEquipos.DefaultCellStyle = estiloFilas1;
            dgvEquipos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvEquipos.ColumnHeadersHeight = 32;
            dgvEquipos.EnableHeadersVisualStyles = false;
            dgvEquipos.BorderStyle = BorderStyle.None;
            dgvEquipos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEquipos.GridColor = Color.FromArgb(225, 229, 236);
            dgvEquipos.RowHeadersVisible = false;
            dgvEquipos.AllowUserToResizeRows = false;
            dgvEquipos.RowTemplate.Height = 28;
            // 
            // IdEquipo
            // 
            IdEquipo.DataPropertyName = "IdEquipo";
            IdEquipo.HeaderText = "ID";
            IdEquipo.Name = "IdEquipo";
            IdEquipo.ReadOnly = true;
            // 
            // colProducto
            // 
            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.ReadOnly = true;
            // 
            // Marca
            // 
            Marca.DataPropertyName = "Marca";
            Marca.HeaderText = "Marca";
            Marca.Name = "Marca";
            Marca.ReadOnly = true;
            // 
            // Modelo
            // 
            Modelo.DataPropertyName = "Modelo";
            Modelo.HeaderText = "Modelo";
            Modelo.Name = "Modelo";
            Modelo.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // Deposito
            // 
            Deposito.DataPropertyName = "Deposito";
            Deposito.HeaderText = "Deposito";
            Deposito.Name = "Deposito";
            Deposito.ReadOnly = true;
            // 
            // colSerie
            // 
            colSerie.DataPropertyName = "NumeroSerie";
            colSerie.HeaderText = "N° de Serie";
            colSerie.Name = "colSerie";
            colSerie.ReadOnly = true;
            // 
            // colCaracteristicas
            // 
            colCaracteristicas.DataPropertyName = "Caracteristicas";
            colCaracteristicas.HeaderText = "Caracteristicas";
            colCaracteristicas.Name = "colCaracteristicas";
            colCaracteristicas.ReadOnly = true;
            // 
            // colCodigo
            // 
            colCodigo.DataPropertyName = "CodigoInterno";
            colCodigo.HeaderText = "Código interno";
            colCodigo.Name = "colCodigo";
            colCodigo.ReadOnly = true;
            // 
            // colStock
            // 
            colStock.DataPropertyName = "Stock";
            colStock.HeaderText = "Stock";
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 6;
            pnlEncabezado.Controls.Add(lblTitulo);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(87, 25);
            lblTitulo.Text = "Equipos";
            lblTitulo.TabIndex = 0;
            // 
            // FrmListadoEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(btnVolver);
            Controls.Add(dgvEquipos);
            Controls.Add(cbVerTipos);
            Controls.Add(lblVerSeparado);
            Controls.Add(pnlEncabezado);
            Name = "FrmListadoEquipos";
            Text = "Equipos";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
        private Button btnVolver;
        private Button btnAgregarEquipo;
        private Button btnEditarDatos;
        private Button btnActivarEquipo;
        private Button btnDesactivarEquipo;
        private DataGridView dgvEquipos;
        private DataGridViewTextBoxColumn IdEquipo;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn Deposito;
        private DataGridViewTextBoxColumn colSerie;
        private DataGridViewTextBoxColumn colCaracteristicas;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colStock;
        private Panel pnlEncabezado;
        private Label lblTitulo;
    }
}