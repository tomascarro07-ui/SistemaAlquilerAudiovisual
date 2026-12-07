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
            btnActivarEquipo = new Button();
            btnDesactivarEquipo = new Button();
            dgvEquipos = new DataGridView();
            IdEquipo = new DataGridViewTextBoxColumn();
            colProducto = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            Deposito = new DataGridViewTextBoxColumn();
            colSerie = new DataGridViewTextBoxColumn();
            colCodigo = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(618, 12);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 33;
            lblVerSeparado.Text = "Ver:";
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(650, 9);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(170, 23);
            cbVerTipos.TabIndex = 32;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(44, 525);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 31;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarEquipo.Location = new Point(189, 474);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(135, 23);
            btnAgregarEquipo.TabIndex = 30;
            btnAgregarEquipo.Text = "&Agregar equipamiento";
            btnAgregarEquipo.UseVisualStyleBackColor = true;
            btnAgregarEquipo.Click += btnAgregarEquipo_Click;
            // 
            // btnEditarDatos
            // 
            btnEditarDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditarDatos.Location = new Point(44, 474);
            btnEditarDatos.Name = "btnEditarDatos";
            btnEditarDatos.Size = new Size(139, 23);
            btnEditarDatos.TabIndex = 29;
            btnEditarDatos.Text = "&Editar datos del equipo";
            btnEditarDatos.UseVisualStyleBackColor = true;
            // 
            // btnActivarEquipo
            // 
            btnActivarEquipo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnActivarEquipo.Location = new Point(562, 474);
            btnActivarEquipo.Name = "btnActivarEquipo";
            btnActivarEquipo.Size = new Size(126, 23);
            btnActivarEquipo.TabIndex = 28;
            btnActivarEquipo.Text = "&Activar equipo";
            btnActivarEquipo.UseVisualStyleBackColor = true;
            // 
            // btnDesactivarEquipo
            // 
            btnDesactivarEquipo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDesactivarEquipo.Location = new Point(694, 474);
            btnDesactivarEquipo.Name = "btnDesactivarEquipo";
            btnDesactivarEquipo.Size = new Size(126, 23);
            btnDesactivarEquipo.TabIndex = 27;
            btnDesactivarEquipo.Text = "&Desactivar equipo";
            btnDesactivarEquipo.UseVisualStyleBackColor = true;
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = SystemColors.Window;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { IdEquipo, colProducto, Marca, Modelo, Estado, Deposito, colSerie, colCodigo, colStock });
            dgvEquipos.Location = new Point(44, 51);
            dgvEquipos.MultiSelect = false;
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.Size = new Size(776, 417);
            dgvEquipos.TabIndex = 26;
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
            // FrmListadoEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(868, 565);
            Controls.Add(lblVerSeparado);
            Controls.Add(cbVerTipos);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(btnEditarDatos);
            Controls.Add(btnActivarEquipo);
            Controls.Add(btnDesactivarEquipo);
            Controls.Add(dgvEquipos);
            Name = "FrmListadoEquipos";
            Text = "FrmListadoEquipos";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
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
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colStock;
    }
}