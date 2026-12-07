namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    partial class FrmRegistrarTipoEquipamiento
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
            btnCancelar = new Button();
            btnGuardar = new Button();
            txtDescripcion = new TextBox();
            lblDireccion = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(259, 324);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(104, 23);
            btnCancelar.TabIndex = 37;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(423, 324);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(104, 23);
            btnGuardar.TabIndex = 36;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.None;
            txtDescripcion.Location = new Point(195, 181);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(410, 23);
            txtDescripcion.TabIndex = 35;
            // 
            // lblDireccion
            // 
            lblDireccion.Anchor = AnchorStyles.None;
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(195, 163);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(72, 15);
            lblDireccion.TabIndex = 34;
            lblDireccion.Text = "Descripción:";
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.None;
            txtNombre.Location = new Point(195, 121);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(410, 23);
            txtNombre.TabIndex = 33;
            // 
            // lblNombre
            // 
            lblNombre.Anchor = AnchorStyles.None;
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(195, 103);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(190, 15);
            lblNombre.TabIndex = 32;
            lblNombre.Text = "Nombre del tipo de equipamiento:";
            // 
            // FrmRegistrarTipoEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDireccion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Name = "FrmRegistrarTipoEquipamiento";
            Text = "FrmRegistrarTipoEquipamiento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private Label lblDireccion;
        private TextBox txtNombre;
        private Label lblNombre;
    }
}