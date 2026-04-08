using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RPG_Database
{
    public partial class frmCharacter : Form
    {
        public frmCharacter()
        {
            InitializeComponent();
        }

        private void frmCharacter_Load(object sender, EventArgs e)
        {
            //Connection string to Character Database
            string connCharacter = "Server=(localdb)\\MSSQLLocalDB;Database=CharacterDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

            using SqlConnection sqlCharacterConn = new SqlConnection(connCharacter);
            {
                //Open the connection to the database
                sqlCharacterConn.Open();

                //Create a SQL query to select/read the data from the  Character table
                string queryCharacter = "SELECT * FROM Character;";

                //Run the query 
                SqlDataAdapter adapterCharacter = new SqlDataAdapter(queryCharacter, sqlCharacterConn);

                //Show the data in a DataTable - DataTables makes the data usable
                DataTable dtCharacter = new DataTable();
                adapterCharacter.Fill(dtCharacter);

                //Assign the data to the DataGridView to show the data in the form
                dvgCharacterInfo.DataSource = dtCharacter;
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Close();
        }

    }
}
