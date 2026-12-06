namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmRegistroEquipos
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
            Txt_Marca = new TextBox();
            Txt_Modelo = new TextBox();
            Txt_Descripcion = new TextBox();
            Lbl_Marca = new Label();
            Lbl_Modelo = new Label();
            Lbl_Descripcion = new Label();
            Lbl_Estado = new Label();
            Lbl_Caracteristicas = new Label();
            Lbl_Deposito = new Label();
            Lbl_Titulo = new Label();
            Btn_AgregarEquipo = new Button();
            Btn_Cancelar = new Button();
            MS_Menu = new MenuStrip();
            TSMI_Atras = new ToolStripMenuItem();
            TSMI_LimpiarControles = new ToolStripMenuItem();
            TSMI_ListarEquipos = new ToolStripMenuItem();
            TSMI_Deposito = new ToolStripMenuItem();
            TSMI_TipoEquipamiento = new ToolStripMenuItem();
            TSMI_CambioEstado = new ToolStripMenuItem();
            CMB_Estado = new ComboBox();
            CMB_Deposito = new ComboBox();
            DGV_Caracteristicas = new DataGridView();
            Lbl_Stock = new Label();
            NUD_Stock = new NumericUpDown();
            RB_Identificable = new RadioButton();
            RD_PorCantidad = new RadioButton();
            Txt_IdEquipo = new TextBox();
            Lbl_IdEquipo = new Label();
            Lbl_NSerie = new Label();
            Txt_NumeroSerie = new TextBox();
            LBL_Text = new Label();
            CMB_TipoEquipamiento = new ComboBox();
            Lbl_TipoEquipamiento = new Label();
            LBL_NombreCaracteristica = new Label();
            TXT_NombreCaracteristica = new TextBox();
            LBL_Valor = new Label();
            TXT_ValorCaracteristica = new TextBox();
            BTN_AgregarCaracteristica = new Button();
            BTN_QuitarCaracteristica = new Button();
            MS_Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_Caracteristicas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Stock).BeginInit();
            SuspendLayout();
            // 
            // Txt_Marca
            // 
            Txt_Marca.Location = new Point(144, 94);
            Txt_Marca.Margin = new Padding(3, 2, 3, 2);
            Txt_Marca.Name = "Txt_Marca";
            Txt_Marca.Size = new Size(174, 23);
            Txt_Marca.TabIndex = 1;
            // 
            // Txt_Modelo
            // 
            Txt_Modelo.Location = new Point(144, 136);
            Txt_Modelo.Margin = new Padding(3, 2, 3, 2);
            Txt_Modelo.Name = "Txt_Modelo";
            Txt_Modelo.Size = new Size(174, 23);
            Txt_Modelo.TabIndex = 2;
            // 
            // Txt_Descripcion
            // 
            Txt_Descripcion.Location = new Point(144, 180);
            Txt_Descripcion.Margin = new Padding(3, 2, 3, 2);
            Txt_Descripcion.Name = "Txt_Descripcion";
            Txt_Descripcion.Size = new Size(174, 23);
            Txt_Descripcion.TabIndex = 3;
            // 
            // Lbl_Marca
            // 
            Lbl_Marca.AutoSize = true;
            Lbl_Marca.Location = new Point(52, 94);
            Lbl_Marca.Name = "Lbl_Marca";
            Lbl_Marca.Size = new Size(40, 15);
            Lbl_Marca.TabIndex = 9;
            Lbl_Marca.Text = "Marca";
            // 
            // Lbl_Modelo
            // 
            Lbl_Modelo.AutoSize = true;
            Lbl_Modelo.Location = new Point(43, 136);
            Lbl_Modelo.Name = "Lbl_Modelo";
            Lbl_Modelo.Size = new Size(48, 15);
            Lbl_Modelo.TabIndex = 10;
            Lbl_Modelo.Text = "Modelo";
            // 
            // Lbl_Descripcion
            // 
            Lbl_Descripcion.AutoSize = true;
            Lbl_Descripcion.Location = new Point(20, 180);
            Lbl_Descripcion.Name = "Lbl_Descripcion";
            Lbl_Descripcion.Size = new Size(69, 15);
            Lbl_Descripcion.TabIndex = 11;
            Lbl_Descripcion.Text = "Descripción";
            // 
            // Lbl_Estado
            // 
            Lbl_Estado.AutoSize = true;
            Lbl_Estado.Location = new Point(49, 230);
            Lbl_Estado.Name = "Lbl_Estado";
            Lbl_Estado.Size = new Size(42, 15);
            Lbl_Estado.TabIndex = 12;
            Lbl_Estado.Text = "Estado";
            // 
            // Lbl_Caracteristicas
            // 
            Lbl_Caracteristicas.AutoSize = true;
            Lbl_Caracteristicas.Font = new Font("Segoe UI", 11F);
            Lbl_Caracteristicas.Location = new Point(20, 342);
            Lbl_Caracteristicas.Name = "Lbl_Caracteristicas";
            Lbl_Caracteristicas.Size = new Size(104, 20);
            Lbl_Caracteristicas.TabIndex = 13;
            Lbl_Caracteristicas.Text = "Caracteristicas";
            // 
            // Lbl_Deposito
            // 
            Lbl_Deposito.AutoSize = true;
            Lbl_Deposito.Location = new Point(404, 94);
            Lbl_Deposito.Name = "Lbl_Deposito";
            Lbl_Deposito.Size = new Size(54, 15);
            Lbl_Deposito.TabIndex = 15;
            Lbl_Deposito.Text = "Deposito";
            // 
            // Lbl_Titulo
            // 
            Lbl_Titulo.AutoSize = true;
            Lbl_Titulo.Font = new Font("Segoe UI", 15F);
            Lbl_Titulo.Location = new Point(292, 38);
            Lbl_Titulo.Name = "Lbl_Titulo";
            Lbl_Titulo.Size = new Size(156, 28);
            Lbl_Titulo.TabIndex = 16;
            Lbl_Titulo.Text = "Registrar Equipo";
            // 
            // Btn_AgregarEquipo
            // 
            Btn_AgregarEquipo.BackColor = SystemColors.ActiveCaption;
            Btn_AgregarEquipo.Location = new Point(380, 585);
            Btn_AgregarEquipo.Margin = new Padding(3, 2, 3, 2);
            Btn_AgregarEquipo.Name = "Btn_AgregarEquipo";
            Btn_AgregarEquipo.Size = new Size(119, 33);
            Btn_AgregarEquipo.TabIndex = 17;
            Btn_AgregarEquipo.Text = "&Agregar Equipo";
            Btn_AgregarEquipo.UseVisualStyleBackColor = false;
            Btn_AgregarEquipo.Click += Btn_AgregarEquipo_Click;
            // 
            // Btn_Cancelar
            // 
            Btn_Cancelar.BackColor = Color.IndianRed;
            Btn_Cancelar.Location = new Point(198, 585);
            Btn_Cancelar.Margin = new Padding(3, 2, 3, 2);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.Size = new Size(119, 33);
            Btn_Cancelar.TabIndex = 18;
            Btn_Cancelar.Text = "&Cancelar";
            Btn_Cancelar.UseVisualStyleBackColor = false;
            Btn_Cancelar.Click += Btn_Cancelar_Click;
            // 
            // MS_Menu
            // 
            MS_Menu.ImageScalingSize = new Size(20, 20);
            MS_Menu.Items.AddRange(new ToolStripItem[] { TSMI_Atras, TSMI_LimpiarControles, TSMI_ListarEquipos, TSMI_Deposito, TSMI_TipoEquipamiento, TSMI_CambioEstado });
            MS_Menu.Location = new Point(0, 0);
            MS_Menu.Name = "MS_Menu";
            MS_Menu.Padding = new Padding(5, 2, 0, 2);
            MS_Menu.Size = new Size(728, 24);
            MS_Menu.TabIndex = 19;
            MS_Menu.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(46, 20);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // TSMI_LimpiarControles
            // 
            TSMI_LimpiarControles.Name = "TSMI_LimpiarControles";
            TSMI_LimpiarControles.Size = new Size(113, 20);
            TSMI_LimpiarControles.Text = "&Limpiar Controles";
            TSMI_LimpiarControles.Click += TSMI_LimpiarControles_Click;
            // 
            // TSMI_ListarEquipos
            // 
            TSMI_ListarEquipos.Name = "TSMI_ListarEquipos";
            TSMI_ListarEquipos.Size = new Size(92, 20);
            TSMI_ListarEquipos.Text = "L&istar Equipos";
            TSMI_ListarEquipos.Click += TSMI_ListarEquipos_Click;
            // 
            // TSMI_Deposito
            // 
            TSMI_Deposito.Name = "TSMI_Deposito";
            TSMI_Deposito.Size = new Size(66, 20);
            TSMI_Deposito.Text = "&Deposito";
            TSMI_Deposito.Click += TSMI_Deposito_Click;
            // 
            // TSMI_TipoEquipamiento
            // 
            TSMI_TipoEquipamiento.Name = "TSMI_TipoEquipamiento";
            TSMI_TipoEquipamiento.Size = new Size(136, 20);
            TSMI_TipoEquipamiento.Text = "&Tipo de Equipamiento";
            TSMI_TipoEquipamiento.Click += TSMI_TipoEquipamiento_Click;
            // 
            // TSMI_CambioEstado
            // 
            TSMI_CambioEstado.Name = "TSMI_CambioEstado";
            TSMI_CambioEstado.Size = new Size(115, 20);
            TSMI_CambioEstado.Text = "&Cambio de Estado";
            TSMI_CambioEstado.Click += TSMI_CambioEstado_Click;
            // 
            // CMB_Estado
            // 
            CMB_Estado.FormattingEnabled = true;
            CMB_Estado.Location = new Point(144, 230);
            CMB_Estado.Margin = new Padding(3, 2, 3, 2);
            CMB_Estado.Name = "CMB_Estado";
            CMB_Estado.Size = new Size(174, 23);
            CMB_Estado.TabIndex = 20;
            // 
            // CMB_Deposito
            // 
            CMB_Deposito.FormattingEnabled = true;
            CMB_Deposito.Location = new Point(494, 94);
            CMB_Deposito.Margin = new Padding(3, 2, 3, 2);
            CMB_Deposito.Name = "CMB_Deposito";
            CMB_Deposito.Size = new Size(191, 23);
            CMB_Deposito.TabIndex = 21;
            // 
            // DGV_Caracteristicas
            // 
            DGV_Caracteristicas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Caracteristicas.Location = new Point(20, 435);
            DGV_Caracteristicas.Margin = new Padding(3, 2, 3, 2);
            DGV_Caracteristicas.Name = "DGV_Caracteristicas";
            DGV_Caracteristicas.RowHeadersWidth = 51;
            DGV_Caracteristicas.Size = new Size(665, 130);
            DGV_Caracteristicas.TabIndex = 24;
            // 
            // Lbl_Stock
            // 
            Lbl_Stock.AutoSize = true;
            Lbl_Stock.Location = new Point(426, 280);
            Lbl_Stock.Name = "Lbl_Stock";
            Lbl_Stock.Size = new Size(36, 15);
            Lbl_Stock.TabIndex = 25;
            Lbl_Stock.Text = "Stock";
            // 
            // NUD_Stock
            // 
            NUD_Stock.Location = new Point(494, 280);
            NUD_Stock.Margin = new Padding(3, 2, 3, 2);
            NUD_Stock.Name = "NUD_Stock";
            NUD_Stock.RightToLeft = RightToLeft.No;
            NUD_Stock.Size = new Size(96, 23);
            NUD_Stock.TabIndex = 26;
            NUD_Stock.TextAlign = HorizontalAlignment.Right;
            // 
            // RB_Identificable
            // 
            RB_Identificable.AutoSize = true;
            RB_Identificable.Location = new Point(386, 152);
            RB_Identificable.Margin = new Padding(3, 2, 3, 2);
            RB_Identificable.Name = "RB_Identificable";
            RB_Identificable.Size = new Size(90, 19);
            RB_Identificable.TabIndex = 27;
            RB_Identificable.TabStop = true;
            RB_Identificable.Text = "Identificable";
            RB_Identificable.UseVisualStyleBackColor = true;
            RB_Identificable.CheckedChanged += RB_Identificable_CheckedChanged;
            // 
            // RD_PorCantidad
            // 
            RD_PorCantidad.AutoSize = true;
            RD_PorCantidad.Location = new Point(572, 152);
            RD_PorCantidad.Margin = new Padding(3, 2, 3, 2);
            RD_PorCantidad.Name = "RD_PorCantidad";
            RD_PorCantidad.Size = new Size(94, 19);
            RD_PorCantidad.TabIndex = 33;
            RD_PorCantidad.TabStop = true;
            RD_PorCantidad.Text = "Por Cantidad";
            RD_PorCantidad.UseVisualStyleBackColor = true;
            // 
            // Txt_IdEquipo
            // 
            Txt_IdEquipo.Location = new Point(494, 230);
            Txt_IdEquipo.Margin = new Padding(3, 2, 3, 2);
            Txt_IdEquipo.Name = "Txt_IdEquipo";
            Txt_IdEquipo.ReadOnly = true;
            Txt_IdEquipo.Size = new Size(191, 23);
            Txt_IdEquipo.TabIndex = 32;
            // 
            // Lbl_IdEquipo
            // 
            Lbl_IdEquipo.AutoSize = true;
            Lbl_IdEquipo.Location = new Point(380, 236);
            Lbl_IdEquipo.Name = "Lbl_IdEquipo";
            Lbl_IdEquipo.Size = new Size(76, 15);
            Lbl_IdEquipo.TabIndex = 31;
            Lbl_IdEquipo.Text = "Id del Equipo";
            // 
            // Lbl_NSerie
            // 
            Lbl_NSerie.AutoSize = true;
            Lbl_NSerie.Location = new Point(368, 196);
            Lbl_NSerie.Name = "Lbl_NSerie";
            Lbl_NSerie.Size = new Size(95, 15);
            Lbl_NSerie.TabIndex = 30;
            Lbl_NSerie.Text = "Numero de Serie";
            // 
            // Txt_NumeroSerie
            // 
            Txt_NumeroSerie.Location = new Point(494, 194);
            Txt_NumeroSerie.Margin = new Padding(3, 2, 3, 2);
            Txt_NumeroSerie.Name = "Txt_NumeroSerie";
            Txt_NumeroSerie.PlaceholderText = "SN-123456";
            Txt_NumeroSerie.Size = new Size(191, 23);
            Txt_NumeroSerie.TabIndex = 29;
            // 
            // LBL_Text
            // 
            LBL_Text.AutoSize = true;
            LBL_Text.Location = new Point(455, 135);
            LBL_Text.Name = "LBL_Text";
            LBL_Text.Size = new Size(129, 15);
            LBL_Text.TabIndex = 35;
            LBL_Text.Text = "Seleccione una opción:";
            // 
            // CMB_TipoEquipamiento
            // 
            CMB_TipoEquipamiento.FormattingEnabled = true;
            CMB_TipoEquipamiento.Location = new Point(144, 280);
            CMB_TipoEquipamiento.Margin = new Padding(3, 2, 3, 2);
            CMB_TipoEquipamiento.Name = "CMB_TipoEquipamiento";
            CMB_TipoEquipamiento.Size = new Size(174, 23);
            CMB_TipoEquipamiento.TabIndex = 23;
            // 
            // Lbl_TipoEquipamiento
            // 
            Lbl_TipoEquipamiento.AutoSize = true;
            Lbl_TipoEquipamiento.Location = new Point(20, 281);
            Lbl_TipoEquipamiento.Name = "Lbl_TipoEquipamiento";
            Lbl_TipoEquipamiento.Size = new Size(108, 15);
            Lbl_TipoEquipamiento.TabIndex = 14;
            Lbl_TipoEquipamiento.Text = "Tipo Equipamiento";
            // 
            // LBL_NombreCaracteristica
            // 
            LBL_NombreCaracteristica.AutoSize = true;
            LBL_NombreCaracteristica.Location = new Point(20, 373);
            LBL_NombreCaracteristica.Name = "LBL_NombreCaracteristica";
            LBL_NombreCaracteristica.Size = new Size(125, 15);
            LBL_NombreCaracteristica.TabIndex = 36;
            LBL_NombreCaracteristica.Text = "Nombre Caracteristica";
            // 
            // TXT_NombreCaracteristica
            // 
            TXT_NombreCaracteristica.Location = new Point(64, 391);
            TXT_NombreCaracteristica.Name = "TXT_NombreCaracteristica";
            TXT_NombreCaracteristica.Size = new Size(161, 23);
            TXT_NombreCaracteristica.TabIndex = 37;
            // 
            // LBL_Valor
            // 
            LBL_Valor.AutoSize = true;
            LBL_Valor.Location = new Point(279, 373);
            LBL_Valor.Name = "LBL_Valor";
            LBL_Valor.Size = new Size(69, 15);
            LBL_Valor.TabIndex = 38;
            LBL_Valor.Text = "Descripción";
            // 
            // TXT_ValorCaracteristica
            // 
            TXT_ValorCaracteristica.Location = new Point(302, 391);
            TXT_ValorCaracteristica.Name = "TXT_ValorCaracteristica";
            TXT_ValorCaracteristica.Size = new Size(161, 23);
            TXT_ValorCaracteristica.TabIndex = 39;
            // 
            // BTN_AgregarCaracteristica
            // 
            BTN_AgregarCaracteristica.BackColor = SystemColors.ActiveCaption;
            BTN_AgregarCaracteristica.Location = new Point(504, 389);
            BTN_AgregarCaracteristica.Name = "BTN_AgregarCaracteristica";
            BTN_AgregarCaracteristica.Size = new Size(80, 25);
            BTN_AgregarCaracteristica.TabIndex = 40;
            BTN_AgregarCaracteristica.Text = "&Añadir";
            BTN_AgregarCaracteristica.UseVisualStyleBackColor = false;
            BTN_AgregarCaracteristica.Click += BTN_AgregarCaracteristica_Click;
            // 
            // BTN_QuitarCaracteristica
            // 
            BTN_QuitarCaracteristica.BackColor = Color.IndianRed;
            BTN_QuitarCaracteristica.Location = new Point(605, 389);
            BTN_QuitarCaracteristica.Name = "BTN_QuitarCaracteristica";
            BTN_QuitarCaracteristica.Size = new Size(80, 25);
            BTN_QuitarCaracteristica.TabIndex = 41;
            BTN_QuitarCaracteristica.Text = "&Quitar";
            BTN_QuitarCaracteristica.UseVisualStyleBackColor = false;
            BTN_QuitarCaracteristica.Click += BTN_QuitarCaracteristica_Click;
            // 
            // FrmRegistroEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(728, 629);
            Controls.Add(BTN_QuitarCaracteristica);
            Controls.Add(BTN_AgregarCaracteristica);
            Controls.Add(TXT_ValorCaracteristica);
            Controls.Add(LBL_Valor);
            Controls.Add(TXT_NombreCaracteristica);
            Controls.Add(LBL_NombreCaracteristica);
            Controls.Add(LBL_Text);
            Controls.Add(Lbl_Caracteristicas);
            Controls.Add(Btn_AgregarEquipo);
            Controls.Add(MS_Menu);
            Controls.Add(Btn_Cancelar);
            Controls.Add(Txt_NumeroSerie);
            Controls.Add(CMB_Estado);
            Controls.Add(DGV_Caracteristicas);
            Controls.Add(Lbl_TipoEquipamiento);
            Controls.Add(RD_PorCantidad);
            Controls.Add(Lbl_Deposito);
            Controls.Add(Txt_IdEquipo);
            Controls.Add(Lbl_Estado);
            Controls.Add(Lbl_Titulo);
            Controls.Add(CMB_TipoEquipamiento);
            Controls.Add(Lbl_IdEquipo);
            Controls.Add(Lbl_Descripcion);
            Controls.Add(Lbl_NSerie);
            Controls.Add(Lbl_Modelo);
            Controls.Add(CMB_Deposito);
            Controls.Add(Txt_Descripcion);
            Controls.Add(Txt_Modelo);
            Controls.Add(Lbl_Marca);
            Controls.Add(Txt_Marca);
            Controls.Add(NUD_Stock);
            Controls.Add(RB_Identificable);
            Controls.Add(Lbl_Stock);
            MainMenuStrip = MS_Menu;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmRegistroEquipos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Equipos";
            Load += FrmRegistroEquipos_Load;
            MS_Menu.ResumeLayout(false);
            MS_Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_Caracteristicas).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Stock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Txt_Marca;
        private TextBox Txt_Modelo;
        private TextBox Txt_Descripcion;

        public TextBox Txt_Caracteristicas { get; private set; }

        private TextBox textBox5;
        private TextBox textBox6;
        private Label Lbl_Marca;
        private Label Lbl_Modelo;
        private Label Lbl_Descripcion;
        private Label Lbl_Estado;
        private Label Lbl_Caracteristicas;
        private Label Lbl_Deposito;
        private Label Lbl_Titulo;
        private Button Btn_AgregarEquipo;
        private Button Btn_Cancelar;
        private MenuStrip MS_Menu;
        private ToolStripMenuItem TSMI_Atras;
        private ToolStripMenuItem TSMI_LimpiarControles;
        private ToolStripMenuItem TSMI_ListarEquipos;
        private ComboBox CMB_Estado;
        private ComboBox CMB_Deposito;
        private DataGridView DGV_Caracteristicas;
        private Label Lbl_Stock;
        private NumericUpDown NUD_Stock;
        private RadioButton RB_Identificable;
        private Label Lbl_NSerie;
        private TextBox Txt_NumeroSerie;
        private RadioButton RD_PorCantidad;
        private TextBox Txt_IdEquipo;
        private Label Lbl_IdEquipo;
        private Label LBL_Text;
        private ComboBox CMB_TipoEquipamiento;
        private Label Lbl_TipoEquipamiento;
        private ToolStripMenuItem TSMI_Deposito;
        private ToolStripMenuItem TSMI_TipoEquipamiento;
        private ToolStripMenuItem TSMI_CambioEstado;
        private Label LBL_NombreCaracteristica;
        private TextBox TXT_NombreCaracteristica;
        private Label LBL_Valor;
        private TextBox TXT_ValorCaracteristica;
        private Button BTN_AgregarCaracteristica;
        private Button BTN_QuitarCaracteristica;
    }
}