namespace Recipe_Writer
{
    partial class frmSettings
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
            lblInfosLicence = new Label();
            cmbAppLanguage = new ComboBox();
            lblAppLanguage = new Label();
            cmdValidate = new Button();
            SuspendLayout();
            // 
            // lblInfosLicence
            // 
            lblInfosLicence.BackColor = Color.WhiteSmoke;
            lblInfosLicence.Font = new Font("Microsoft Sans Serif", 9F);
            lblInfosLicence.Location = new Point(41, 19);
            lblInfosLicence.Name = "lblInfosLicence";
            lblInfosLicence.Size = new Size(390, 207);
            lblInfosLicence.TabIndex = 3;
            lblInfosLicence.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbAppLanguage
            // 
            cmbAppLanguage.FormattingEnabled = true;
            cmbAppLanguage.Items.AddRange(new object[] { "anglais", "français" });
            cmbAppLanguage.Location = new Point(245, 276);
            cmbAppLanguage.Name = "cmbAppLanguage";
            cmbAppLanguage.Size = new Size(136, 28);
            cmbAppLanguage.TabIndex = 6;
            cmbAppLanguage.SelectionChangeCommitted += cmbAppLanguage_SelectionChangeCommitted;
            // 
            // lblAppLanguage
            // 
            lblAppLanguage.ImageAlign = ContentAlignment.MiddleLeft;
            lblAppLanguage.Location = new Point(41, 277);
            lblAppLanguage.Name = "lblAppLanguage";
            lblAppLanguage.Size = new Size(182, 23);
            lblAppLanguage.TabIndex = 4;
            lblAppLanguage.Text = "Langue de l'application :";
            lblAppLanguage.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmdValidate
            // 
            cmdValidate.BackColor = Color.Transparent;
            cmdValidate.BackgroundImage = Resources.validate;
            cmdValidate.BackgroundImageLayout = ImageLayout.Zoom;
            cmdValidate.Cursor = Cursors.Hand;
            cmdValidate.DialogResult = DialogResult.Cancel;
            cmdValidate.FlatAppearance.BorderSize = 0;
            cmdValidate.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdValidate.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdValidate.FlatStyle = FlatStyle.Flat;
            cmdValidate.Location = new Point(215, 346);
            cmdValidate.Name = "cmdValidate";
            cmdValidate.Size = new Size(36, 36);
            cmdValidate.TabIndex = 2;
            cmdValidate.UseVisualStyleBackColor = false;
            cmdValidate.Click += cmdValidate_Click;
            cmdValidate.MouseEnter += cmdValidate_MouseEnter;
            cmdValidate.MouseLeave += cmdValidate_MouseLeave;
            // 
            // frmSettings
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cmdValidate;
            ClientSize = new Size(470, 412);
            Controls.Add(cmbAppLanguage);
            Controls.Add(lblAppLanguage);
            Controls.Add(lblInfosLicence);
            Controls.Add(cmdValidate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSettings";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button cmdValidate;
        private System.Windows.Forms.Label lblInfosLicence;
        private System.Windows.Forms.Label lblAppLanguage;
        private System.Windows.Forms.ComboBox cmbAppLanguage;
    }
}