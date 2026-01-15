using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _1291263
{
    public partial class frmRoleEntry : Form
    {
        public frmRoleEntry()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbRoleName.Text))
            {
                MessageBox.Show("Role Name is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
                {
                    string query = "INSERT INTO roles (roleName) VALUES (@roleName)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@roleName", tbRoleName.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Role saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        tbRoleName.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmRoleEntry_Load(object sender, EventArgs e)
        {

        }
    }
}
