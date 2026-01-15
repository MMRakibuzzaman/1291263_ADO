using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1291263
{
    public partial class frmCityEntry : Form
    {
        public frmCityEntry()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbCity.Text))
            {
                MessageBox.Show("Please enter a city name.");
                return;
            }

            try
            {
                string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "INSERT INTO cities (cityName) VALUES (@cityName)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@cityName", tbCity.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data Inserted Successfully!");

                        tbCity.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving city: " + ex.Message);
            }
        }

        private void frmCityEntry_Load(object sender, EventArgs e)
        {

        }
    }
}
