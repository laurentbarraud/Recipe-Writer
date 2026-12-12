namespace Recipe_Writer
{
    partial class frmAddNewIngredientToRecipe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddNewIngredientToRecipe));
            lblNewIngredientName = new Label();
            lblQtyIngredientNeeded = new Label();
            txtQtyIngredientNeeded = new TextBox();
            cmbIngredientsListedInDB = new ComboBox();
            lblScaleAssociatedWithIngredientSelected = new Label();
            cmdValidate = new Button();
            cmdDelete = new Button();
            SuspendLayout();
            // 
            // lblNewIngredientName
            // 
            lblNewIngredientName.Font = new Font("Microsoft Sans Serif", 9F);
            lblNewIngredientName.Location = new Point(28, 42);
            lblNewIngredientName.Name = "lblNewIngredientName";
            lblNewIngredientName.Size = new Size(213, 22);
            lblNewIngredientName.TabIndex = 5;
            lblNewIngredientName.Text = "Nom de l'ingrédient : ";
            lblNewIngredientName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblQtyIngredientNeeded
            // 
            lblQtyIngredientNeeded.Font = new Font("Microsoft Sans Serif", 9F);
            lblQtyIngredientNeeded.Location = new Point(31, 95);
            lblQtyIngredientNeeded.Name = "lblQtyIngredientNeeded";
            lblQtyIngredientNeeded.Size = new Size(210, 18);
            lblQtyIngredientNeeded.TabIndex = 6;
            lblQtyIngredientNeeded.Text = "Quantité nécessaire : ";
            lblQtyIngredientNeeded.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtQtyIngredientNeeded
            // 
            txtQtyIngredientNeeded.Location = new Point(283, 91);
            txtQtyIngredientNeeded.Name = "txtQtyIngredientNeeded";
            txtQtyIngredientNeeded.Size = new Size(100, 27);
            txtQtyIngredientNeeded.TabIndex = 1;
            // 
            // cmbIngredientsListedInDB
            // 
            cmbIngredientsListedInDB.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIngredientsListedInDB.FormattingEnabled = true;
            cmbIngredientsListedInDB.Location = new Point(249, 40);
            cmbIngredientsListedInDB.Name = "cmbIngredientsListedInDB";
            cmbIngredientsListedInDB.Size = new Size(249, 28);
            cmbIngredientsListedInDB.TabIndex = 7;
            cmbIngredientsListedInDB.SelectedIndexChanged += cmbIngredientsList_SelectedIndexChanged;
            // 
            // lblScaleAssociatedWithIngredientSelected
            // 
            lblScaleAssociatedWithIngredientSelected.Font = new Font("Microsoft Sans Serif", 9F);
            lblScaleAssociatedWithIngredientSelected.Location = new Point(393, 91);
            lblScaleAssociatedWithIngredientSelected.Name = "lblScaleAssociatedWithIngredientSelected";
            lblScaleAssociatedWithIngredientSelected.Size = new Size(70, 22);
            lblScaleAssociatedWithIngredientSelected.TabIndex = 8;
            // 
            // cmdValidate
            // 
            cmdValidate.BackgroundImage = Resources.validate;
            cmdValidate.BackgroundImageLayout = ImageLayout.Zoom;
            cmdValidate.Cursor = Cursors.Hand;
            cmdValidate.Enabled = false;
            cmdValidate.FlatAppearance.BorderSize = 0;
            cmdValidate.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdValidate.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdValidate.FlatStyle = FlatStyle.Flat;
            cmdValidate.Location = new Point(469, 141);
            cmdValidate.Name = "cmdValidate";
            cmdValidate.Size = new Size(34, 32);
            cmdValidate.TabIndex = 4;
            cmdValidate.UseVisualStyleBackColor = true;
            cmdValidate.Click += cmdValidate_Click;
            // 
            // cmdDelete
            // 
            cmdDelete.BackgroundImage = (Image)resources.GetObject("cmdDelete.BackgroundImage");
            cmdDelete.BackgroundImageLayout = ImageLayout.Zoom;
            cmdDelete.Cursor = Cursors.Hand;
            cmdDelete.DialogResult = DialogResult.Cancel;
            cmdDelete.FlatAppearance.BorderSize = 0;
            cmdDelete.FlatStyle = FlatStyle.Flat;
            cmdDelete.Location = new Point(414, 141);
            cmdDelete.Name = "cmdDelete";
            cmdDelete.Size = new Size(34, 32);
            cmdDelete.TabIndex = 3;
            cmdDelete.UseVisualStyleBackColor = true;
            cmdDelete.Click += cmdDelete_Click;
            // 
            // frmAddNewIngredientToRecipe
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cmdDelete;
            ClientSize = new Size(549, 195);
            Controls.Add(lblScaleAssociatedWithIngredientSelected);
            Controls.Add(cmbIngredientsListedInDB);
            Controls.Add(txtQtyIngredientNeeded);
            Controls.Add(lblQtyIngredientNeeded);
            Controls.Add(lblNewIngredientName);
            Controls.Add(cmdDelete);
            Controls.Add(cmdValidate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddNewIngredientToRecipe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajout d'un nouvel ingrédient à la recette";
            Load += frmNewIngredient_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNewIngredientName;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdValidate;
        private System.Windows.Forms.Label lblQtyIngredientNeeded;
        private System.Windows.Forms.TextBox txtQtyIngredientNeeded;
        private System.Windows.Forms.ComboBox cmbIngredientsListedInDB;
        private System.Windows.Forms.Label lblScaleAssociatedWithIngredientSelected;
    }
}