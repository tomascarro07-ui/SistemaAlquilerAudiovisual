namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmGestionDepositos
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
            LBL_ID = new Label();
            LBL_NombreDeposito = new Label();
            LBL_Deposito = new Label();
            TXT_IdDeposito = new TextBox();
            TXT_NombreDeposito = new TextBox();
            TXT_DireccionDeposito = new TextBox();
            menuStrip1 = new MenuStrip();
            TSMI_Atras = new ToolStripMenuItem();
            BTN_AgregarDeposito = new Button();
            BTN_EliminarDireccion = new Button();
            DGV_ListaDepositos = new DataGridView();
            LBL_ListaDepositos = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListaDepositos).BeginInit();
            SuspendLayout();
            // 
            // LBL_Title
            // 
            LBL_Title.AutoSize = true;
            LBL_Title.Font = new Font("Segoe UI", 15F);
            LBL_Title.Location = new Point(220, 44);
            LBL_Title.Name = "LBL_Title";
            LBL_Title.Size = new Size(182, 28);
            LBL_Title.TabIndex = 0;
            LBL_Title.Text = "Registrar Depositos";
            // 
            // LBL_ID
            // 
            LBL_ID.AutoSize = true;
            LBL_ID.Location = new Point(145, 118);
            LBL_ID.Name = "LBL_ID";
            LBL_ID.Size = new Size(68, 15);
            LBL_ID.TabIndex = 1;
            LBL_ID.Text = "Deposito ID";
            // 
            // LBL_NombreDeposito
            // 
            LBL_NombreDeposito.AutoSize = true;
            LBL_NombreDeposito.Location = new Point(88, 163);
            LBL_NombreDeposito.Name = "LBL_NombreDeposito";
            LBL_NombreDeposito.Size = new Size(120, 15);
            LBL_NombreDeposito.TabIndex = 2;
            LBL_NombreDeposito.Text = "Nombre del Deposito";
            // 
            // LBL_Deposito
            // 
            LBL_Deposito.AutoSize = true;
            LBL_Deposito.Location = new Point(160, 206);
            LBL_Deposito.Name = "LBL_Deposito";
            LBL_Deposito.Size = new Size(57, 15);
            LBL_Deposito.TabIndex = 3;
            LBL_Deposito.Text = "Direccion";
            // 
            // TXT_IdDeposito
            // 
            TXT_IdDeposito.Location = new Point(249, 116);
            TXT_IdDeposito.Margin = new Padding(3, 2, 3, 2);
            TXT_IdDeposito.Name = "TXT_IdDeposito";
            TXT_IdDeposito.ReadOnly = true;
            TXT_IdDeposito.Size = new Size(71, 23);
            TXT_IdDeposito.TabIndex = 4;
            TXT_IdDeposito.TabStop = false;
            // 
            // TXT_NombreDeposito
            // 
            TXT_NombreDeposito.Location = new Point(249, 160);
            TXT_NombreDeposito.Margin = new Padding(3, 2, 3, 2);
            TXT_NombreDeposito.Name = "TXT_NombreDeposito";
            TXT_NombreDeposito.PlaceholderText = "Las Rosas";
            TXT_NombreDeposito.Size = new Size(185, 23);
            TXT_NombreDeposito.TabIndex = 5;
            // 
            // TXT_DireccionDeposito
            // 
            TXT_DireccionDeposito.Location = new Point(249, 204);
            TXT_DireccionDeposito.Margin = new Padding(3, 2, 3, 2);
            TXT_DireccionDeposito.Name = "TXT_DireccionDeposito";
            TXT_DireccionDeposito.PlaceholderText = "Las Malvinas";
            TXT_DireccionDeposito.Size = new Size(185, 23);
            TXT_DireccionDeposito.TabIndex = 6;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { TSMI_Atras });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(647, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(46, 20);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // BTN_AgregarDeposito
            // 
            BTN_AgregarDeposito.BackColor = SystemColors.ActiveCaption;
            BTN_AgregarDeposito.Location = new Point(481, 135);
            BTN_AgregarDeposito.Margin = new Padding(3, 2, 3, 2);
            BTN_AgregarDeposito.Name = "BTN_AgregarDeposito";
            BTN_AgregarDeposito.Size = new Size(90, 26);
            BTN_AgregarDeposito.TabIndex = 8;
            BTN_AgregarDeposito.Text = "&Agegar";
            BTN_AgregarDeposito.UseVisualStyleBackColor = false;
            BTN_AgregarDeposito.Click += BTN_AgregarDeposito_Click;
            // 
            // BTN_EliminarDireccion
            // 
            BTN_EliminarDireccion.BackColor = Color.IndianRed;
            BTN_EliminarDireccion.Enabled = false;
            BTN_EliminarDireccion.Location = new Point(481, 185);
            BTN_EliminarDireccion.Margin = new Padding(3, 2, 3, 2);
            BTN_EliminarDireccion.Name = "BTN_EliminarDireccion";
            BTN_EliminarDireccion.Size = new Size(90, 26);
            BTN_EliminarDireccion.TabIndex = 9;
            BTN_EliminarDireccion.Text = "&Eliminar";
            BTN_EliminarDireccion.UseVisualStyleBackColor = false;
            BTN_EliminarDireccion.Click += BTN_Cancelar_Click;
            // 
            // DGV_ListaDepositos
            // 
            DGV_ListaDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_ListaDepositos.Location = new Point(10, 278);
            DGV_ListaDepositos.Margin = new Padding(3, 2, 3, 2);
            DGV_ListaDepositos.Name = "DGV_ListaDepositos";
            DGV_ListaDepositos.RowHeadersWidth = 51;
            DGV_ListaDepositos.Size = new Size(626, 189);
            DGV_ListaDepositos.TabIndex = 10;
            DGV_ListaDepositos.CellClick += DGV_ListaDepositos_CellClick;
            // 
            // LBL_ListaDepositos
            // 
            LBL_ListaDepositos.AutoSize = true;
            LBL_ListaDepositos.Location = new Point(10, 260);
            LBL_ListaDepositos.Name = "LBL_ListaDepositos";
            LBL_ListaDepositos.Size = new Size(102, 15);
            LBL_ListaDepositos.TabIndex = 11;
            LBL_ListaDepositos.Text = "Lista de Depositos";
            // 
            // FrmGestionDepositos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(647, 476);
            Controls.Add(LBL_ListaDepositos);
            Controls.Add(DGV_ListaDepositos);
            Controls.Add(BTN_EliminarDireccion);
            Controls.Add(BTN_AgregarDeposito);
            Controls.Add(TXT_DireccionDeposito);
            Controls.Add(TXT_NombreDeposito);
            Controls.Add(TXT_IdDeposito);
            Controls.Add(LBL_Deposito);
            Controls.Add(LBL_NombreDeposito);
            Controls.Add(LBL_ID);
            Controls.Add(LBL_Title);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmGestionDepositos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Depositos";
            Load += FrmGestionDepositos_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_ListaDepositos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LBL_Title;
        private Label LBL_ID;
        private Label LBL_NombreDeposito;
        private Label LBL_Deposito;
        private TextBox TXT_IdDeposito;
        private TextBox TXT_NombreDeposito;
        private TextBox TXT_DireccionDeposito;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem TSMI_Atras;
        private Button BTN_AgregarDeposito;
        private Button BTN_EliminarDireccion;
        private DataGridView DGV_ListaDepositos;
        private Label LBL_ListaDepositos;
    }
}