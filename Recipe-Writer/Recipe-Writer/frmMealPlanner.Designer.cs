namespace Recipe_Writer
{
    partial class frmMealPlanner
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
            lblHowToUse = new Label();
            lblMondayRecipe = new Label();
            lblTuesdayRecipe = new Label();
            lblWednesdayRecipe = new Label();
            lblThursdayRecipe = new Label();
            lblFridayRecipe = new Label();
            lblSaturdayRecipe = new Label();
            lblSundayRecipe = new Label();
            lblMonday = new Label();
            lblTuesday = new Label();
            lblWednesday = new Label();
            lblThursday = new Label();
            lblFriday = new Label();
            lblSaturday = new Label();
            lblSunday = new Label();
            cmdSundayCooked = new Button();
            cmdSaturdayCooked = new Button();
            cmdFridayCooked = new Button();
            cmdThursdayCooked = new Button();
            cmdWednesdayCooked = new Button();
            cmdTuesdayCooked = new Button();
            cmdMondayCooked = new Button();
            cmdSaturdayCancelled = new Button();
            cmdFridayCancelled = new Button();
            cmdThursdayCancelled = new Button();
            cmdSundayCancelled = new Button();
            cmdWednesdayCancelled = new Button();
            cmdTuesdayCancelled = new Button();
            cmdMondayCancelled = new Button();
            cmdValidate = new Button();
            nudMondayPortions = new NumericUpDown();
            nudTuesdayPortions = new NumericUpDown();
            nudWednesdayPortions = new NumericUpDown();
            nudThursdayPortions = new NumericUpDown();
            nudFridayPortions = new NumericUpDown();
            nudSaturdayPortions = new NumericUpDown();
            nudSundayPortions = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudMondayPortions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTuesdayPortions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWednesdayPortions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudThursdayPortions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFridayPortions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSaturdayPortions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSundayPortions).BeginInit();
            SuspendLayout();
            // 
            // lblHowToUse
            // 
            lblHowToUse.Location = new Point(234, 311);
            lblHowToUse.Name = "lblHowToUse";
            lblHowToUse.Size = new Size(315, 91);
            lblHowToUse.TabIndex = 29;
            lblHowToUse.Text = "Glissez-déposez le titre d’une recette dans la case de votre choix, ou sélectionnez son titre et double-cliquez sur une case vide pour l’attribuer.";
            // 
            // lblMondayRecipe
            // 
            lblMondayRecipe.AllowDrop = true;
            lblMondayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblMondayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblMondayRecipe.Location = new Point(36, 46);
            lblMondayRecipe.Name = "lblMondayRecipe";
            lblMondayRecipe.Size = new Size(167, 64);
            lblMondayRecipe.TabIndex = 0;
            lblMondayRecipe.TextChanged += lblMondayRecipe_TextChanged;
            lblMondayRecipe.DragDrop += lblMondayRecipe_DragDrop;
            lblMondayRecipe.DragEnter += lblMondayRecipe_DragEnter;
            lblMondayRecipe.DoubleClick += lblMondayRecipe_DoubleClick;
            // 
            // lblTuesdayRecipe
            // 
            lblTuesdayRecipe.AllowDrop = true;
            lblTuesdayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblTuesdayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblTuesdayRecipe.Location = new Point(211, 45);
            lblTuesdayRecipe.Name = "lblTuesdayRecipe";
            lblTuesdayRecipe.Size = new Size(166, 64);
            lblTuesdayRecipe.TabIndex = 3;
            lblTuesdayRecipe.TextChanged += lblTuesdayRecipe_TextChanged;
            lblTuesdayRecipe.DragDrop += lblTuesdayRecipe_DragDrop;
            lblTuesdayRecipe.DragEnter += lblTuesdayRecipe_DragEnter;
            lblTuesdayRecipe.DoubleClick += lblTuesdayRecipe_DoubleClick;
            // 
            // lblWednesdayRecipe
            // 
            lblWednesdayRecipe.AllowDrop = true;
            lblWednesdayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblWednesdayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblWednesdayRecipe.Location = new Point(382, 46);
            lblWednesdayRecipe.Name = "lblWednesdayRecipe";
            lblWednesdayRecipe.Size = new Size(166, 64);
            lblWednesdayRecipe.TabIndex = 6;
            lblWednesdayRecipe.TextChanged += lblWednesdayRecipe_TextChanged;
            lblWednesdayRecipe.DragDrop += lblWednesdayRecipe_DragDrop;
            lblWednesdayRecipe.DragEnter += lblWednesdayRecipe_DragEnter;
            lblWednesdayRecipe.DoubleClick += lblWednesdayRecipe_DoubleClick;
            // 
            // lblThursdayRecipe
            // 
            lblThursdayRecipe.AllowDrop = true;
            lblThursdayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblThursdayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblThursdayRecipe.Location = new Point(37, 179);
            lblThursdayRecipe.Name = "lblThursdayRecipe";
            lblThursdayRecipe.Size = new Size(166, 63);
            lblThursdayRecipe.TabIndex = 9;
            lblThursdayRecipe.TextChanged += lblThursdayRecipe_TextChanged;
            lblThursdayRecipe.DragDrop += lblThursdayRecipe_DragDrop;
            lblThursdayRecipe.DragEnter += lblThursdayRecipe_DragEnter;
            lblThursdayRecipe.DoubleClick += lblThursdayRecipe_DoubleClick;
            // 
            // lblFridayRecipe
            // 
            lblFridayRecipe.AllowDrop = true;
            lblFridayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblFridayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblFridayRecipe.Location = new Point(211, 179);
            lblFridayRecipe.Name = "lblFridayRecipe";
            lblFridayRecipe.Size = new Size(166, 63);
            lblFridayRecipe.TabIndex = 12;
            lblFridayRecipe.TextChanged += lblFridayRecipe_TextChanged;
            lblFridayRecipe.DragDrop += lblFridayRecipe_DragDrop;
            lblFridayRecipe.DragEnter += lblFridayRecipe_DragEnter;
            lblFridayRecipe.DoubleClick += lblFridayRecipe_DoubleClick;
            // 
            // lblSaturdayRecipe
            // 
            lblSaturdayRecipe.AllowDrop = true;
            lblSaturdayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblSaturdayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblSaturdayRecipe.Location = new Point(382, 179);
            lblSaturdayRecipe.Name = "lblSaturdayRecipe";
            lblSaturdayRecipe.Size = new Size(166, 63);
            lblSaturdayRecipe.TabIndex = 15;
            lblSaturdayRecipe.TextChanged += lblSaturdayRecipe_TextChanged;
            lblSaturdayRecipe.DragDrop += lblSaturdayRecipe_DragDrop;
            lblSaturdayRecipe.DragEnter += lblSaturdayRecipe_DragEnter;
            lblSaturdayRecipe.DoubleClick += lblSaturdayRecipe_DoubleClick;
            // 
            // lblSundayRecipe
            // 
            lblSundayRecipe.AllowDrop = true;
            lblSundayRecipe.BorderStyle = BorderStyle.FixedSingle;
            lblSundayRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            lblSundayRecipe.Location = new Point(37, 313);
            lblSundayRecipe.Name = "lblSundayRecipe";
            lblSundayRecipe.Size = new Size(166, 63);
            lblSundayRecipe.TabIndex = 18;
            lblSundayRecipe.TextChanged += lblSundayRecipe_TextChanged;
            lblSundayRecipe.DragDrop += lblSundayRecipe_DragDrop;
            lblSundayRecipe.DragEnter += lblSundayRecipe_DragEnter;
            lblSundayRecipe.DoubleClick += lblSundayRecipe_DoubleClick;
            // 
            // lblMonday
            // 
            lblMonday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblMonday.Location = new Point(35, 14);
            lblMonday.Name = "lblMonday";
            lblMonday.Size = new Size(168, 23);
            lblMonday.TabIndex = 22;
            lblMonday.Text = "Lundi";
            lblMonday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTuesday
            // 
            lblTuesday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblTuesday.Location = new Point(212, 14);
            lblTuesday.Name = "lblTuesday";
            lblTuesday.Size = new Size(168, 23);
            lblTuesday.TabIndex = 23;
            lblTuesday.Text = "Mardi";
            lblTuesday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWednesday
            // 
            lblWednesday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblWednesday.Location = new Point(381, 14);
            lblWednesday.Name = "lblWednesday";
            lblWednesday.Size = new Size(168, 23);
            lblWednesday.TabIndex = 24;
            lblWednesday.Text = "Mercredi";
            lblWednesday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblThursday
            // 
            lblThursday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblThursday.Location = new Point(33, 145);
            lblThursday.Name = "lblThursday";
            lblThursday.Size = new Size(168, 23);
            lblThursday.TabIndex = 25;
            lblThursday.Text = "Jeudi";
            lblThursday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFriday
            // 
            lblFriday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblFriday.Location = new Point(208, 145);
            lblFriday.Name = "lblFriday";
            lblFriday.Size = new Size(168, 23);
            lblFriday.TabIndex = 26;
            lblFriday.Text = "Vendredi";
            lblFriday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSaturday
            // 
            lblSaturday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblSaturday.Location = new Point(380, 145);
            lblSaturday.Name = "lblSaturday";
            lblSaturday.Size = new Size(168, 23);
            lblSaturday.TabIndex = 27;
            lblSaturday.Text = "Samedi";
            lblSaturday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSunday
            // 
            lblSunday.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblSunday.Location = new Point(35, 273);
            lblSunday.Name = "lblSunday";
            lblSunday.Size = new Size(168, 23);
            lblSunday.TabIndex = 28;
            lblSunday.Text = "Dimanche";
            lblSunday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmdSundayCooked
            // 
            cmdSundayCooked.BackgroundImage = Resources.recipeCooked;
            cmdSundayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdSundayCooked.Cursor = Cursors.Hand;
            cmdSundayCooked.FlatAppearance.BorderSize = 0;
            cmdSundayCooked.FlatStyle = FlatStyle.Flat;
            cmdSundayCooked.Location = new Point(146, 377);
            cmdSundayCooked.Name = "cmdSundayCooked";
            cmdSundayCooked.Size = new Size(50, 25);
            cmdSundayCooked.TabIndex = 20;
            cmdSundayCooked.UseVisualStyleBackColor = true;
            cmdSundayCooked.Visible = false;
            cmdSundayCooked.Click += cmdSundayCooked_Click;
            // 
            // cmdSaturdayCooked
            // 
            cmdSaturdayCooked.BackgroundImage = Resources.recipeCooked;
            cmdSaturdayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdSaturdayCooked.Cursor = Cursors.Hand;
            cmdSaturdayCooked.FlatAppearance.BorderSize = 0;
            cmdSaturdayCooked.FlatStyle = FlatStyle.Flat;
            cmdSaturdayCooked.Location = new Point(491, 245);
            cmdSaturdayCooked.Name = "cmdSaturdayCooked";
            cmdSaturdayCooked.Size = new Size(50, 25);
            cmdSaturdayCooked.TabIndex = 17;
            cmdSaturdayCooked.UseVisualStyleBackColor = true;
            cmdSaturdayCooked.Visible = false;
            cmdSaturdayCooked.Click += cmdSaturdayCooked_Click;
            // 
            // cmdFridayCooked
            // 
            cmdFridayCooked.BackgroundImage = Resources.recipeCooked;
            cmdFridayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdFridayCooked.Cursor = Cursors.Hand;
            cmdFridayCooked.FlatAppearance.BorderSize = 0;
            cmdFridayCooked.FlatStyle = FlatStyle.Flat;
            cmdFridayCooked.Location = new Point(322, 244);
            cmdFridayCooked.Name = "cmdFridayCooked";
            cmdFridayCooked.Size = new Size(50, 25);
            cmdFridayCooked.TabIndex = 14;
            cmdFridayCooked.UseVisualStyleBackColor = true;
            cmdFridayCooked.Visible = false;
            cmdFridayCooked.Click += cmdFridayCooked_Click;
            // 
            // cmdThursdayCooked
            // 
            cmdThursdayCooked.BackgroundImage = Resources.recipeCooked;
            cmdThursdayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdThursdayCooked.Cursor = Cursors.Hand;
            cmdThursdayCooked.FlatAppearance.BorderSize = 0;
            cmdThursdayCooked.FlatStyle = FlatStyle.Flat;
            cmdThursdayCooked.Location = new Point(146, 244);
            cmdThursdayCooked.Name = "cmdThursdayCooked";
            cmdThursdayCooked.Size = new Size(50, 25);
            cmdThursdayCooked.TabIndex = 11;
            cmdThursdayCooked.UseVisualStyleBackColor = true;
            cmdThursdayCooked.Visible = false;
            cmdThursdayCooked.Click += cmdThursdayCooked_Click;
            // 
            // cmdWednesdayCooked
            // 
            cmdWednesdayCooked.BackgroundImage = Resources.recipeCooked;
            cmdWednesdayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdWednesdayCooked.Cursor = Cursors.Hand;
            cmdWednesdayCooked.FlatAppearance.BorderSize = 0;
            cmdWednesdayCooked.FlatStyle = FlatStyle.Flat;
            cmdWednesdayCooked.Location = new Point(492, 113);
            cmdWednesdayCooked.Name = "cmdWednesdayCooked";
            cmdWednesdayCooked.Size = new Size(50, 25);
            cmdWednesdayCooked.TabIndex = 8;
            cmdWednesdayCooked.UseVisualStyleBackColor = true;
            cmdWednesdayCooked.Visible = false;
            cmdWednesdayCooked.Click += cmdWednesdayCooked_Click;
            // 
            // cmdTuesdayCooked
            // 
            cmdTuesdayCooked.BackgroundImage = Resources.recipeCooked;
            cmdTuesdayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdTuesdayCooked.Cursor = Cursors.Hand;
            cmdTuesdayCooked.FlatAppearance.BorderSize = 0;
            cmdTuesdayCooked.FlatStyle = FlatStyle.Flat;
            cmdTuesdayCooked.Location = new Point(322, 112);
            cmdTuesdayCooked.Name = "cmdTuesdayCooked";
            cmdTuesdayCooked.Size = new Size(50, 25);
            cmdTuesdayCooked.TabIndex = 5;
            cmdTuesdayCooked.UseVisualStyleBackColor = true;
            cmdTuesdayCooked.Visible = false;
            cmdTuesdayCooked.Click += cmdTuesdayCooked_Click;
            // 
            // cmdMondayCooked
            // 
            cmdMondayCooked.BackgroundImage = Resources.recipeCooked;
            cmdMondayCooked.BackgroundImageLayout = ImageLayout.Zoom;
            cmdMondayCooked.Cursor = Cursors.Hand;
            cmdMondayCooked.FlatAppearance.BorderSize = 0;
            cmdMondayCooked.FlatStyle = FlatStyle.Flat;
            cmdMondayCooked.Location = new Point(148, 113);
            cmdMondayCooked.Name = "cmdMondayCooked";
            cmdMondayCooked.Size = new Size(50, 25);
            cmdMondayCooked.TabIndex = 2;
            cmdMondayCooked.UseVisualStyleBackColor = true;
            cmdMondayCooked.Visible = false;
            cmdMondayCooked.Click += cmdMondayCooked_Click;
            // 
            // cmdSaturdayCancelled
            // 
            cmdSaturdayCancelled.BackgroundImage = Resources.delete;
            cmdSaturdayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdSaturdayCancelled.Cursor = Cursors.Hand;
            cmdSaturdayCancelled.FlatAppearance.BorderSize = 0;
            cmdSaturdayCancelled.FlatStyle = FlatStyle.Flat;
            cmdSaturdayCancelled.Location = new Point(382, 244);
            cmdSaturdayCancelled.Name = "cmdSaturdayCancelled";
            cmdSaturdayCancelled.Size = new Size(50, 25);
            cmdSaturdayCancelled.TabIndex = 16;
            cmdSaturdayCancelled.UseVisualStyleBackColor = true;
            cmdSaturdayCancelled.Visible = false;
            cmdSaturdayCancelled.Click += cmdSaturdayCancelled_Click;
            // 
            // cmdFridayCancelled
            // 
            cmdFridayCancelled.BackgroundImage = Resources.delete;
            cmdFridayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdFridayCancelled.Cursor = Cursors.Hand;
            cmdFridayCancelled.FlatAppearance.BorderSize = 0;
            cmdFridayCancelled.FlatStyle = FlatStyle.Flat;
            cmdFridayCancelled.Location = new Point(212, 244);
            cmdFridayCancelled.Name = "cmdFridayCancelled";
            cmdFridayCancelled.Size = new Size(50, 25);
            cmdFridayCancelled.TabIndex = 13;
            cmdFridayCancelled.UseVisualStyleBackColor = true;
            cmdFridayCancelled.Visible = false;
            cmdFridayCancelled.Click += cmdFridayCancelled_Click;
            // 
            // cmdThursdayCancelled
            // 
            cmdThursdayCancelled.BackgroundImage = Resources.delete;
            cmdThursdayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdThursdayCancelled.Cursor = Cursors.Hand;
            cmdThursdayCancelled.FlatAppearance.BorderSize = 0;
            cmdThursdayCancelled.FlatStyle = FlatStyle.Flat;
            cmdThursdayCancelled.Location = new Point(35, 245);
            cmdThursdayCancelled.Name = "cmdThursdayCancelled";
            cmdThursdayCancelled.Size = new Size(50, 25);
            cmdThursdayCancelled.TabIndex = 10;
            cmdThursdayCancelled.UseVisualStyleBackColor = true;
            cmdThursdayCancelled.Visible = false;
            cmdThursdayCancelled.Click += cmdThursdayCancelled_Click;
            // 
            // cmdSundayCancelled
            // 
            cmdSundayCancelled.BackgroundImage = Resources.delete;
            cmdSundayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdSundayCancelled.Cursor = Cursors.Hand;
            cmdSundayCancelled.FlatAppearance.BorderSize = 0;
            cmdSundayCancelled.FlatStyle = FlatStyle.Flat;
            cmdSundayCancelled.Location = new Point(35, 377);
            cmdSundayCancelled.Name = "cmdSundayCancelled";
            cmdSundayCancelled.Size = new Size(50, 25);
            cmdSundayCancelled.TabIndex = 19;
            cmdSundayCancelled.UseVisualStyleBackColor = true;
            cmdSundayCancelled.Visible = false;
            cmdSundayCancelled.Click += cmdSundayCancelled_Click;
            // 
            // cmdWednesdayCancelled
            // 
            cmdWednesdayCancelled.BackgroundImage = Resources.delete;
            cmdWednesdayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdWednesdayCancelled.Cursor = Cursors.Hand;
            cmdWednesdayCancelled.FlatAppearance.BorderSize = 0;
            cmdWednesdayCancelled.FlatStyle = FlatStyle.Flat;
            cmdWednesdayCancelled.Location = new Point(382, 112);
            cmdWednesdayCancelled.Name = "cmdWednesdayCancelled";
            cmdWednesdayCancelled.Size = new Size(50, 25);
            cmdWednesdayCancelled.TabIndex = 7;
            cmdWednesdayCancelled.UseVisualStyleBackColor = true;
            cmdWednesdayCancelled.Visible = false;
            cmdWednesdayCancelled.Click += cmdWednesdayCancelled_Click;
            // 
            // cmdTuesdayCancelled
            // 
            cmdTuesdayCancelled.BackgroundImage = Resources.delete;
            cmdTuesdayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdTuesdayCancelled.Cursor = Cursors.Hand;
            cmdTuesdayCancelled.FlatAppearance.BorderSize = 0;
            cmdTuesdayCancelled.FlatStyle = FlatStyle.Flat;
            cmdTuesdayCancelled.Location = new Point(212, 112);
            cmdTuesdayCancelled.Name = "cmdTuesdayCancelled";
            cmdTuesdayCancelled.Size = new Size(50, 25);
            cmdTuesdayCancelled.TabIndex = 4;
            cmdTuesdayCancelled.UseVisualStyleBackColor = true;
            cmdTuesdayCancelled.Visible = false;
            cmdTuesdayCancelled.Click += cmdTuesdayCancelled_Click;
            // 
            // cmdMondayCancelled
            // 
            cmdMondayCancelled.BackgroundImage = Resources.delete;
            cmdMondayCancelled.BackgroundImageLayout = ImageLayout.Zoom;
            cmdMondayCancelled.Cursor = Cursors.Hand;
            cmdMondayCancelled.FlatAppearance.BorderSize = 0;
            cmdMondayCancelled.FlatStyle = FlatStyle.Flat;
            cmdMondayCancelled.Location = new Point(35, 113);
            cmdMondayCancelled.Name = "cmdMondayCancelled";
            cmdMondayCancelled.Size = new Size(50, 25);
            cmdMondayCancelled.TabIndex = 1;
            cmdMondayCancelled.UseVisualStyleBackColor = true;
            cmdMondayCancelled.Visible = false;
            cmdMondayCancelled.Click += cmdMondayCancelled_Click;
            // 
            // cmdValidate
            // 
            cmdValidate.BackgroundImage = Resources.validate;
            cmdValidate.BackgroundImageLayout = ImageLayout.Zoom;
            cmdValidate.DialogResult = DialogResult.Cancel;
            cmdValidate.FlatAppearance.BorderSize = 0;
            cmdValidate.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdValidate.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdValidate.FlatStyle = FlatStyle.Flat;
            cmdValidate.Location = new Point(453, 401);
            cmdValidate.Name = "cmdValidate";
            cmdValidate.Size = new Size(36, 36);
            cmdValidate.TabIndex = 21;
            cmdValidate.UseVisualStyleBackColor = true;
            cmdValidate.Click += cmdValidate_Click;
            // 
            // nudMondayPortions
            // 
            nudMondayPortions.Location = new Point(92, 113);
            nudMondayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudMondayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMondayPortions.Name = "nudMondayPortions";
            nudMondayPortions.Size = new Size(50, 27);
            nudMondayPortions.TabIndex = 30;
            nudMondayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudMondayPortions.Visible = false;
            nudMondayPortions.ValueChanged += nudMondayPortions_ValueChanged;
            // 
            // nudTuesdayPortions
            // 
            nudTuesdayPortions.Location = new Point(268, 111);
            nudTuesdayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudTuesdayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTuesdayPortions.Name = "nudTuesdayPortions";
            nudTuesdayPortions.Size = new Size(50, 27);
            nudTuesdayPortions.TabIndex = 31;
            nudTuesdayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudTuesdayPortions.Visible = false;
            nudTuesdayPortions.ValueChanged += nudTuesdayPortions_ValueChanged;
            // 
            // nudWednesdayPortions
            // 
            nudWednesdayPortions.Location = new Point(439, 112);
            nudWednesdayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudWednesdayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudWednesdayPortions.Name = "nudWednesdayPortions";
            nudWednesdayPortions.Size = new Size(50, 27);
            nudWednesdayPortions.TabIndex = 32;
            nudWednesdayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudWednesdayPortions.Visible = false;
            nudWednesdayPortions.ValueChanged += nudWednesdayPortions_ValueChanged;
            // 
            // nudThursdayPortions
            // 
            nudThursdayPortions.Location = new Point(90, 244);
            nudThursdayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudThursdayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudThursdayPortions.Name = "nudThursdayPortions";
            nudThursdayPortions.Size = new Size(50, 27);
            nudThursdayPortions.TabIndex = 33;
            nudThursdayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudThursdayPortions.Visible = false;
            nudThursdayPortions.ValueChanged += nudThursdayPortions_ValueChanged;
            // 
            // nudFridayPortions
            // 
            nudFridayPortions.Location = new Point(267, 244);
            nudFridayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudFridayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudFridayPortions.Name = "nudFridayPortions";
            nudFridayPortions.Size = new Size(50, 27);
            nudFridayPortions.TabIndex = 34;
            nudFridayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudFridayPortions.Visible = false;
            nudFridayPortions.ValueChanged += nudFridayPortions_ValueChanged;
            // 
            // nudSaturdayPortions
            // 
            nudSaturdayPortions.Location = new Point(439, 244);
            nudSaturdayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudSaturdayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSaturdayPortions.Name = "nudSaturdayPortions";
            nudSaturdayPortions.Size = new Size(50, 27);
            nudSaturdayPortions.TabIndex = 35;
            nudSaturdayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudSaturdayPortions.Visible = false;
            nudSaturdayPortions.ValueChanged += nudSaturdayPortions_ValueChanged;
            // 
            // nudSundayPortions
            // 
            nudSundayPortions.Location = new Point(90, 377);
            nudSundayPortions.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudSundayPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSundayPortions.Name = "nudSundayPortions";
            nudSundayPortions.Size = new Size(50, 27);
            nudSundayPortions.TabIndex = 36;
            nudSundayPortions.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudSundayPortions.Visible = false;
            nudSundayPortions.ValueChanged += nudSundayPortions_ValueChanged;
            // 
            // frmMealPlanner
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cmdValidate;
            ClientSize = new Size(589, 458);
            Controls.Add(nudSundayPortions);
            Controls.Add(nudSaturdayPortions);
            Controls.Add(nudFridayPortions);
            Controls.Add(nudThursdayPortions);
            Controls.Add(nudWednesdayPortions);
            Controls.Add(nudTuesdayPortions);
            Controls.Add(nudMondayPortions);
            Controls.Add(cmdSundayCooked);
            Controls.Add(cmdSaturdayCooked);
            Controls.Add(cmdFridayCooked);
            Controls.Add(cmdThursdayCooked);
            Controls.Add(cmdWednesdayCooked);
            Controls.Add(cmdTuesdayCooked);
            Controls.Add(cmdMondayCooked);
            Controls.Add(cmdSaturdayCancelled);
            Controls.Add(cmdFridayCancelled);
            Controls.Add(cmdThursdayCancelled);
            Controls.Add(cmdSundayCancelled);
            Controls.Add(cmdWednesdayCancelled);
            Controls.Add(cmdTuesdayCancelled);
            Controls.Add(cmdMondayCancelled);
            Controls.Add(lblSunday);
            Controls.Add(lblSaturday);
            Controls.Add(lblFriday);
            Controls.Add(lblThursday);
            Controls.Add(lblWednesday);
            Controls.Add(lblTuesday);
            Controls.Add(lblMonday);
            Controls.Add(lblSundayRecipe);
            Controls.Add(lblSaturdayRecipe);
            Controls.Add(lblFridayRecipe);
            Controls.Add(lblThursdayRecipe);
            Controls.Add(lblWednesdayRecipe);
            Controls.Add(lblTuesdayRecipe);
            Controls.Add(lblMondayRecipe);
            Controls.Add(cmdValidate);
            Controls.Add(lblHowToUse);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMealPlanner";
            StartPosition = FormStartPosition.Manual;
            Text = "Planificateur de repas";
            TopMost = true;
            Load += frmMealPlanner_Load;
            ((System.ComponentModel.ISupportInitialize)nudMondayPortions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTuesdayPortions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWednesdayPortions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudThursdayPortions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFridayPortions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSaturdayPortions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSundayPortions).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cmdValidate;
        private System.Windows.Forms.Label lblHowToUse;
        private System.Windows.Forms.Label lblMondayRecipe;
        private System.Windows.Forms.Label lblTuesdayRecipe;
        private System.Windows.Forms.Label lblWednesdayRecipe;
        private System.Windows.Forms.Label lblThursdayRecipe;
        private System.Windows.Forms.Label lblFridayRecipe;
        private System.Windows.Forms.Label lblSaturdayRecipe;
        private System.Windows.Forms.Label lblSundayRecipe;
        private System.Windows.Forms.Label lblMonday;
        private System.Windows.Forms.Label lblTuesday;
        private System.Windows.Forms.Label lblWednesday;
        private System.Windows.Forms.Label lblThursday;
        private System.Windows.Forms.Label lblFriday;
        private System.Windows.Forms.Label lblSaturday;
        private System.Windows.Forms.Label lblSunday;
        private System.Windows.Forms.Button cmdMondayCancelled;
        private System.Windows.Forms.Button cmdTuesdayCancelled;
        private System.Windows.Forms.Button cmdWednesdayCancelled;
        private System.Windows.Forms.Button cmdSundayCancelled;
        private System.Windows.Forms.Button cmdSaturdayCancelled;
        private System.Windows.Forms.Button cmdFridayCancelled;
        private System.Windows.Forms.Button cmdThursdayCancelled;
        private System.Windows.Forms.Button cmdMondayCooked;
        private System.Windows.Forms.Button cmdTuesdayCooked;
        private System.Windows.Forms.Button cmdWednesdayCooked;
        private System.Windows.Forms.Button cmdThursdayCooked;
        private System.Windows.Forms.Button cmdFridayCooked;
        private System.Windows.Forms.Button cmdSaturdayCooked;
        private System.Windows.Forms.Button cmdSundayCooked;
        private System.Windows.Forms.NumericUpDown nudMondayPortions;
        private System.Windows.Forms.NumericUpDown nudTuesdayPortions;
        private System.Windows.Forms.NumericUpDown nudWednesdayPortions;
        private System.Windows.Forms.NumericUpDown nudThursdayPortions;
        private System.Windows.Forms.NumericUpDown nudFridayPortions;
        private System.Windows.Forms.NumericUpDown nudSaturdayPortions;
        private System.Windows.Forms.NumericUpDown nudSundayPortions;
    }
}