/// <file>frmNewInstruction.cs</file>
/// <author>Laurent Barraud</author>
/// <version>1.2.3</version>
/// <date>December 12th 2026</date>

using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Recipe_Writer
{
    public partial class frmNewInstruction : Form
    {
        // Declares the parent form to be able to access its controls
        private frmMain _frmMain = null;

        // Stores the recipe ID being edited
        private int idRecipeToEdit;

        // Stores the number of instructions currently in the recipe
        private int nbInstructionsInCurrentRecipe;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdRecipeToEdit
        {
            get { return idRecipeToEdit; }
            set { idRecipeToEdit = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int NbInstructionsInCurrentRecipe
        {
            get { return nbInstructionsInCurrentRecipe; }
            set { nbInstructionsInCurrentRecipe = value; }
        }

        // Constructor - Adds the parent form as parameter in the form constructor
        public frmNewInstruction(frmMain parentForm)
        {
            // Affects the parent form to an alias
            _frmMain = parentForm;
            InitializeComponent();

            // Register buttons in the global dictionary for hover effect
            UIHoverHelper.ButtonBaseResourceNames[cmdDelete] = "delete";
            UIHoverHelper.ButtonBaseResourceNames[cmdValidate] = "validate";

            // Buttons hover event
            cmdDelete.MouseEnter += UIHoverHelper.Button_MouseEnter;
            cmdDelete.MouseLeave += UIHoverHelper.Button_MouseLeave;
            cmdValidate.MouseEnter += UIHoverHelper.Button_MouseEnter;
            cmdValidate.MouseLeave += UIHoverHelper.Button_MouseLeave;

            // Title
            string windowTitle = strings.AddNewInstructionToThisRecipe;

            if (!string.IsNullOrEmpty(windowTitle))
            {
                this.Text = windowTitle;
            }

            // Label
            lblInstruction.Text = strings.Instruction;
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdValidate_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure the instruction is not empty
                if (string.IsNullOrWhiteSpace(txtNewInstruction.Text))
                {
                    MessageBox.Show(strings.ErrorEmptyFields, strings.Error,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Escape apostrophes before saving
                string formattedText = txtNewInstruction.Text.Trim().Replace("'", "''");

                // Add the instruction securely
                AddInstructionToRecipe(formattedText);

                // Refresh recipe information
                _frmMain.DisplayRecipeInfos(_frmMain._currentDisplayedRecipe.Id);
            }
            
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(strings.ErrorInstructionInsert, ex.Message),
                strings.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            finally
            {
                // Close the form whether an error occurred or not
                this.Close();
            }
        }

        /// <summary>
        /// Separate method to make the addition clearer and more secure
        /// </summary>
        /// <param name="instruction"></param>
        private void AddInstructionToRecipe(string instruction)
        {
            _frmMain.dbConn.AddNewInstructionToRecipe(this.IdRecipeToEdit, this.NbInstructionsInCurrentRecipe, instruction);
        }
    }
}
