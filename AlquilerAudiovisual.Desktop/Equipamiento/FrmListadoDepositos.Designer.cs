namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmListadoDepositos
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
            lblVerSeparado = new Label();
            cbVerTipos = new ComboBox();
            btnVolver = new Button();
            btnAgregarDeposito = new Button();
            dgvDepositos = new DataGridView();
            IdDeposito = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Direccion = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).BeginInit();
            SuspendLayout();
            // 
            // lblVerSeparado
            // 
            lblVerSeparado.AutoSize = true;
            lblVerSeparado.Location = new Point(586, 21);
            lblVerSeparado.Name = "lblVerSeparado";
            lblVerSeparado.Size = new Size(26, 15);
            lblVerSeparado.TabIndex = 41;
            lblVerSeparado.Text = "Ver:";
            // 
            // cbVerTipos
            // 
            cbVerTipos.FormattingEnabled = true;
            cbVerTipos.Location = new Point(618, 18);
            cbVerTipos.Name = "cbVerTipos";
            cbVerTipos.Size = new Size(170, 23);
            cbVerTipos.TabIndex = 40;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.BackColor = SystemColors.MenuBar;
            btnVolver.Location = new Point(12, 534);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(92, 28);
            btnVolver.TabIndex = 39;
            btnVolver.Text = "&Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnAgregarDeposito
            // 
            btnAgregarDeposito.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarDeposito.Location = new Point(12, 483);
            btnAgregarDeposito.Name = "btnAgregarDeposito";
            btnAgregarDeposito.Size = new Size(135, 23);
            btnAgregarDeposito.TabIndex = 38;
            btnAgregarDeposito.Text = "&Agregar deposito";
            btnAgregarDeposito.UseVisualStyleBackColor = true;
            btnAgregarDeposito.Click += btnAgregarDeposito_Click;
            // 
            // dgvDepositos
            // 
            dgvDepositos.AllowUserToAddRows = false;
            dgvDepositos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDepositos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepositos.BackgroundColor = SystemColors.Window;
            dgvDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepositos.Columns.AddRange(new DataGridViewColumn[] { IdDeposito, Nombre, Direccion });
            dgvDepositos.Location = new Point(12, 60);
            dgvDepositos.MultiSelect = false;
            dgvDepositos.Name = "dgvDepositos";
            dgvDepositos.ReadOnly = true;
            dgvDepositos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepositos.Size = new Size(776, 417);
            dgvDepositos.TabIndex = 34;
            // 
            // IdDeposito
            // 
            IdDeposito.DataPropertyName = "IdDeposito";
            IdDeposito.HeaderText = "Deposito";
            IdDeposito.Name = "IdDeposito";
            IdDeposito.ReadOnly = true;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Direccion
            // 
            Direccion.DataPropertyName = "Direccion";
            Direccion.HeaderText = "Direccion";
            Direccion.Name = "Direccion";
            Direccion.ReadOnly = true;
            // 
            // FrmListadoDepositos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 581);
            Controls.Add(lblVerSeparado);
            Controls.Add(cbVerTipos);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregarDeposito);
            Controls.Add(dgvDepositos);
            Name = "FrmListadoDepositos";
            Text = "FrmListadoDepositos";
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVerSeparado;
        private ComboBox cbVerTipos;
        private Button btnVolver;
        private Button btnAgregarDeposito;
        private DataGridView dgvDepositos;
        private DataGridViewTextBoxColumn IdDeposito;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Direccion;
    }
}