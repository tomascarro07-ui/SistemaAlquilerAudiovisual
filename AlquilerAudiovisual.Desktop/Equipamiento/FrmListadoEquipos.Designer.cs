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
            menuStrip1 = new MenuStrip();
            TSMI_Atras = new ToolStripMenuItem();
            TSMI_AgregarEquipo = new ToolStripMenuItem();
            DGV_ListadoEquipos = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListadoEquipos).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { TSMI_Atras, TSMI_AgregarEquipo });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1019, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(57, 24);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // TSMI_AgregarEquipo
            // 
            TSMI_AgregarEquipo.Name = "TSMI_AgregarEquipo";
            TSMI_AgregarEquipo.Size = new Size(128, 24);
            TSMI_AgregarEquipo.Text = "Agregar &Equipo";
            TSMI_AgregarEquipo.Click += TSMI_AgregarEquipo_Click;
            // 
            // DGV_ListadoEquipos
            // 
            DGV_ListadoEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_ListadoEquipos.Dock = DockStyle.Fill;
            DGV_ListadoEquipos.Location = new Point(0, 28);
            DGV_ListadoEquipos.Name = "DGV_ListadoEquipos";
            DGV_ListadoEquipos.RowHeadersWidth = 51;
            DGV_ListadoEquipos.Size = new Size(1019, 567);
            DGV_ListadoEquipos.TabIndex = 1;
            // 
            // FrmListadoEquipos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1019, 595);
            Controls.Add(DGV_ListadoEquipos);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmListadoEquipos";
            Text = "Listado de Equipos";
            WindowState = FormWindowState.Minimized;
            Load += FrmListadoEquipos_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListadoEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem TSMI_Atras;
        private DataGridView DGV_ListadoEquipos;
        private ToolStripMenuItem TSMI_AgregarEquipo;
    }
}