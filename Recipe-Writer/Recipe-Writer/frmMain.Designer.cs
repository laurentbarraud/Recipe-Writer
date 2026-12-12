namespace Recipe_Writer
{
    partial class frmMain
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            txtTitleSearch = new TextBox();
            pnlInstructions = new Panel();
            nudPortions = new NumericUpDown();
            lblPortions = new Label();
            lstSearchResults = new ListBox();
            cmsRecipeResult = new ContextMenuStrip(components);
            newRecipe = new ToolStripMenuItem();
            editThisRecipesInfos = new ToolStripMenuItem();
            deleteThisRecipe = new ToolStripMenuItem();
            exportThisRecipeToAWebPage = new ToolStripMenuItem();
            planRecipeOn = new ToolStripMenuItem();
            mondayToolStripMenuItem = new ToolStripMenuItem();
            tuesdayToolStripMenuItem = new ToolStripMenuItem();
            wednesdayToolStripMenuItem = new ToolStripMenuItem();
            thursdayToolStripMenuItem = new ToolStripMenuItem();
            fridayToolStripMenuItem = new ToolStripMenuItem();
            saturdayToolStripMenuItem = new ToolStripMenuItem();
            sundayToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            addIngredientToThisRecipe = new ToolStripMenuItem();
            deleteSelectedIngredientFromThisRecipe = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            addInstructionToThisRecipe = new ToolStripMenuItem();
            editSelectedInstruction = new ToolStripMenuItem();
            deleteSelectedInstruction = new ToolStripMenuItem();
            increaseInstructionFontSize = new ToolStripMenuItem();
            decreaseInstructionFontSize = new ToolStripMenuItem();
            cmbRecipeIngredients = new ComboBox();
            lblCompletionTime = new Label();
            ofdAssociatedImage = new OpenFileDialog();
            pnlSlideMenu = new Panel();
            chkFilterRecipesForThreeStars = new CheckBox();
            chkFilterRecipesForSmallBudget = new CheckBox();
            lblSearchByIngredients = new Label();
            lblSearchIngredient3 = new Label();
            lblSearchIngredient2 = new Label();
            lblSearchIngredient1 = new Label();
            txtSearchIngredient3 = new TextBox();
            txtSearchIngredient2 = new TextBox();
            txtSearchIngredient1 = new TextBox();
            cmdingredientSearch = new Button();
            pnlScore = new Panel();
            picScore3 = new PictureBox();
            picScore2 = new PictureBox();
            picScore1 = new PictureBox();
            ttpRecipeReadyToCookStatus = new ToolTip(components);
            saveFileDialog1 = new SaveFileDialog();
            cmdTitleSearch = new Button();
            cmdMealPlanner = new Button();
            cmdInventory = new Button();
            cmdSearchByIngredient = new Button();
            picLowBudget = new PictureBox();
            picRecipe = new PictureBox();
            cmdNewRecipe = new Button();
            picRecipeReadyToCookStatus = new PictureBox();
            cmdSettings = new Button();
            picCompletionTime = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nudPortions).BeginInit();
            cmsRecipeResult.SuspendLayout();
            pnlSlideMenu.SuspendLayout();
            pnlScore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picScore3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picScore2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picScore1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLowBudget).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picRecipe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picRecipeReadyToCookStatus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCompletionTime).BeginInit();
            SuspendLayout();
            // 
            // txtTitleSearch
            // 
            txtTitleSearch.Font = new Font("Microsoft Sans Serif", 10.2F);
            txtTitleSearch.Location = new Point(143, 39);
            txtTitleSearch.MaxLength = 200;
            txtTitleSearch.Name = "txtTitleSearch";
            txtTitleSearch.Size = new Size(264, 27);
            txtTitleSearch.TabIndex = 1;
            txtTitleSearch.KeyDown += txtTitleSearch_KeyDown;
            // 
            // pnlInstructions
            // 
            pnlInstructions.AutoScroll = true;
            pnlInstructions.BorderStyle = BorderStyle.FixedSingle;
            pnlInstructions.Location = new Point(79, 280);
            pnlInstructions.Name = "pnlInstructions";
            pnlInstructions.Size = new Size(619, 308);
            pnlInstructions.TabIndex = 6;
            pnlInstructions.Visible = false;
            pnlInstructions.MouseDown += pnlInstructions_MouseDown;
            pnlInstructions.MouseEnter += pnlInstructions_MouseEnter;
            pnlInstructions.MouseMove += pnlInstructions_MouseMove;
            pnlInstructions.PreviewKeyDown += pnlInstructions_PreviewKeyDown;
            // 
            // nudPortions
            // 
            nudPortions.Font = new Font("Microsoft Sans Serif", 10.2F);
            nudPortions.Location = new Point(298, 238);
            nudPortions.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudPortions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPortions.Name = "nudPortions";
            nudPortions.Size = new Size(42, 27);
            nudPortions.TabIndex = 5;
            nudPortions.Value = new decimal(new int[] { 3, 0, 0, 0 });
            nudPortions.Visible = false;
            nudPortions.ValueChanged += nudPortions_ValueChanged;
            // 
            // lblPortions
            // 
            lblPortions.Font = new Font("Microsoft Sans Serif", 9F);
            lblPortions.ImeMode = ImeMode.NoControl;
            lblPortions.Location = new Point(350, 244);
            lblPortions.Name = "lblPortions";
            lblPortions.Size = new Size(77, 22);
            lblPortions.TabIndex = 25;
            lblPortions.Text = "portions";
            lblPortions.Visible = false;
            // 
            // lstSearchResults
            // 
            lstSearchResults.ContextMenuStrip = cmsRecipeResult;
            lstSearchResults.Enabled = false;
            lstSearchResults.FormattingEnabled = true;
            lstSearchResults.Location = new Point(84, 101);
            lstSearchResults.Name = "lstSearchResults";
            lstSearchResults.Size = new Size(378, 84);
            lstSearchResults.TabIndex = 3;
            lstSearchResults.SelectedIndexChanged += lstSearchResults_SelectedIndexChanged;
            lstSearchResults.DoubleClick += lstSearchResults_DoubleClick;
            lstSearchResults.MouseMove += lstSearchResults_MouseMove;
            // 
            // cmsRecipeResult
            // 
            cmsRecipeResult.ImageScalingSize = new Size(20, 20);
            cmsRecipeResult.Items.AddRange(new ToolStripItem[] { newRecipe, editThisRecipesInfos, deleteThisRecipe, exportThisRecipeToAWebPage, planRecipeOn, toolStripSeparator1, addIngredientToThisRecipe, deleteSelectedIngredientFromThisRecipe, toolStripSeparator2, addInstructionToThisRecipe, editSelectedInstruction, deleteSelectedInstruction, increaseInstructionFontSize, decreaseInstructionFontSize });
            cmsRecipeResult.Name = "cmsRecipeResult";
            cmsRecipeResult.Size = new Size(418, 328);
            // 
            // newRecipe
            // 
            newRecipe.Image = Resources.new_recipe;
            newRecipe.Name = "newRecipe";
            newRecipe.Size = new Size(417, 26);
            newRecipe.Text = "Nouvelle recette";
            newRecipe.Click += newRecipeToolStripMenuItem_Click;
            // 
            // editThisRecipesInfos
            // 
            editThisRecipesInfos.Image = (Image)resources.GetObject("editThisRecipesInfos.Image");
            editThisRecipesInfos.Name = "editThisRecipesInfos";
            editThisRecipesInfos.Size = new Size(417, 26);
            editThisRecipesInfos.Text = "Modifier les infos de base de la recette";
            editThisRecipesInfos.Visible = false;
            editThisRecipesInfos.Click += editThisRecipesInfosToolStripMenuItem_Click;
            // 
            // deleteThisRecipe
            // 
            deleteThisRecipe.Image = (Image)resources.GetObject("deleteThisRecipe.Image");
            deleteThisRecipe.Name = "deleteThisRecipe";
            deleteThisRecipe.Size = new Size(417, 26);
            deleteThisRecipe.Text = "Supprimer cette recette";
            deleteThisRecipe.Visible = false;
            deleteThisRecipe.Click += deleteThisRecipeToolStripMenuItem_Click;
            // 
            // exportThisRecipeToAWebPage
            // 
            exportThisRecipeToAWebPage.Image = Resources.export_db_to_html;
            exportThisRecipeToAWebPage.Name = "exportThisRecipeToAWebPage";
            exportThisRecipeToAWebPage.Size = new Size(417, 26);
            exportThisRecipeToAWebPage.Text = "Exporter cette recette en une page web";
            exportThisRecipeToAWebPage.Visible = false;
            exportThisRecipeToAWebPage.Click += exportThisRecipeToAWebPageToolStripMenuItem_Click;
            // 
            // planRecipeOn
            // 
            planRecipeOn.DropDownItems.AddRange(new ToolStripItem[] { mondayToolStripMenuItem, tuesdayToolStripMenuItem, wednesdayToolStripMenuItem, thursdayToolStripMenuItem, fridayToolStripMenuItem, saturdayToolStripMenuItem, sundayToolStripMenuItem });
            planRecipeOn.Image = Resources.plan_recipe_into_planner;
            planRecipeOn.Name = "planRecipeOn";
            planRecipeOn.Size = new Size(417, 26);
            planRecipeOn.Text = "Planifier la recette pour le";
            planRecipeOn.Visible = false;
            // 
            // mondayToolStripMenuItem
            // 
            mondayToolStripMenuItem.Name = "mondayToolStripMenuItem";
            mondayToolStripMenuItem.Size = new Size(159, 26);
            mondayToolStripMenuItem.Text = "Lundi";
            mondayToolStripMenuItem.Click += mondayToolStripMenuItem_Click;
            // 
            // tuesdayToolStripMenuItem
            // 
            tuesdayToolStripMenuItem.Name = "tuesdayToolStripMenuItem";
            tuesdayToolStripMenuItem.Size = new Size(159, 26);
            tuesdayToolStripMenuItem.Text = "Mardi";
            tuesdayToolStripMenuItem.Click += tuesdayToolStripMenuItem_Click;
            // 
            // wednesdayToolStripMenuItem
            // 
            wednesdayToolStripMenuItem.Name = "wednesdayToolStripMenuItem";
            wednesdayToolStripMenuItem.Size = new Size(159, 26);
            wednesdayToolStripMenuItem.Text = "Mercredi";
            wednesdayToolStripMenuItem.Click += wednesdayToolStripMenuItem_Click;
            // 
            // thursdayToolStripMenuItem
            // 
            thursdayToolStripMenuItem.Name = "thursdayToolStripMenuItem";
            thursdayToolStripMenuItem.Size = new Size(159, 26);
            thursdayToolStripMenuItem.Text = "Jeudi";
            thursdayToolStripMenuItem.Click += thursdayToolStripMenuItem_Click;
            // 
            // fridayToolStripMenuItem
            // 
            fridayToolStripMenuItem.Name = "fridayToolStripMenuItem";
            fridayToolStripMenuItem.Size = new Size(159, 26);
            fridayToolStripMenuItem.Text = "Vendredi";
            fridayToolStripMenuItem.Click += fridayToolStripMenuItem_Click;
            // 
            // saturdayToolStripMenuItem
            // 
            saturdayToolStripMenuItem.Name = "saturdayToolStripMenuItem";
            saturdayToolStripMenuItem.Size = new Size(159, 26);
            saturdayToolStripMenuItem.Text = "Samedi";
            saturdayToolStripMenuItem.Click += saturdayToolStripMenuItem_Click;
            // 
            // sundayToolStripMenuItem
            // 
            sundayToolStripMenuItem.Name = "sundayToolStripMenuItem";
            sundayToolStripMenuItem.Size = new Size(159, 26);
            sundayToolStripMenuItem.Text = "Dimanche";
            sundayToolStripMenuItem.Click += sundayToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(414, 6);
            toolStripSeparator1.Visible = false;
            // 
            // addIngredientToThisRecipe
            // 
            addIngredientToThisRecipe.Image = Resources.add_new_ingredient_into_db;
            addIngredientToThisRecipe.Name = "addIngredientToThisRecipe";
            addIngredientToThisRecipe.Size = new Size(417, 26);
            addIngredientToThisRecipe.Text = "Ajouter un ingrédient à cette recette";
            addIngredientToThisRecipe.Visible = false;
            addIngredientToThisRecipe.Click += addIngredientToThisRecipe_Click;
            // 
            // deleteSelectedIngredientFromThisRecipe
            // 
            deleteSelectedIngredientFromThisRecipe.Image = Resources.delete;
            deleteSelectedIngredientFromThisRecipe.Name = "deleteSelectedIngredientFromThisRecipe";
            deleteSelectedIngredientFromThisRecipe.Size = new Size(417, 26);
            deleteSelectedIngredientFromThisRecipe.Text = "Supprimer l'ingrédient sélectionné de cette recette";
            deleteSelectedIngredientFromThisRecipe.Visible = false;
            deleteSelectedIngredientFromThisRecipe.Click += deleteSelectedIngredientFromThisRecipe_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(414, 6);
            toolStripSeparator2.Visible = false;
            // 
            // addInstructionToThisRecipe
            // 
            addInstructionToThisRecipe.Image = Resources.new_instruction;
            addInstructionToThisRecipe.Name = "addInstructionToThisRecipe";
            addInstructionToThisRecipe.Size = new Size(417, 26);
            addInstructionToThisRecipe.Text = "Ajouter une instruction à la recette";
            addInstructionToThisRecipe.Visible = false;
            addInstructionToThisRecipe.Click += addInstructionToThisRecipe_Click;
            // 
            // editSelectedInstruction
            // 
            editSelectedInstruction.Image = (Image)resources.GetObject("editSelectedInstruction.Image");
            editSelectedInstruction.Name = "editSelectedInstruction";
            editSelectedInstruction.Size = new Size(417, 26);
            editSelectedInstruction.Text = "Modifier l'instruction sélectionnée";
            editSelectedInstruction.Visible = false;
            editSelectedInstruction.Click += editSelectedInstruction_Click;
            // 
            // deleteSelectedInstruction
            // 
            deleteSelectedInstruction.Image = Resources.delete;
            deleteSelectedInstruction.Name = "deleteSelectedInstruction";
            deleteSelectedInstruction.Size = new Size(417, 26);
            deleteSelectedInstruction.Text = "Supprimer l'instruction sélectionnée";
            deleteSelectedInstruction.Visible = false;
            deleteSelectedInstruction.Click += deleteSelectedInstruction_Click;
            // 
            // increaseInstructionFontSize
            // 
            increaseInstructionFontSize.Image = (Image)resources.GetObject("increaseInstructionFontSize.Image");
            increaseInstructionFontSize.Name = "increaseInstructionFontSize";
            increaseInstructionFontSize.Size = new Size(417, 26);
            increaseInstructionFontSize.Text = "Augmenter la taille des instructions";
            increaseInstructionFontSize.Visible = false;
            increaseInstructionFontSize.Click += increaseInstructionFontSize_Click;
            // 
            // decreaseInstructionFontSize
            // 
            decreaseInstructionFontSize.Image = (Image)resources.GetObject("decreaseInstructionFontSize.Image");
            decreaseInstructionFontSize.Name = "decreaseInstructionFontSize";
            decreaseInstructionFontSize.Size = new Size(417, 26);
            decreaseInstructionFontSize.Text = "Diminuer la taille des instructions";
            decreaseInstructionFontSize.Visible = false;
            decreaseInstructionFontSize.Click += decreaseInstructionFontSize_Click;
            // 
            // cmbRecipeIngredients
            // 
            cmbRecipeIngredients.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecipeIngredients.FlatStyle = FlatStyle.Flat;
            cmbRecipeIngredients.FormattingEnabled = true;
            cmbRecipeIngredients.Location = new Point(86, 238);
            cmbRecipeIngredients.Name = "cmbRecipeIngredients";
            cmbRecipeIngredients.Size = new Size(192, 28);
            cmbRecipeIngredients.TabIndex = 4;
            cmbRecipeIngredients.Visible = false;
            cmbRecipeIngredients.SelectedIndexChanged += cmbRecipeIngredients_SelectedIndexChanged;
            // 
            // lblCompletionTime
            // 
            lblCompletionTime.Font = new Font("Microsoft Sans Serif", 9F);
            lblCompletionTime.ImeMode = ImeMode.NoControl;
            lblCompletionTime.Location = new Point(143, 202);
            lblCompletionTime.Name = "lblCompletionTime";
            lblCompletionTime.Size = new Size(81, 23);
            lblCompletionTime.TabIndex = 24;
            lblCompletionTime.Text = "20 min.";
            lblCompletionTime.Visible = false;
            // 
            // ofdAssociatedImage
            // 
            ofdAssociatedImage.DefaultExt = "\"Tous les types d'images|*.bmp;*.jpg;*.jpeg;*.png;*.tif;*.tiff\"";
            ofdAssociatedImage.FileName = "openFileDialog1";
            ofdAssociatedImage.Filter = "jpg|*.jpg;*.jpeg|png|*.png|bmp|*.bmp|gif|*.gif|tiff|*.tif;*.tiff|Tous les types d'images|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff";
            ofdAssociatedImage.FilterIndex = 6;
            ofdAssociatedImage.InitialDirectory = "@\"C:\\\"";
            ofdAssociatedImage.Title = "Associer une image d'illustration à cette recette";
            // 
            // pnlSlideMenu
            // 
            pnlSlideMenu.BackColor = SystemColors.Window;
            pnlSlideMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlSlideMenu.Controls.Add(chkFilterRecipesForThreeStars);
            pnlSlideMenu.Controls.Add(chkFilterRecipesForSmallBudget);
            pnlSlideMenu.Controls.Add(lblSearchByIngredients);
            pnlSlideMenu.Controls.Add(lblSearchIngredient3);
            pnlSlideMenu.Controls.Add(lblSearchIngredient2);
            pnlSlideMenu.Controls.Add(lblSearchIngredient1);
            pnlSlideMenu.Controls.Add(txtSearchIngredient3);
            pnlSlideMenu.Controls.Add(txtSearchIngredient2);
            pnlSlideMenu.Controls.Add(txtSearchIngredient1);
            pnlSlideMenu.Controls.Add(cmdingredientSearch);
            pnlSlideMenu.Location = new Point(79, 100);
            pnlSlideMenu.Name = "pnlSlideMenu";
            pnlSlideMenu.Size = new Size(409, 204);
            pnlSlideMenu.TabIndex = 19;
            pnlSlideMenu.Visible = false;
            // 
            // chkFilterRecipesForThreeStars
            // 
            chkFilterRecipesForThreeStars.AutoSize = true;
            chkFilterRecipesForThreeStars.CheckAlign = ContentAlignment.MiddleRight;
            chkFilterRecipesForThreeStars.Font = new Font("Microsoft Sans Serif", 7.8F);
            chkFilterRecipesForThreeStars.ImeMode = ImeMode.NoControl;
            chkFilterRecipesForThreeStars.Location = new Point(204, 158);
            chkFilterRecipesForThreeStars.Name = "chkFilterRecipesForThreeStars";
            chkFilterRecipesForThreeStars.Size = new Size(79, 20);
            chkFilterRecipesForThreeStars.TabIndex = 15;
            chkFilterRecipesForThreeStars.Text = "3 étoiles";
            chkFilterRecipesForThreeStars.UseVisualStyleBackColor = true;
            // 
            // chkFilterRecipesForSmallBudget
            // 
            chkFilterRecipesForSmallBudget.AutoSize = true;
            chkFilterRecipesForSmallBudget.BackgroundImageLayout = ImageLayout.Zoom;
            chkFilterRecipesForSmallBudget.CheckAlign = ContentAlignment.MiddleRight;
            chkFilterRecipesForSmallBudget.Font = new Font("Microsoft Sans Serif", 7.8F);
            chkFilterRecipesForSmallBudget.ImeMode = ImeMode.NoControl;
            chkFilterRecipesForSmallBudget.Location = new Point(28, 159);
            chkFilterRecipesForSmallBudget.Name = "chkFilterRecipesForSmallBudget";
            chkFilterRecipesForSmallBudget.Size = new Size(100, 20);
            chkFilterRecipesForSmallBudget.TabIndex = 14;
            chkFilterRecipesForSmallBudget.Text = "Petit budget";
            chkFilterRecipesForSmallBudget.UseVisualStyleBackColor = true;
            // 
            // lblSearchByIngredients
            // 
            lblSearchByIngredients.AutoSize = true;
            lblSearchByIngredients.Font = new Font("Microsoft Sans Serif", 9F);
            lblSearchByIngredients.ImeMode = ImeMode.NoControl;
            lblSearchByIngredients.Location = new Point(134, 9);
            lblSearchByIngredients.Name = "lblSearchByIngredients";
            lblSearchByIngredients.Size = new Size(180, 18);
            lblSearchByIngredients.TabIndex = 19;
            lblSearchByIngredients.Text = "Recherche par ingrédients";
            // 
            // lblSearchIngredient3
            // 
            lblSearchIngredient3.AutoSize = true;
            lblSearchIngredient3.Font = new Font("Microsoft Sans Serif", 9F);
            lblSearchIngredient3.ImeMode = ImeMode.NoControl;
            lblSearchIngredient3.Location = new Point(25, 110);
            lblSearchIngredient3.Name = "lblSearchIngredient3";
            lblSearchIngredient3.Size = new Size(99, 18);
            lblSearchIngredient3.TabIndex = 23;
            lblSearchIngredient3.Text = "Ingrédient #3 :";
            lblSearchIngredient3.Click += lblSearchIngredient3_Click;
            // 
            // lblSearchIngredient2
            // 
            lblSearchIngredient2.AutoSize = true;
            lblSearchIngredient2.Font = new Font("Microsoft Sans Serif", 9F);
            lblSearchIngredient2.ImeMode = ImeMode.NoControl;
            lblSearchIngredient2.Location = new Point(25, 78);
            lblSearchIngredient2.Name = "lblSearchIngredient2";
            lblSearchIngredient2.Size = new Size(99, 18);
            lblSearchIngredient2.TabIndex = 21;
            lblSearchIngredient2.Text = "Ingrédient #2 :";
            lblSearchIngredient2.Click += lblSearchIngredient2_Click;
            // 
            // lblSearchIngredient1
            // 
            lblSearchIngredient1.AutoSize = true;
            lblSearchIngredient1.Font = new Font("Microsoft Sans Serif", 9F);
            lblSearchIngredient1.ImeMode = ImeMode.NoControl;
            lblSearchIngredient1.Location = new Point(25, 43);
            lblSearchIngredient1.Name = "lblSearchIngredient1";
            lblSearchIngredient1.Size = new Size(99, 18);
            lblSearchIngredient1.TabIndex = 20;
            lblSearchIngredient1.Text = "Ingrédient #1 :";
            lblSearchIngredient1.Click += lblSearchIngredient1_Click;
            // 
            // txtSearchIngredient3
            // 
            txtSearchIngredient3.Location = new Point(169, 109);
            txtSearchIngredient3.Name = "txtSearchIngredient3";
            txtSearchIngredient3.Size = new Size(228, 27);
            txtSearchIngredient3.TabIndex = 13;
            txtSearchIngredient3.PreviewKeyDown += txtSearchIngredient3_PreviewKeyDown;
            // 
            // txtSearchIngredient2
            // 
            txtSearchIngredient2.Location = new Point(169, 74);
            txtSearchIngredient2.Name = "txtSearchIngredient2";
            txtSearchIngredient2.Size = new Size(228, 27);
            txtSearchIngredient2.TabIndex = 12;
            txtSearchIngredient2.PreviewKeyDown += txtSearchIngredient2_PreviewKeyDown;
            // 
            // txtSearchIngredient1
            // 
            txtSearchIngredient1.Location = new Point(169, 43);
            txtSearchIngredient1.Name = "txtSearchIngredient1";
            txtSearchIngredient1.Size = new Size(228, 27);
            txtSearchIngredient1.TabIndex = 11;
            txtSearchIngredient1.PreviewKeyDown += txtSearchIngredient1_PreviewKeyDown;
            // 
            // cmdingredientSearch
            // 
            cmdingredientSearch.BackgroundImage = (Image)resources.GetObject("cmdingredientSearch.BackgroundImage");
            cmdingredientSearch.BackgroundImageLayout = ImageLayout.Zoom;
            cmdingredientSearch.Cursor = Cursors.Hand;
            cmdingredientSearch.FlatAppearance.BorderSize = 0;
            cmdingredientSearch.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdingredientSearch.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdingredientSearch.FlatStyle = FlatStyle.Flat;
            cmdingredientSearch.ImeMode = ImeMode.NoControl;
            cmdingredientSearch.Location = new Point(357, 143);
            cmdingredientSearch.Name = "cmdingredientSearch";
            cmdingredientSearch.Size = new Size(40, 40);
            cmdingredientSearch.TabIndex = 16;
            cmdingredientSearch.UseVisualStyleBackColor = true;
            cmdingredientSearch.Click += cmdingredientSearch_Click;
            // 
            // pnlScore
            // 
            pnlScore.Controls.Add(picScore3);
            pnlScore.Controls.Add(picScore2);
            pnlScore.Controls.Add(picScore1);
            pnlScore.Location = new Point(494, 190);
            pnlScore.Name = "pnlScore";
            pnlScore.Size = new Size(204, 35);
            pnlScore.TabIndex = 17;
            pnlScore.Visible = false;
            pnlScore.MouseLeave += pnlScore_MouseLeave;
            pnlScore.MouseHover += pnlScore_MouseHover;
            // 
            // picScore3
            // 
            picScore3.BackgroundImage = Resources._1_star_disabled;
            picScore3.BackgroundImageLayout = ImageLayout.Zoom;
            picScore3.Cursor = Cursors.Hand;
            picScore3.ImeMode = ImeMode.NoControl;
            picScore3.Location = new Point(112, 3);
            picScore3.Name = "picScore3";
            picScore3.Size = new Size(36, 29);
            picScore3.SizeMode = PictureBoxSizeMode.Zoom;
            picScore3.TabIndex = 7;
            picScore3.TabStop = false;
            picScore3.Visible = false;
            picScore3.Click += picScore3_Click;
            picScore3.MouseHover += picScore3_MouseHover;
            // 
            // picScore2
            // 
            picScore2.BackgroundImage = Resources._1_star_disabled;
            picScore2.BackgroundImageLayout = ImageLayout.Zoom;
            picScore2.Cursor = Cursors.Hand;
            picScore2.ImeMode = ImeMode.NoControl;
            picScore2.Location = new Point(79, 3);
            picScore2.Name = "picScore2";
            picScore2.Size = new Size(36, 29);
            picScore2.SizeMode = PictureBoxSizeMode.Zoom;
            picScore2.TabIndex = 8;
            picScore2.TabStop = false;
            picScore2.Visible = false;
            picScore2.Click += picScore2_Click;
            picScore2.MouseHover += picScore2_MouseHover;
            // 
            // picScore1
            // 
            picScore1.BackgroundImage = Resources._1_star_disabled;
            picScore1.BackgroundImageLayout = ImageLayout.Zoom;
            picScore1.Cursor = Cursors.Hand;
            picScore1.ImeMode = ImeMode.NoControl;
            picScore1.Location = new Point(46, 3);
            picScore1.Name = "picScore1";
            picScore1.Size = new Size(36, 29);
            picScore1.SizeMode = PictureBoxSizeMode.Zoom;
            picScore1.TabIndex = 9;
            picScore1.TabStop = false;
            picScore1.Visible = false;
            picScore1.Click += picScore1_Click;
            picScore1.MouseHover += picScore1_MouseHover;
            // 
            // ttpRecipeReadyToCookStatus
            // 
            ttpRecipeReadyToCookStatus.AutoPopDelay = 10000;
            ttpRecipeReadyToCookStatus.InitialDelay = 500;
            ttpRecipeReadyToCookStatus.ReshowDelay = 500;
            // 
            // cmdTitleSearch
            // 
            cmdTitleSearch.BackColor = Color.Transparent;
            cmdTitleSearch.BackgroundImage = Resources.search;
            cmdTitleSearch.BackgroundImageLayout = ImageLayout.Zoom;
            cmdTitleSearch.Cursor = Cursors.Hand;
            cmdTitleSearch.FlatAppearance.BorderSize = 0;
            cmdTitleSearch.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdTitleSearch.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdTitleSearch.FlatStyle = FlatStyle.Flat;
            cmdTitleSearch.ImeMode = ImeMode.NoControl;
            cmdTitleSearch.Location = new Point(422, 32);
            cmdTitleSearch.Name = "cmdTitleSearch";
            cmdTitleSearch.Size = new Size(40, 39);
            cmdTitleSearch.TabIndex = 2;
            cmdTitleSearch.UseVisualStyleBackColor = false;
            cmdTitleSearch.Click += cmdTitleSearch_Click;
            // 
            // cmdMealPlanner
            // 
            cmdMealPlanner.BackgroundImage = Resources.planner;
            cmdMealPlanner.BackgroundImageLayout = ImageLayout.Zoom;
            cmdMealPlanner.Cursor = Cursors.Hand;
            cmdMealPlanner.FlatAppearance.BorderSize = 0;
            cmdMealPlanner.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdMealPlanner.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdMealPlanner.FlatStyle = FlatStyle.Flat;
            cmdMealPlanner.Font = new Font("Microsoft Sans Serif", 9F);
            cmdMealPlanner.ImeMode = ImeMode.NoControl;
            cmdMealPlanner.Location = new Point(9, 217);
            cmdMealPlanner.Name = "cmdMealPlanner";
            cmdMealPlanner.Size = new Size(60, 50);
            cmdMealPlanner.TabIndex = 9;
            cmdMealPlanner.UseVisualStyleBackColor = true;
            cmdMealPlanner.Click += cmdMealPlanner_Click;
            cmdMealPlanner.MouseEnter += cmdMealPlanner_MouseEnter;
            cmdMealPlanner.MouseLeave += cmdMealPlanner_MouseLeave;
            // 
            // cmdInventory
            // 
            cmdInventory.BackgroundImage = (Image)resources.GetObject("cmdInventory.BackgroundImage");
            cmdInventory.BackgroundImageLayout = ImageLayout.Zoom;
            cmdInventory.Cursor = Cursors.Hand;
            cmdInventory.FlatAppearance.BorderSize = 0;
            cmdInventory.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdInventory.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdInventory.FlatStyle = FlatStyle.Flat;
            cmdInventory.Font = new Font("Microsoft Sans Serif", 9F);
            cmdInventory.ImeMode = ImeMode.NoControl;
            cmdInventory.Location = new Point(9, 159);
            cmdInventory.Name = "cmdInventory";
            cmdInventory.Size = new Size(60, 50);
            cmdInventory.TabIndex = 8;
            cmdInventory.UseVisualStyleBackColor = true;
            cmdInventory.Click += cmdInventory_Click;
            cmdInventory.MouseEnter += cmdInventory_MouseEnter;
            cmdInventory.MouseLeave += cmdInventory_MouseLeave;
            // 
            // cmdSearchByIngredient
            // 
            cmdSearchByIngredient.BackgroundImage = (Image)resources.GetObject("cmdSearchByIngredient.BackgroundImage");
            cmdSearchByIngredient.BackgroundImageLayout = ImageLayout.Zoom;
            cmdSearchByIngredient.Cursor = Cursors.Hand;
            cmdSearchByIngredient.FlatAppearance.BorderSize = 0;
            cmdSearchByIngredient.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdSearchByIngredient.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdSearchByIngredient.FlatStyle = FlatStyle.Flat;
            cmdSearchByIngredient.Font = new Font("Microsoft Sans Serif", 9F);
            cmdSearchByIngredient.ImeMode = ImeMode.NoControl;
            cmdSearchByIngredient.Location = new Point(11, 98);
            cmdSearchByIngredient.Name = "cmdSearchByIngredient";
            cmdSearchByIngredient.Size = new Size(60, 50);
            cmdSearchByIngredient.TabIndex = 7;
            cmdSearchByIngredient.UseVisualStyleBackColor = true;
            cmdSearchByIngredient.Click += cmdSearchByIngredient_Click;
            cmdSearchByIngredient.MouseEnter += cmdSearchByIngredient_MouseEnter;
            cmdSearchByIngredient.MouseLeave += cmdSearchByIngredient_MouseLeave;
            // 
            // picLowBudget
            // 
            picLowBudget.BackgroundImage = Resources.lowBudget;
            picLowBudget.BackgroundImageLayout = ImageLayout.Zoom;
            picLowBudget.ImeMode = ImeMode.NoControl;
            picLowBudget.Location = new Point(476, 235);
            picLowBudget.Name = "picLowBudget";
            picLowBudget.Size = new Size(35, 30);
            picLowBudget.TabIndex = 12;
            picLowBudget.TabStop = false;
            picLowBudget.Visible = false;
            // 
            // picRecipe
            // 
            picRecipe.BackgroundImageLayout = ImageLayout.Zoom;
            picRecipe.BorderStyle = BorderStyle.FixedSingle;
            picRecipe.ImeMode = ImeMode.NoControl;
            picRecipe.Location = new Point(494, 29);
            picRecipe.Name = "picRecipe";
            picRecipe.Size = new Size(204, 153);
            picRecipe.SizeMode = PictureBoxSizeMode.Zoom;
            picRecipe.TabIndex = 2;
            picRecipe.TabStop = false;
            picRecipe.Visible = false;
            picRecipe.Click += picRecipe_Click;
            // 
            // cmdNewRecipe
            // 
            cmdNewRecipe.BackgroundImage = Resources.new_recipe;
            cmdNewRecipe.BackgroundImageLayout = ImageLayout.Zoom;
            cmdNewRecipe.Cursor = Cursors.Hand;
            cmdNewRecipe.FlatAppearance.BorderSize = 0;
            cmdNewRecipe.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdNewRecipe.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdNewRecipe.FlatStyle = FlatStyle.Flat;
            cmdNewRecipe.Font = new Font("Microsoft Sans Serif", 9F);
            cmdNewRecipe.ImeMode = ImeMode.NoControl;
            cmdNewRecipe.Location = new Point(84, 32);
            cmdNewRecipe.Name = "cmdNewRecipe";
            cmdNewRecipe.Size = new Size(40, 40);
            cmdNewRecipe.TabIndex = 0;
            cmdNewRecipe.UseVisualStyleBackColor = true;
            cmdNewRecipe.Click += cmdNewRecipe_Click;
            // 
            // picRecipeReadyToCookStatus
            // 
            picRecipeReadyToCookStatus.BackgroundImageLayout = ImageLayout.Zoom;
            picRecipeReadyToCookStatus.ImeMode = ImeMode.NoControl;
            picRecipeReadyToCookStatus.Location = new Point(430, 232);
            picRecipeReadyToCookStatus.Name = "picRecipeReadyToCookStatus";
            picRecipeReadyToCookStatus.Size = new Size(31, 35);
            picRecipeReadyToCookStatus.TabIndex = 28;
            picRecipeReadyToCookStatus.TabStop = false;
            picRecipeReadyToCookStatus.MouseHover += picRecipeReadyToCookStatus_MouseHover;
            // 
            // cmdSettings
            // 
            cmdSettings.BackgroundImage = Resources.settings;
            cmdSettings.BackgroundImageLayout = ImageLayout.Zoom;
            cmdSettings.Cursor = Cursors.Hand;
            cmdSettings.FlatAppearance.BorderSize = 0;
            cmdSettings.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cmdSettings.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cmdSettings.FlatStyle = FlatStyle.Flat;
            cmdSettings.Font = new Font("Microsoft Sans Serif", 9F);
            cmdSettings.ImeMode = ImeMode.NoControl;
            cmdSettings.Location = new Point(8, 280);
            cmdSettings.Name = "cmdSettings";
            cmdSettings.Size = new Size(60, 50);
            cmdSettings.TabIndex = 10;
            cmdSettings.UseVisualStyleBackColor = true;
            cmdSettings.Click += cmdSettings_Click;
            cmdSettings.MouseEnter += cmdSettings_MouseEnter;
            cmdSettings.MouseLeave += cmdSettings_MouseLeave;
            // 
            // picCompletionTime
            // 
            picCompletionTime.BackgroundImage = Resources.recipeCooked;
            picCompletionTime.BackgroundImageLayout = ImageLayout.Zoom;
            picCompletionTime.ImeMode = ImeMode.NoControl;
            picCompletionTime.Location = new Point(102, 192);
            picCompletionTime.Name = "picCompletionTime";
            picCompletionTime.Size = new Size(35, 30);
            picCompletionTime.TabIndex = 12;
            picCompletionTime.TabStop = false;
            picCompletionTime.Visible = false;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(727, 600);
            ContextMenuStrip = cmsRecipeResult;
            Controls.Add(pnlSlideMenu);
            Controls.Add(cmdMealPlanner);
            Controls.Add(cmdInventory);
            Controls.Add(cmdSearchByIngredient);
            Controls.Add(pnlScore);
            Controls.Add(picCompletionTime);
            Controls.Add(picLowBudget);
            Controls.Add(cmbRecipeIngredients);
            Controls.Add(lstSearchResults);
            Controls.Add(nudPortions);
            Controls.Add(lblCompletionTime);
            Controls.Add(lblPortions);
            Controls.Add(pnlInstructions);
            Controls.Add(picRecipe);
            Controls.Add(cmdNewRecipe);
            Controls.Add(cmdTitleSearch);
            Controls.Add(txtTitleSearch);
            Controls.Add(picRecipeReadyToCookStatus);
            Controls.Add(cmdSettings);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Recipe Writer";
            Load += frmMain_Load;
            Click += frmMain_Click;
            KeyDown += frmMain_KeyDown;
            KeyUp += frmMain_KeyUp;
            ((System.ComponentModel.ISupportInitialize)nudPortions).EndInit();
            cmsRecipeResult.ResumeLayout(false);
            pnlSlideMenu.ResumeLayout(false);
            pnlSlideMenu.PerformLayout();
            pnlScore.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picScore3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picScore2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picScore1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLowBudget).EndInit();
            ((System.ComponentModel.ISupportInitialize)picRecipe).EndInit();
            ((System.ComponentModel.ISupportInitialize)picRecipeReadyToCookStatus).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCompletionTime).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picRecipe;
        private System.Windows.Forms.Panel pnlInstructions;
        private System.Windows.Forms.Button cmdNewRecipe;
        private System.Windows.Forms.Label lblPortions;
        private System.Windows.Forms.Label lblCompletionTime;
        private System.Windows.Forms.OpenFileDialog ofdAssociatedImage;
        private System.Windows.Forms.Panel pnlSlideMenu;
        private System.Windows.Forms.CheckBox chkFilterRecipesForSmallBudget;
        private System.Windows.Forms.Label lblSearchByIngredients;
        private System.Windows.Forms.Label lblSearchIngredient3;
        private System.Windows.Forms.Label lblSearchIngredient2;
        private System.Windows.Forms.Label lblSearchIngredient1;
        private System.Windows.Forms.TextBox txtSearchIngredient3;
        private System.Windows.Forms.TextBox txtSearchIngredient2;
        private System.Windows.Forms.TextBox txtSearchIngredient1;
        private System.Windows.Forms.Button cmdingredientSearch;
        private System.Windows.Forms.NumericUpDown nudPortions;
        private System.Windows.Forms.ContextMenuStrip cmsRecipeResult;
        private System.Windows.Forms.ToolStripMenuItem newRecipe;
        private System.Windows.Forms.ToolStripMenuItem editThisRecipesInfos;
        private System.Windows.Forms.ToolStripMenuItem deleteThisRecipe;
        private System.Windows.Forms.ToolStripMenuItem exportThisRecipeToAWebPage;
        public System.Windows.Forms.TextBox txtTitleSearch;
        public System.Windows.Forms.ComboBox cmbRecipeIngredients;
        private System.Windows.Forms.PictureBox picLowBudget;
        private System.Windows.Forms.Panel pnlScore;
        private System.Windows.Forms.PictureBox picScore3;
        private System.Windows.Forms.PictureBox picScore2;
        private System.Windows.Forms.PictureBox picScore1;
        private System.Windows.Forms.ToolStripMenuItem planRecipeOn;
        private System.Windows.Forms.ToolStripMenuItem mondayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tuesdayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wednesdayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thursdayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fridayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saturdayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sundayToolStripMenuItem;
        private System.Windows.Forms.CheckBox chkFilterRecipesForThreeStars;
        private System.Windows.Forms.PictureBox picRecipeReadyToCookStatus;
        private System.Windows.Forms.ToolTip ttpRecipeReadyToCookStatus;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        internal System.Windows.Forms.ListBox lstSearchResults;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem addIngredientToThisRecipe;
        private System.Windows.Forms.ToolStripMenuItem deleteSelectedIngredientFromThisRecipe;
        private System.Windows.Forms.Button cmdSearchByIngredient;
        private System.Windows.Forms.Button cmdInventory;
        private System.Windows.Forms.Button cmdMealPlanner;
        private System.Windows.Forms.Button cmdSettings;
        private System.Windows.Forms.Button cmdTitleSearch;
        private System.Windows.Forms.PictureBox picCompletionTime;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem addInstructionToThisRecipe;
        private System.Windows.Forms.ToolStripMenuItem editSelectedInstruction;
        private System.Windows.Forms.ToolStripMenuItem deleteSelectedInstruction;
        private System.Windows.Forms.ToolStripMenuItem increaseInstructionFontSize;
        private System.Windows.Forms.ToolStripMenuItem decreaseInstructionFontSize;
    }
}

