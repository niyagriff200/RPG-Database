using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RPG_Database
{
    public partial class frmCharacterInventory : Form
    {
        public frmCharacterInventory()
        {
            InitializeComponent();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void frmCharacterInventory_Load(object sender, EventArgs e)
        {
            //Connection string to Character Inventory Database
            string connCharacterInventory = "Server=(localdb)\\MSSQLLocalDB;Database=CharacterInventoryDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

            using SqlConnection sqlCharacterInventoryConn = new SqlConnection(connCharacterInventory);
            {
                //Open the connection to the database
                sqlCharacterInventoryConn.Open();

                //Create a SQL query to select/read the data from the  CharacterInventory table
                string queryCharacterInventory = "SELECT * FROM CharacterInventory;";

                //Run the query 
                SqlDataAdapter adapterCharacterInventory = new SqlDataAdapter(queryCharacterInventory, sqlCharacterInventoryConn);

                //Show the data in a DataTable - DataTables makes the data usable
                DataTable dtCharacterInventory = new DataTable();
                adapterCharacterInventory.Fill(dtCharacterInventory);

                //Assign the data to the DataGridView to show the data in the form
                dvgCharacterInventoryInfo.DataSource = dtCharacterInventory;
            }
        }
    }
}
