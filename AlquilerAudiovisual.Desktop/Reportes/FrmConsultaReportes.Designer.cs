namespace AlquilerAudiovisual.Desktop.Reportes
{
    partial class FrmConsultaReportes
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
            cbReporte = new ComboBox();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            btnConsultar = new Button();
            btnLimpiar = new Button();
            dgvResultados = new DataGridView();
            btnVolver = new Button();
            lblReporte = new Label();
            lblDesde = new Label();
            lblHasta = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // cbReporte
            // 
            cbReporte.FormattingEnabled = true;
            cbReporte.Location = new Point(112, 37);
            cbReporte.Name = "cbReporte";
            cbReporte.Size = new Size(203, 23);
            cbReporte.TabIndex = 0;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(115, 83);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(200, 23);
            dtpDesde.TabIndex = 1;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(492, 83);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(200, 23);
            dtpHasta.TabIndex = 2;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(60, 123);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 3;
            btnConsultar.Text = "&Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += button1_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(141, 123);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = SystemColors.ButtonFace;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(27, 163);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.Size = new Size(729, 242);
            dgvResultados.TabIndex = 5;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(27, 415);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // lblReporte
            // 
            lblReporte.AutoSize = true;
            lblReporte.Location = new Point(55, 40);
            lblReporte.Name = "lblReporte";
            lblReporte.Size = new Size(51, 15);
            lblReporte.TabIndex = 7;
            lblReporte.Text = "Reporte:";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(58, 87);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(42, 15);
            lblDesde.TabIndex = 8;
            lblDesde.Text = "Desde:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(446, 87);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(40, 15);
            lblHasta.TabIndex = 9;
            lblHasta.Text = "Hasta:";
            // 
            // FrmConsultaReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblHasta);
            Controls.Add(lblDesde);
            Controls.Add(lblReporte);
            Controls.Add(btnVolver);
            Controls.Add(dgvResultados);
            Controls.Add(btnLimpiar);
            Controls.Add(btnConsultar);
            Controls.Add(dtpHasta);
            Controls.Add(dtpDesde);
            Controls.Add(cbReporte);
            Name = "FrmConsultaReportes";
            Text = "FrmConsultaReportes";
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbReporte;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Button btnConsultar;
        private Button btnLimpiar;
        private DataGridView dgvResultados;
        private Button btnVolver;
        private Label lblReporte;
        private Label lblDesde;
        private Label lblHasta;
    }
}