namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmRegistrarDepositos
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.Anchor = AnchorStyles.None;
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(195, 103);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(122, 15);
            lblNombre.TabIndex = 26;
            lblNombre.Text = "Nombre del deposito:";
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.None;
            txtNombre.Location = new Point(195, 121);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(410, 23);
            txtNombre.TabIndex = 27;
            // 
            // lblDireccion
            // 
            lblDireccion.Anchor = AnchorStyles.None;
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(195, 163);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(128, 15);
            lblDireccion.TabIndex = 28;
            lblDireccion.Text = "Dirección del deposito:";
            // 
            // txtDireccion
            // 
            txtDireccion.Anchor = AnchorStyles.None;
            txtDireccion.Location = new Point(195, 181);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(410, 23);
            txtDireccion.TabIndex = 29;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(423, 324);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(104, 23);
            btnGuardar.TabIndex = 30;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(259, 324);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(104, 23);
            btnCancelar.TabIndex = 31;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FrmRegistrarDepositos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Name = "FrmRegistrarDepositos";
            Text = "FrmRegistrarDepositos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}