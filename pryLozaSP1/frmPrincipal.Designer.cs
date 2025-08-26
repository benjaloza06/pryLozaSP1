namespace pryLozaSP1
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBienvenido = new Label();
            lblLogo = new Label();
            SuspendLayout();
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.Font = new Font("Ebrima", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenido.Location = new Point(354, 131);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(125, 28);
            lblBienvenido.TabIndex = 0;
            lblBienvenido.Text = "Bienvenido!";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.LightSteelBlue;
            lblLogo.Font = new Font("Onyx", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = SystemColors.ControlLightLight;
            lblLogo.Location = new Point(268, 198);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(298, 89);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "SintepartSRL";
            lblLogo.Click += label1_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(856, 486);
            Controls.Add(lblLogo);
            Controls.Add(lblBienvenido);
            Name = "frmPrincipal";
            Text = "Bienvenido";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenido;
        private Label lblLogo;
    }
}
