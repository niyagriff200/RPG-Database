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
    public partial class frmItems : Form
    {
        public frmItems()
        {
            InitializeComponent();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void frmItems_Load(object sender, EventArgs e)
        {
            //Connection string to Items Database
            string connItems = "Server=(localdb)\\MSSQLLocalDB;Database=ItemDatabase;Trusted_Connection=True;TrustServerCertificate=True;";

            using SqlConnection sqlItemsConn = new SqlConnection(connItems);
            {
                //Open the connection to the database
                sqlItemsConn.Open();

                //Create a SQL query to select/read the data from the  Items table
                string queryItems = "SELECT * FROM Items;";

                //Run the query 
                SqlDataAdapter adapterItems = new SqlDataAdapter(queryItems, sqlItemsConn);

                //Show the data in a DataTable - DataTables makes the data usable
                DataTable dtItems = new DataTable();
                adapterItems.Fill(dtItems);

                //Assign the data to the DataGridView to show the data in the form
                dvgItemInfo.DataSource = dtItems;
            }
        }

    }
}
