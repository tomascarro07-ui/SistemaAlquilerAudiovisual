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
            DGV_ListadoEquipos = new DataGridView();
            BTN_Modificar = new Button();
            BTN_Eliminar = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListadoEquipos).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { TSMI_Atras });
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
            // DGV_ListadoEquipos
            // 
            DGV_ListadoEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_ListadoEquipos.Location = new Point(0, 31);
            DGV_ListadoEquipos.Name = "DGV_ListadoEquipos";
            DGV_ListadoEquipos.RowHeadersWidth = 51;
            DGV_ListadoEquipos.Size = new Size(1019, 480);
            DGV_ListadoEquipos.TabIndex = 1;
            // 
            // BTN_Modificar
            // 
            BTN_Modificar.BackColor = SystemColors.ActiveCaption;
            BTN_Modificar.Location = new Point(876, 536);
            BTN_Modificar.Name = "BTN_Modificar";
            BTN_Modificar.Size = new Size(106, 38);
            BTN_Modificar.TabIndex = 2;
            BTN_Modificar.Text = "&Modificar";
            BTN_Modificar.UseVisualStyleBackColor = false;
            BTN_Modificar.Click += BTN_Modificar_Click;
            // 
            // BTN_Eliminar
            // 
            BTN_Eliminar.BackColor = Color.IndianRed;
            BTN_Eliminar.Location = new Point(729, 536);
            BTN_Eliminar.Name = "BTN_Eliminar";
            BTN_Eliminar.Size = new Size(106, 38);
            BTN_Eliminar.TabIndex = 3;
            BTN_Eliminar.Text = "&Eliminar";
            BTN_Eliminar.UseVisualStyleBackColor = false;
            BTN_Eliminar.Click += BTN_Eliminar_Click;
            // 
            // FrmListadoEquipos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1019, 595);
            Controls.Add(BTN_Eliminar);
            Controls.Add(BTN_Modificar);
            Controls.Add(DGV_ListadoEquipos);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmListadoEquipos";
            Text = "Listado de Equipos";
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
        private Button BTN_Modificar;
        private Button BTN_Eliminar;
    }
}