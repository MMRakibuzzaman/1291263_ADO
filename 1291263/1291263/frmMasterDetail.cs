using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1291263
{
    public partial class frmMasterDetail : Form
    {
        List<PlayerDetails> details=new List<PlayerDetails>();
        string currentFile = "";
        public MDetail TheForm {  get; set; }
        public frmMasterDetail()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbTeamName.Text))
                {
                    MessageBox.Show("Team Name cannot be empty.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbSalary.Text))
                {
                    MessageBox.Show("Salary cannot be empty.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal sal;
                if (!decimal.TryParse(tbSalary.Text, out sal))
                {
                    MessageBox.Show("Salary must be a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }

                details.Add(new PlayerDetails
                {
                    playerName = tbPlayerName.Text,
                    teamName = tbTeamName.Text,
                    joinDate = dtpJoinDate.Value,
                    retireDate = dtpRetireDate.Checked ? dtpRetireDate.Value : (DateTime?)null,
                    salary = sal
                });

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (var tempImage = new Bitmap(openFileDialog1.FileName))
                {
                    this.pictureBox1.Image = new Bitmap(tempImage);
                }
                currentFile = openFileDialog1.FileName;
            }
        }

        private void frmMasterDetail_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            LoadCityCombo();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPlayerName.Text))
            {
                MessageBox.Show("Player Name is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(currentFile))
            {
                MessageBox.Show("Please select a picture before saving.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (details.Count == 0)
            {
                MessageBox.Show("Please add at least one team to the list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string savePath = "";

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
                {
                    con.Open();
                    using (SqlTransaction trx = con.BeginTransaction())
                    {
                        using (SqlCommand cmd = new SqlCommand())
                        {
                            cmd.Connection = con;
                            cmd.Transaction = trx;

                            string ext = Path.GetExtension(currentFile);
                            string f = Path.GetFileNameWithoutExtension(Guid.NewGuid().ToString()) + ext;
                            savePath = Path.Combine(Application.StartupPath, @"..\..\Images", f);

                            File.Copy(currentFile, savePath, true);
                            byte[] imageBytes = File.ReadAllBytes(currentFile);

                            cmd.CommandText = "insert into player(playerName, dateOfBirth, isCaptain, picture, photo, cityId) values(@playerName, @dateOfBirth, @isCaptain, @picture, @photo, @cityId); select scope_identity();";

                            cmd.Parameters.AddWithValue("@playerName", tbPlayerName.Text);
                            cmd.Parameters.AddWithValue("@dateOfBirth", dtpDateOfBirth.Value);
                            cmd.Parameters.AddWithValue("@isCaptain", chkCaptain.Checked);
                            cmd.Parameters.AddWithValue("@picture", f);
                            cmd.Parameters.AddWithValue("@photo", imageBytes);
                            cmd.Parameters.AddWithValue("@cityId", cmbCity.SelectedValue);

                            object pId = cmd.ExecuteScalar(); 
                            foreach (var t in details)
                            {
                                int masterId = GetOrCreateTeamId(t.teamName, con, trx);

                          
                                cmd.CommandText = "insert into team (teamName, joinDate, retireDate, salary, playerId, RefTeamId) values (@teamName, @joinDate, @retireDate, @salary, @playerId, @RefTeamId)";

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@teamName", t.teamName);
                                cmd.Parameters.AddWithValue("@joinDate", t.joinDate);

                                if (t.retireDate == null)
                                    cmd.Parameters.AddWithValue("@retireDate", DBNull.Value);
                                else
                                    cmd.Parameters.AddWithValue("@retireDate", t.retireDate);

                                cmd.Parameters.AddWithValue("@salary", t.salary);
                                cmd.Parameters.AddWithValue("@playerId", pId);
                                cmd.Parameters.AddWithValue("@RefTeamId", masterId); // Saving the Link to Master Table

                                cmd.ExecuteNonQuery();
                            }

                            trx.Commit();
                            MessageBox.Show("Data inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
              
                if (!string.IsNullOrEmpty(savePath) && File.Exists(savePath))
                {
                    try { File.Delete(savePath); } catch { }
                }

                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadCityCombo()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                SqlDataAdapter sda = new SqlDataAdapter("select cityId, cityName from cities", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                cmbCity.DataSource = dt;
                cmbCity.ValueMember = "cityId";
                cmbCity.DisplayMember = "cityName";
            }
                
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                details.RemoveAt(e.RowIndex);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;
            }
        }
        private int GetOrCreateTeamId(string teamName, SqlConnection con, SqlTransaction trx)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT TeamId FROM MasterTeams WHERE TeamName = @name", con, trx))
            {
                cmd.Parameters.AddWithValue("@name", teamName);
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result); 
                }
            }

            using (SqlCommand cmd = new SqlCommand("INSERT INTO MasterTeams (TeamName) VALUES (@name); SELECT SCOPE_IDENTITY();", con, trx))
            {
                cmd.Parameters.AddWithValue("@name", teamName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
    public class PlayerDetails
    {
        public int teamId {  get; set; }
        public string playerName { get; set; }
        public string teamName { get; set; }
        public DateTime joinDate { get; set; }
        public DateTime? retireDate { get; set; }
        public decimal salary { get; set; }
    }
}
