/// <file>frmNewIngredient.cs</file>
/// <author>Laurent Barraud</author>
/// <version>1.2.3</version>
/// <date>December 12th 2026</date>

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Recipe_Writer
{
    public partial class frmAddNewIngredientToRecipe : Form
    {
        // Declares the parent form to be able to access its controls
        private frmMain _frmMain = null;

        // Constructor - Adds the parent form as parameter in the form constructor
        public frmAddNewIngredientToRecipe(frmMain parentForm)
        {
            // Affects the parent form to an alias
            _frmMain = parentForm;
            InitializeComponent();

            // Register buttons in the global dictionary for hover effect
            UIHoverHelper.ButtonBaseResourceNames[cmdValidate] = "validate";
            UIHoverHelper.ButtonBaseResourceNames[cmdDelete] = "delete";

            // Buttons hover event
            cmdDelete.MouseEnter += UIHoverHelper.Button_MouseEnter;
            cmdDelete.MouseLeave += UIHoverHelper.Button_MouseLeave;
            cmdValidate.MouseEnter += UIHoverHelper.Button_MouseEnter;
            cmdValidate.MouseLeave += UIHoverHelper.Button_MouseLeave;

            // Title
            string windowTitle = strings.AddNewIngredientToRecipe;

            if (!string.IsNullOrEmpty(windowTitle))
            {
                this.Text = windowTitle;
            }

            // Labels
            lblNewIngredientName.Text = strings.NewIngredientName;
            lblQtyIngredientNeeded.Text = strings.QtyIngredientNeeded;
        }

        private void frmNewIngredient_Load(object sender, EventArgs e)
        {
            List<string> listAllIngredientsStored = new List<string>();
            listAllIngredientsStored = _frmMain.dbConn.ReadAllIngredientsStoredForAType();

            foreach (string ingredientName in listAllIngredientsStored)
            {
                // Adding each ingredient's name to the combobox items
                cmbIngredientsListedInDB.Items.Add(ingredientName);
            }                   
        }
  
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            _frmMain.cmbRecipeIngredients.SelectedIndex = 0;
            this.Close();
        }

        private void cmdValidate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtQtyIngredientNeeded.Text, out double parsedQtyIngredient))
            {
                MessageBox.Show(strings.ErrorInvalidIngredientQuantity, strings.Error,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return;
            }

            string formattedIngredientName = cmbIngredientsListedInDB.Text.Replace("'", "''");

            int idNewIngredient = _frmMain.dbConn.ReadIdForAnIngredientName(formattedIngredientName);

            if (_frmMain._currentDisplayedRecipe.IngredientsList.Count < 20)
            {
                try
                {
                    _frmMain.dbConn.AddNewIngredientToRecipe(_frmMain._currentDisplayedRecipe.Id, idNewIngredient);
                }

                catch (Exception ex)
                {
                    MessageBox.Show(string.Format(strings.ErrorIngredientAdd, ex.Message), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            else
            {
                MessageBox.Show(strings.ErrorMaxIngredientsNbReached, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

                _frmMain.DisplayRecipeInfos(_frmMain._currentDisplayedRecipe.Id);

            this.Close();
        }

        private void cmbIngredientsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIngredientsListedInDB.SelectedIndex != -1)
            {
                cmdValidate.Enabled = true;

                int idIngredientSelected = _frmMain.dbConn.ReadIdForAnIngredientName(cmbIngredientsListedInDB.Text);
                List<string> listStoredScalesInDB = new List<string>();
                listStoredScalesInDB = _frmMain.dbConn.ReadAllScalesStored();
                lblScaleAssociatedWithIngredientSelected.Text = listStoredScalesInDB[_frmMain.dbConn.ReadScaleIdForAnIngredient(idIngredientSelected) - 1];
            }

            else
            {
                cmdValidate.Enabled = false;

                lblScaleAssociatedWithIngredientSelected.Text = "";
            }
        }
    }
}
