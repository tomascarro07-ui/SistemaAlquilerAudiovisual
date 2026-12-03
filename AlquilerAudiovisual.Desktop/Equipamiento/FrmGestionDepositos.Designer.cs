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
            LBL_Title.Location = new Point(252, 58);
            LBL_Title.Name = "LBL_Title";
            LBL_Title.Size = new Size(232, 35);
            LBL_Title.TabIndex = 0;
            LBL_Title.Text = "Registrar Depositos";
            // 
            // LBL_ID
            // 
            LBL_ID.AutoSize = true;
            LBL_ID.Location = new Point(166, 157);
            LBL_ID.Name = "LBL_ID";
            LBL_ID.Size = new Size(89, 20);
            LBL_ID.TabIndex = 1;
            LBL_ID.Text = "Deposito ID";
            // 
            // LBL_NombreDeposito
            // 
            LBL_NombreDeposito.AutoSize = true;
            LBL_NombreDeposito.Location = new Point(101, 217);
            LBL_NombreDeposito.Name = "LBL_NombreDeposito";
            LBL_NombreDeposito.Size = new Size(154, 20);
            LBL_NombreDeposito.TabIndex = 2;
            LBL_NombreDeposito.Text = "Nombre del Deposito";
            // 
            // LBL_Deposito
            // 
            LBL_Deposito.AutoSize = true;
            LBL_Deposito.Location = new Point(183, 275);
            LBL_Deposito.Name = "LBL_Deposito";
            LBL_Deposito.Size = new Size(72, 20);
            LBL_Deposito.TabIndex = 3;
            LBL_Deposito.Text = "Direccion";
            // 
            // TXT_IdDeposito
            // 
            TXT_IdDeposito.Location = new Point(285, 154);
            TXT_IdDeposito.Name = "TXT_IdDeposito";
            TXT_IdDeposito.ReadOnly = true;
            TXT_IdDeposito.Size = new Size(81, 27);
            TXT_IdDeposito.TabIndex = 4;
            TXT_IdDeposito.TabStop = false;
            // 
            // TXT_NombreDeposito
            // 
            TXT_NombreDeposito.Location = new Point(285, 214);
            TXT_NombreDeposito.Name = "TXT_NombreDeposito";
            TXT_NombreDeposito.PlaceholderText = "Las Rosas";
            TXT_NombreDeposito.Size = new Size(211, 27);
            TXT_NombreDeposito.TabIndex = 5;
            // 
            // TXT_DireccionDeposito
            // 
            TXT_DireccionDeposito.Location = new Point(285, 272);
            TXT_DireccionDeposito.Name = "TXT_DireccionDeposito";
            TXT_DireccionDeposito.PlaceholderText = "Las Malvinas";
            TXT_DireccionDeposito.Size = new Size(211, 27);
            TXT_DireccionDeposito.TabIndex = 6;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { TSMI_Atras });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(739, 28);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(57, 24);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // BTN_AgregarDeposito
            // 
            BTN_AgregarDeposito.BackColor = SystemColors.ActiveCaption;
            BTN_AgregarDeposito.Location = new Point(550, 180);
            BTN_AgregarDeposito.Name = "BTN_AgregarDeposito";
            BTN_AgregarDeposito.Size = new Size(103, 34);
            BTN_AgregarDeposito.TabIndex = 8;
            BTN_AgregarDeposito.Text = "&Agegar";
            BTN_AgregarDeposito.UseVisualStyleBackColor = false;
            BTN_AgregarDeposito.Click += BTN_AgregarDeposito_Click;
            // 
            // BTN_EliminarDireccion
            // 
            BTN_EliminarDireccion.BackColor = Color.IndianRed;
            BTN_EliminarDireccion.Enabled = false;
            BTN_EliminarDireccion.Location = new Point(550, 247);
            BTN_EliminarDireccion.Name = "BTN_EliminarDireccion";
            BTN_EliminarDireccion.Size = new Size(103, 34);
            BTN_EliminarDireccion.TabIndex = 9;
            BTN_EliminarDireccion.Text = "&Eliminar";
            BTN_EliminarDireccion.UseVisualStyleBackColor = false;
            BTN_EliminarDireccion.Click += BTN_Cancelar_Click;
            // 
            // DGV_ListaDepositos
            // 
            DGV_ListaDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_ListaDepositos.Location = new Point(12, 371);
            DGV_ListaDepositos.Name = "DGV_ListaDepositos";
            DGV_ListaDepositos.RowHeadersWidth = 51;
            DGV_ListaDepositos.Size = new Size(715, 252);
            DGV_ListaDepositos.TabIndex = 10;
            DGV_ListaDepositos.CellClick += DGV_ListaDepositos_CellClick;
            // 
            // LBL_ListaDepositos
            // 
            LBL_ListaDepositos.AutoSize = true;
            LBL_ListaDepositos.Location = new Point(12, 346);
            LBL_ListaDepositos.Name = "LBL_ListaDepositos";
            LBL_ListaDepositos.Size = new Size(131, 20);
            LBL_ListaDepositos.TabIndex = 11;
            LBL_ListaDepositos.Text = "Lista de Depositos";
            // 
            // FrmGestionDepositos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(739, 635);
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
            Name = "FrmGestionDepositos";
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