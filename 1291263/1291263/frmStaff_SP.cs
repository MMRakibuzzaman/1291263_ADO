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
    public partial class frmStaff_SP : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
        SqlCommand sqlCmd;
        SqlConnection sqlCon;
        string staffId = "";
        public frmStaff_SP()
        {
            InitializeComponent();
            sqlCon = new SqlConnection(conStr);
            sqlCon.Open();
        }

        private void frmEmployee_SP_Load(object sender, EventArgs e)
        {
            LoadCityCombo();
            LoadRoleCombo();
            dataGridView1.DataSource = FetchStaffDetails();
        }

        private DataTable FetchStaffDetails()
        {
            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open();
            }
            DataTable dt = new DataTable();
            sqlCmd = new SqlCommand("spStaff", sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@actionType", "FetchData");
            SqlDataAdapter sda = new SqlDataAdapter(sqlCmd);
            sda.Fill(dt);
            sqlCon.Close();
            return dt;
        }

        private DataTable FetchStaffRecord(string staffId)
        {
            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open();
            }
            DataTable dt = new DataTable();
            sqlCmd = new SqlCommand("spStaff", sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@actionType", "FetchRecord");
            sqlCmd.Parameters.AddWithValue("@staffId", staffId);
            SqlDataAdapter sda = new SqlDataAdapter(sqlCmd);
            sda.Fill(dt);
            sqlCon.Close();
            return dt;
        }

        private void LoadRoleCombo()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select roleId, roleName from roles", sqlCon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            cmbRoles.DataSource = dt;
            cmbRoles.ValueMember = "roleId";
            cmbRoles.DisplayMember = "roleName";
        }

        private void LoadCityCombo()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select cityId, cityName from cities",sqlCon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            cmbCity.DataSource = dt;
            cmbCity.ValueMember = "cityId";
            cmbCity.DisplayMember = "cityName";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbStaffName.Text))
            {
                MessageBox.Show("Enter staff name!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbStaffName.Select();
                return;
            }

            if (cmbCity.SelectedIndex <= -1)
            {
                MessageBox.Show("Select City!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCity.Select();
                return;
            }

            if (cmbRoles.SelectedIndex <= -1)
            {
                MessageBox.Show("Select Role!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRoles.Select();
                return;
            }

            if (cmbGender.SelectedIndex <= -1)
            {
                MessageBox.Show("Select Gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGender.Select();
                return;
            }

            try
            {
                if (sqlCon.State == ConnectionState.Closed)
                {
                    sqlCon.Open();
                }

                sqlCmd = new SqlCommand("spStaff", sqlCon);
                sqlCmd.CommandType = CommandType.StoredProcedure;
                sqlCmd.Parameters.AddWithValue("@actionType", "SaveData");

                if (string.IsNullOrEmpty(staffId))
                    sqlCmd.Parameters.AddWithValue("@staffId", DBNull.Value);
                else
                    sqlCmd.Parameters.AddWithValue("@staffId", staffId);

                sqlCmd.Parameters.AddWithValue("@staffName", tbStaffName.Text);
                sqlCmd.Parameters.AddWithValue("@cityId", cmbCity.SelectedValue);
                sqlCmd.Parameters.AddWithValue("@roleId", cmbRoles.SelectedValue);
                sqlCmd.Parameters.AddWithValue("@gender", cmbGender.Text);

                int numRes = sqlCmd.ExecuteNonQuery();
                if (numRes > 0)
                {
                    MessageBox.Show("Data saved successfully", "Success");
                    dataGridView1.DataSource = FetchStaffDetails();
                    AllClear();
                }
                else
                {
                    MessageBox.Show("Please try again!", "Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSave.Text = "Update";
                staffId = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                DataTable dt = FetchStaffRecord(staffId);
                if (dt.Rows.Count > 0)
                {
                    staffId = dt.Rows[0][0].ToString();
                    tbStaffName.Text = dt.Rows[0][1].ToString();
                    cmbCity.Text=dt.Rows[0][4].ToString();
                    cmbRoles.Text=dt.Rows[0][3].ToString();
                    cmbGender.Text=dt.Rows[0][2].ToString();
                }
                else
                {
                    AllClear();
                }
            }
        }
        private void AllClear()
        {
            tbStaffName.Clear();
            cmbCity.Text = "";
            cmbRoles.Text = "";
            cmbGender.SelectedIndex = -1;
            staffId = "";
            dataGridView1.AutoGenerateColumns=false;
            dataGridView1.DataSource = FetchStaffDetails();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(staffId))
            {
                try
                {
                    if (sqlCon.State == ConnectionState.Closed)
                    {
                        sqlCon.Open();
                    }
                    DataTable dt = new DataTable();
                    sqlCmd = new SqlCommand("spStaff", sqlCon);
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@actionType", "DeleteData");
                    sqlCmd.Parameters.AddWithValue("@staffId", staffId);
                    int numRes = sqlCmd.ExecuteNonQuery();
                    if (numRes > 0)
                    {
                        MessageBox.Show("Data deleted successfully", "Success");
                        dataGridView1.DataSource = FetchStaffDetails();
                        AllClear();
                    }
                    sqlCon.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete first.", "Warning");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            AllClear();
        }
    }
}
