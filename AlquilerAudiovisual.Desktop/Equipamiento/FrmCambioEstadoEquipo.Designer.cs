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
            DTP_FechaCambio = new DateTimePicker();
            Txt_Observaciones = new TextBox();
            Lbl_Id = new Label();
            Lbl_Observaciones = new Label();
            LblTitulo = new Label();
            Btn_Cambiar = new Button();
            Btn_Cancelar = new Button();
            MS_Menu = new MenuStrip();
            TSMI_Atras = new ToolStripMenuItem();
            TSMI_ListadoEquipo = new ToolStripMenuItem();
            Txt_IdCambioEstado = new TextBox();
            Lbl_CambioFecha = new Label();
            Lbl_NuevoEstado = new Label();
            LBL_Equipo = new Label();
            CMB_Equipo = new ComboBox();
            CMB_NuevoEstado = new ComboBox();
            MS_Menu.SuspendLayout();
            SuspendLayout();
            // 
            // DTP_FechaCambio
            // 
            DTP_FechaCambio.Location = new Point(224, 227);
            DTP_FechaCambio.Margin = new Padding(3, 2, 3, 2);
            DTP_FechaCambio.MinDate = new DateTime(2026, 11, 26, 0, 0, 0, 0);
            DTP_FechaCambio.Name = "DTP_FechaCambio";
            DTP_FechaCambio.Size = new Size(219, 23);
            DTP_FechaCambio.TabIndex = 1;
            // 
            // Txt_Observaciones
            // 
            Txt_Observaciones.Location = new Point(224, 344);
            Txt_Observaciones.Margin = new Padding(3, 2, 3, 2);
            Txt_Observaciones.Multiline = true;
            Txt_Observaciones.Name = "Txt_Observaciones";
            Txt_Observaciones.Size = new Size(219, 71);
            Txt_Observaciones.TabIndex = 3;
            // 
            // Lbl_Id
            // 
            Lbl_Id.AutoSize = true;
            Lbl_Id.Location = new Point(123, 125);
            Lbl_Id.Name = "Lbl_Id";
            Lbl_Id.Size = new Size(57, 15);
            Lbl_Id.TabIndex = 4;
            Lbl_Id.Text = "Id Equipo";
            // 
            // Lbl_Observaciones
            // 
            Lbl_Observaciones.AutoSize = true;
            Lbl_Observaciones.Location = new Point(96, 344);
            Lbl_Observaciones.Name = "Lbl_Observaciones";
            Lbl_Observaciones.Size = new Size(84, 15);
            Lbl_Observaciones.TabIndex = 7;
            Lbl_Observaciones.Text = "Observaciones";
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 15F);
            LblTitulo.Location = new Point(161, 48);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(243, 28);
            LblTitulo.TabIndex = 8;
            LblTitulo.Text = "Cambiar Estado de Equipo";
            // 
            // Btn_Cambiar
            // 
            Btn_Cambiar.BackColor = SystemColors.ActiveCaption;
            Btn_Cambiar.Location = new Point(322, 451);
            Btn_Cambiar.Margin = new Padding(3, 2, 3, 2);
            Btn_Cambiar.Name = "Btn_Cambiar";
            Btn_Cambiar.Size = new Size(92, 29);
            Btn_Cambiar.TabIndex = 9;
            Btn_Cambiar.Text = "&Guardar";
            Btn_Cambiar.UseVisualStyleBackColor = false;
            Btn_Cambiar.Click += Btn_Cambiar_Click;
            // 
            // Btn_Cancelar
            // 
            Btn_Cancelar.BackColor = Color.IndianRed;
            Btn_Cancelar.Location = new Point(138, 451);
            Btn_Cancelar.Margin = new Padding(3, 2, 3, 2);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.Size = new Size(92, 29);
            Btn_Cancelar.TabIndex = 10;
            Btn_Cancelar.Text = "&Cancelar";
            Btn_Cancelar.UseVisualStyleBackColor = false;
            Btn_Cancelar.Click += Btn_Cancelar_Click;
            // 
            // MS_Menu
            // 
            MS_Menu.ImageScalingSize = new Size(20, 20);
            MS_Menu.Items.AddRange(new ToolStripItem[] { TSMI_Atras, TSMI_ListadoEquipo });
            MS_Menu.Location = new Point(0, 0);
            MS_Menu.Name = "MS_Menu";
            MS_Menu.Padding = new Padding(5, 2, 0, 2);
            MS_Menu.Size = new Size(547, 24);
            MS_Menu.TabIndex = 11;
            MS_Menu.Text = "menuStrip1";
            // 
            // TSMI_Atras
            // 
            TSMI_Atras.Name = "TSMI_Atras";
            TSMI_Atras.Size = new Size(46, 20);
            TSMI_Atras.Text = "&Atras";
            TSMI_Atras.Click += TSMI_Atras_Click;
            // 
            // TSMI_ListadoEquipo
            // 
            TSMI_ListadoEquipo.Name = "TSMI_ListadoEquipo";
            TSMI_ListadoEquipo.Size = new Size(118, 20);
            TSMI_ListadoEquipo.Text = "&Listado de Equipos";
            TSMI_ListadoEquipo.Click += TSMI_ListadoEquipo_Click;
            // 
            // Txt_IdCambioEstado
            // 
            Txt_IdCambioEstado.Location = new Point(224, 122);
            Txt_IdCambioEstado.Margin = new Padding(3, 2, 3, 2);
            Txt_IdCambioEstado.Name = "Txt_IdCambioEstado";
            Txt_IdCambioEstado.ReadOnly = true;
            Txt_IdCambioEstado.Size = new Size(219, 23);
            Txt_IdCambioEstado.TabIndex = 4;
            // 
            // Lbl_CambioFecha
            // 
            Lbl_CambioFecha.AutoSize = true;
            Lbl_CambioFecha.Location = new Point(81, 233);
            Lbl_CambioFecha.Name = "Lbl_CambioFecha";
            Lbl_CambioFecha.Size = new Size(99, 15);
            Lbl_CambioFecha.TabIndex = 13;
            Lbl_CambioFecha.Text = "Cambio de Fecha";
            // 
            // Lbl_NuevoEstado
            // 
            Lbl_NuevoEstado.AutoSize = true;
            Lbl_NuevoEstado.Location = new Point(100, 290);
            Lbl_NuevoEstado.Name = "Lbl_NuevoEstado";
            Lbl_NuevoEstado.Size = new Size(80, 15);
            Lbl_NuevoEstado.TabIndex = 14;
            Lbl_NuevoEstado.Text = "Nuevo Estado";
            // 
            // LBL_Equipo
            // 
            LBL_Equipo.AutoSize = true;
            LBL_Equipo.Location = new Point(136, 176);
            LBL_Equipo.Name = "LBL_Equipo";
            LBL_Equipo.Size = new Size(44, 15);
            LBL_Equipo.TabIndex = 15;
            LBL_Equipo.Text = "Equipo";
            // 
            // CMB_Equipo
            // 
            CMB_Equipo.FormattingEnabled = true;
            CMB_Equipo.Location = new Point(224, 173);
            CMB_Equipo.Name = "CMB_Equipo";
            CMB_Equipo.Size = new Size(219, 23);
            CMB_Equipo.TabIndex = 0;
            CMB_Equipo.SelectedIndexChanged += CMB_Equipo_SelectedIndexChanged;
            // 
            // CMB_NuevoEstado
            // 
            CMB_NuevoEstado.FormattingEnabled = true;
            CMB_NuevoEstado.Location = new Point(224, 287);
            CMB_NuevoEstado.Name = "CMB_NuevoEstado";
            CMB_NuevoEstado.Size = new Size(219, 23);
            CMB_NuevoEstado.TabIndex = 2;
            // 
            // FrmCambioEstadoEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(547, 517);
            Controls.Add(CMB_NuevoEstado);
            Controls.Add(CMB_Equipo);
            Controls.Add(LBL_Equipo);
            Controls.Add(Lbl_NuevoEstado);
            Controls.Add(Lbl_CambioFecha);
            Controls.Add(Txt_IdCambioEstado);
            Controls.Add(Btn_Cancelar);
            Controls.Add(Btn_Cambiar);
            Controls.Add(LblTitulo);
            Controls.Add(Lbl_Observaciones);
            Controls.Add(Lbl_Id);
            Controls.Add(Txt_Observaciones);
            Controls.Add(DTP_FechaCambio);
            Controls.Add(MS_Menu);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmCambioEstadoEquipo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cambio Estado de Equipo";
            Load += FrmCambioEstadoEquipo_Load;
            MS_Menu.ResumeLayout(false);
            MS_Menu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private DateTimePicker DTP_FechaCambio;
        private TextBox Txt_Observaciones;
        private Label Lbl_Id;



        private Label label2;
        private Label label3;
        private Label Lbl_Observaciones;
        private Label LblTitulo;
        private Button Btn_Cambiar;
        private Button Btn_Cancelar;
        private MenuStrip MS_Menu;
        private ToolStripMenuItem TSMI_Atras;
        private TextBox Txt_IdCambioEstado;
        private Label Lbl_CambioFecha;
        private Label Lbl_NuevoEstado;
        private Label LBL_Equipo;
        private ComboBox CMB_Equipo;
        private ComboBox CMB_NuevoEstado;
        private ToolStripMenuItem TSMI_ListadoEquipo;
    }
}