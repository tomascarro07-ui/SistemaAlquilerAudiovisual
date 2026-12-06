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
            MS_Menu = new MenuStrip();
            TSMI_Atras = new ToolStripMenuItem();
            TSMI_AgregarEquipo = new ToolStripMenuItem();
            DGV_ListadoEquipos = new DataGridView();
            MS_Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListadoEquipos).BeginInit();
            SuspendLayout();
            // 
            // MS_Menu
            // 
            MS_Menu.ImageScalingSize = new Size(20, 20);
            MS_Menu.Items.AddRange(new ToolStripItem[] { TSMI_Atras, TSMI_AgregarEquipo });
            MS_Menu.Location = new Point(0, 0);
            MS_Menu.Name = "MS_Menu";
            MS_Menu.Padding = new Padding(5, 2, 0, 2);
            MS_Menu.Size = new Size(707, 24);
            MS_Menu.TabIndex = 0;
            MS_Menu.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(46, 20);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // TSMI_AgregarEquipo
            // 
            TSMI_AgregarEquipo.Name = "TSMI_AgregarEquipo";
            TSMI_AgregarEquipo.Size = new Size(105, 20);
            TSMI_AgregarEquipo.Text = "&Registrar Equipo";
            TSMI_AgregarEquipo.Click += TSMI_AgregarEquipo_Click;
            // 
            // DGV_ListadoEquipos
            // 
            DGV_ListadoEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_ListadoEquipos.Location = new Point(0, 26);
            DGV_ListadoEquipos.Margin = new Padding(3, 2, 3, 2);
            DGV_ListadoEquipos.Name = "DGV_ListadoEquipos";
            DGV_ListadoEquipos.RowHeadersWidth = 51;
            DGV_ListadoEquipos.Size = new Size(707, 367);
            DGV_ListadoEquipos.TabIndex = 1;
            // 
            // FrmListadoEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(707, 489);
            Controls.Add(DGV_ListadoEquipos);
            Controls.Add(MS_Menu);
            MainMenuStrip = MS_Menu;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmListadoEquipos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listado de Equipos";
            Load += FrmListadoEquipos_Load;
            MS_Menu.ResumeLayout(false);
            MS_Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListadoEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MS_Menu;
        private ToolStripMenuItem TSMI_Atras;
        private DataGridView DGV_ListadoEquipos;
        private ToolStripMenuItem TSMI_AgregarEquipo;
    }
}