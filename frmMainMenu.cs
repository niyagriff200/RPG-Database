namespace RPG_Database
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
        }

        private void btnCharacterForm_Click(object sender, EventArgs e)
        {
            frmCharacter characterForm = new frmCharacter();
            characterForm.Show();
            this.Hide();
        }

        private void btnItemForm_Click(object sender, EventArgs e)
        {
            frmItems itemForm = new frmItems();
            itemForm.Show();
            this.Hide();
        }

        private void btnCharacterInventoryForm_Click(object sender, EventArgs e)
        {
            frmCharacterInventory characterInventoryForm = new frmCharacterInventory();
            characterInventoryForm.Show();
            this.Hide();
        }
    }
}
