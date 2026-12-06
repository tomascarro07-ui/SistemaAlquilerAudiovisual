namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmGestionTiposEquipamiento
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
            LBL_Title = new Label();
            LBL_Nombre = new Label();
            LBL_Descripcion = new Label();
            TXT_Nombre = new TextBox();
            TXT_Descripcion = new TextBox();
            MS_Menu = new MenuStrip();
            TSMI_Atras = new ToolStripMenuItem();
            BTN_Agreagar = new Button();
            BTN_Cancelar = new Button();
            DGV_TipoEquipamientos = new DataGridView();
            LBL_TipoEquipamientos = new Label();
            MS_Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_TipoEquipamientos).BeginInit();
            SuspendLayout();
            // 
            // LBL_Title
            // 
            LBL_Title.AutoSize = true;
            LBL_Title.Font = new Font("Segoe UI", 15F);
            LBL_Title.Location = new Point(94, 37);
            LBL_Title.Name = "LBL_Title";
            LBL_Title.Size = new Size(281, 28);
            LBL_Title.TabIndex = 0;
            LBL_Title.Text = "Agregar Tipo de Equipamineto";
            // 
            // LBL_Nombre
            // 
            LBL_Nombre.AutoSize = true;
            LBL_Nombre.Location = new Point(59, 104);
            LBL_Nombre.Name = "LBL_Nombre";
            LBL_Nombre.Size = new Size(51, 15);
            LBL_Nombre.TabIndex = 1;
            LBL_Nombre.Text = "Nombre";
            // 
            // LBL_Descripcion
            // 
            LBL_Descripcion.AutoSize = true;
            LBL_Descripcion.Location = new Point(38, 159);
            LBL_Descripcion.Name = "LBL_Descripcion";
            LBL_Descripcion.Size = new Size(69, 15);
            LBL_Descripcion.TabIndex = 2;
            LBL_Descripcion.Text = "Descripcion";
            // 
            // TXT_Nombre
            // 
            TXT_Nombre.Location = new Point(158, 104);
            TXT_Nombre.Margin = new Padding(3, 2, 3, 2);
            TXT_Nombre.Name = "TXT_Nombre";
            TXT_Nombre.Size = new Size(220, 23);
            TXT_Nombre.TabIndex = 3;
            // 
            // TXT_Descripcion
            // 
            TXT_Descripcion.Location = new Point(158, 159);
            TXT_Descripcion.Margin = new Padding(3, 2, 3, 2);
            TXT_Descripcion.Multiline = true;
            TXT_Descripcion.Name = "TXT_Descripcion";
            TXT_Descripcion.Size = new Size(220, 107);
            TXT_Descripcion.TabIndex = 4;
            // 
            // MS_Menu
            // 
            MS_Menu.ImageScalingSize = new Size(20, 20);
            MS_Menu.Items.AddRange(new ToolStripItem[] { TSMI_Atras });
            MS_Menu.Location = new Point(0, 0);
            MS_Menu.Name = "MS_Menu";
            MS_Menu.Padding = new Padding(5, 2, 0, 2);
            MS_Menu.Size = new Size(1003, 24);
            MS_Menu.TabIndex = 5;
            MS_Menu.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(46, 20);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // BTN_Agreagar
            // 
            BTN_Agreagar.BackColor = SystemColors.ActiveCaption;
            BTN_Agreagar.Location = new Point(289, 295);
            BTN_Agreagar.Margin = new Padding(3, 2, 3, 2);
            BTN_Agreagar.Name = "BTN_Agreagar";
            BTN_Agreagar.Size = new Size(89, 26);
            BTN_Agreagar.TabIndex = 6;
            BTN_Agreagar.Text = "&Agregar";
            BTN_Agreagar.UseVisualStyleBackColor = false;
            BTN_Agreagar.Click += BTN_Agreagar_Click;
            // 
            // BTN_Cancelar
            // 
            BTN_Cancelar.BackColor = Color.IndianRed;
            BTN_Cancelar.Location = new Point(94, 295);
            BTN_Cancelar.Margin = new Padding(3, 2, 3, 2);
            BTN_Cancelar.Name = "BTN_Cancelar";
            BTN_Cancelar.Size = new Size(89, 26);
            BTN_Cancelar.TabIndex = 7;
            BTN_Cancelar.Text = "&Cancelar";
            BTN_Cancelar.UseVisualStyleBackColor = false;
            BTN_Cancelar.Click += BTN_Cancelar_Click;
            // 
            // DGV_TipoEquipamientos
            // 
            DGV_TipoEquipamientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_TipoEquipamientos.Location = new Point(480, 104);
            DGV_TipoEquipamientos.Margin = new Padding(3, 2, 3, 2);
            DGV_TipoEquipamientos.Name = "DGV_TipoEquipamientos";
            DGV_TipoEquipamientos.RowHeadersWidth = 51;
            DGV_TipoEquipamientos.Size = new Size(481, 160);
            DGV_TipoEquipamientos.TabIndex = 8;
            // 
            // LBL_TipoEquipamientos
            // 
            LBL_TipoEquipamientos.AutoSize = true;
            LBL_TipoEquipamientos.Location = new Point(480, 87);
            LBL_TipoEquipamientos.Name = "LBL_TipoEquipamientos";
            LBL_TipoEquipamientos.Size = new Size(172, 15);
            LBL_TipoEquipamientos.TabIndex = 9;
            LBL_TipoEquipamientos.Text = "Lista de Tipo de Equipamientos";
            // 
            // FrmGestionTiposEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1003, 372);
            Controls.Add(LBL_TipoEquipamientos);
            Controls.Add(DGV_TipoEquipamientos);
            Controls.Add(BTN_Cancelar);
            Controls.Add(BTN_Agreagar);
            Controls.Add(TXT_Descripcion);
            Controls.Add(TXT_Nombre);
            Controls.Add(LBL_Descripcion);
            Controls.Add(LBL_Nombre);
            Controls.Add(LBL_Title);
            Controls.Add(MS_Menu);
            MainMenuStrip = MS_Menu;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmGestionTiposEquipamiento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion Tipos Equipamiento";
            Load += FrmGestionTiposEquipamiento_Load;
            MS_Menu.ResumeLayout(false);
            MS_Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_TipoEquipamientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LBL_Title;
        private Label LBL_Nombre;
        private Label LBL_Descripcion;
        private TextBox TXT_Nombre;
        private TextBox TXT_Descripcion;
        private MenuStrip MS_Menu;
        private ToolStripMenuItem TSMI_Atras;
        private Button BTN_Agreagar;
        private Button BTN_Cancelar;
        private DataGridView DGV_TipoEquipamientos;
        private Label LBL_TipoEquipamientos;
    }
}