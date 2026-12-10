namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmCambioEstadoEquipo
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
            dgvEquipos = new DataGridView();
            IdEquipo = new DataGridViewTextBoxColumn();
            TipoEquipamiento = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            cbEstado = new ComboBox();
            lblNuevoEstado = new Label();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            btnCambiarEstado = new Button();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            DataGridViewCellStyle estiloEncabezado1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloFilas1 = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas1 = new DataGridViewCellStyle();
            pnlTarjeta = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlTarjeta.SuspendLayout();
            SuspendLayout();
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
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = Color.White;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { IdEquipo, TipoEquipamiento, Marca, Modelo, Estado });
            dgvEquipos.Location = new Point(24, 72);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.Size = new Size(960, 250);
            dgvEquipos.TabIndex = 0;
            dgvEquipos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.MultiSelect = false;
            dgvEquipos.ReadOnly = true;
            // 
            // IdEquipo
            // 
            IdEquipo.DataPropertyName = "IdEquipo";
            IdEquipo.HeaderText = "ID";
            IdEquipo.Name = "IdEquipo";
            // 
            // TipoEquipamiento
            // 
            TipoEquipamiento.DataPropertyName = "TipoEquipamiento";
            TipoEquipamiento.HeaderText = "Tipo";
            TipoEquipamiento.Name = "TipoEquipamiento";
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
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado actual";
            Estado.Name = "Estado";
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Location = new Point(20, 36);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(260, 23);
            cbEstado.TabIndex = 1;
            // 
            // lblNuevoEstado
            // 
            lblNuevoEstado.AutoSize = true;
            lblNuevoEstado.Location = new Point(20, 16);
            lblNuevoEstado.Name = "lblNuevoEstado";
            lblNuevoEstado.Size = new Size(83, 15);
            lblNuevoEstado.TabIndex = 0;
            lblNuevoEstado.Text = "Nuevo estado:";
            lblNuevoEstado.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(20, 96);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(920, 64);
            txtObservaciones.TabIndex = 3;
            txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(20, 76);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(87, 15);
            lblObservaciones.TabIndex = 2;
            lblObservaciones.Text = "Observaciones:";
            lblObservaciones.ForeColor = Color.FromArgb(70, 80, 98);
            // 
            // btnCambiarEstado
            // 
            btnCambiarEstado.Location = new Point(817, 176);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(123, 32);
            btnCambiarEstado.TabIndex = 4;
            btnCambiarEstado.Text = "&Cambiar estado";
            btnCambiarEstado.UseVisualStyleBackColor = false;
            btnCambiarEstado.Click += btnCambiarEstado_Click;
            btnCambiarEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCambiarEstado.BackColor = Color.FromArgb(28, 100, 175);
            btnCambiarEstado.ForeColor = Color.White;
            btnCambiarEstado.FlatStyle = FlatStyle.Flat;
            btnCambiarEstado.FlatAppearance.BorderSize = 0;
            btnCambiarEstado.Cursor = Cursors.Hand;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(24, 48, 92);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1008, 56);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.TabIndex = 2;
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
            lblTitulo.Text = "Cambio de estado de equipos";
            lblTitulo.TabIndex = 0;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.FromArgb(255, 255, 255);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(960, 224);
            pnlTarjeta.Location = new Point(24, 338);
            pnlTarjeta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTarjeta.TabIndex = 1;
            pnlTarjeta.Controls.Add(btnCambiarEstado);
            pnlTarjeta.Controls.Add(txtObservaciones);
            pnlTarjeta.Controls.Add(lblObservaciones);
            pnlTarjeta.Controls.Add(cbEstado);
            pnlTarjeta.Controls.Add(lblNuevoEstado);
            // 
            // FrmCambioEstadoEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(1008, 622);
            Controls.Add(pnlTarjeta);
            Controls.Add(dgvEquipos);
            Controls.Add(pnlEncabezado);
            Name = "FrmCambioEstadoEquipo";
            Text = "Cambio de estado de equipos";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlTarjeta.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEquipos;
        private DataGridViewTextBoxColumn IdEquipo;
        private DataGridViewTextBoxColumn TipoEquipamiento;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Estado;
        private ComboBox cbEstado;
        private Label lblNuevoEstado;
        private TextBox txtObservaciones;
        private Label lblObservaciones;
        private Button btnCambiarEstado;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlTarjeta;
    }
}