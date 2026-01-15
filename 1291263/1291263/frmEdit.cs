using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1291263
{
    public partial class frmEdit : Form
    {
        List<PlayerDetails> details = new List<PlayerDetails>();
        string currentFile = "";
        string oldFile = "";
        public frmEdit()
        {
            InitializeComponent();
            this.dataGridView1.Font=new Font("Century Gothic",10F,FontStyle.Regular);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            this.dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
        }
        public frmShowData TheForm { get; set; }
        public int IdToEdit { get; set; }

        private void frmEdit_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            LoadCityCombo();
            LoadInForm();
        }

        private void LoadInForm()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("select * from player where playerId=@i", con))
                {
                    cmd.Parameters.AddWithValue("@i", IdToEdit);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        tbPlayerName.Text = dr.GetString(1);
                        dtpDateOfBirth.Value = dr.GetDateTime(2).Date;
                        chkCaptain.Checked = dr.GetBoolean(3);

                        string imgName = dr.GetString(4);
                        oldFile = imgName;

                        string fullPath = Path.Combine(Application.StartupPath, @"..\..\Images", imgName);

                        if (File.Exists(fullPath))
                        {
                            using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                            {
                                using (Image temp = Image.FromStream(fs))
                                {
                                    pictureBox1.Image = new Bitmap(temp);
                                }
                            }
                        }
                        else
                        {
                            pictureBox1.Image = null;
                        }

                        cmbCity.SelectedValue = dr.GetInt32(6);
                    }
                    dr.Close();

                   
                    cmd.CommandText = @"SELECT t.teamId, mt.TeamName, t.joinDate, t.retireDate, t.salary, t.playerId FROM team t INNER JOIN MasterTeams mt ON t.RefTeamId = mt.TeamId WHERE t.playerId = @i";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@i", IdToEdit);
                    SqlDataReader dr2 = cmd.ExecuteReader();

                    details.Clear();
                    while (dr2.Read())
                    {
                        details.Add(new PlayerDetails
                        {
                            teamId = dr2.GetInt32(0),
                            playerName = tbPlayerName.Text,
                            teamName = dr2.GetString(1),
                            joinDate = dr2.GetDateTime(2),
                            retireDate = dr2.IsDBNull(3) ? (DateTime?)null : dr2.GetDateTime(3),
                            salary = dr2.GetDecimal(4),
                        });
                    }
                    SetDataSource();
                    con.Close();
                }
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

        private void SetDataSource()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = details;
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                details.RemoveAt(e.RowIndex);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPlayerName.Text)) { MessageBox.Show("Player Name is required."); return; }
            if (details.Count == 0) { MessageBox.Show("Add at least one team."); return; }

            string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                using (SqlTransaction trx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand())
                        {
                            cmd.Connection = con;
                            cmd.Transaction = trx;

                            string f = oldFile;
                            string fullPathForBytes = Path.Combine(Application.StartupPath, @"..\..\Images", oldFile);
                            if (!string.IsNullOrEmpty(currentFile))
                            {
                                string ext = Path.GetExtension(currentFile);
                                f = Path.GetFileNameWithoutExtension(Guid.NewGuid().ToString()) + ext;
                                string savePath = Path.Combine(Application.StartupPath, @"..\..\Images", f);
                                File.Copy(currentFile, savePath, true);
                                fullPathForBytes = currentFile;
                            }

                            byte[] photoBytes = File.Exists(fullPathForBytes) ? File.ReadAllBytes(fullPathForBytes) : new byte[0];

                            cmd.CommandText = "UPDATE player SET playerName=@pn, dateOfBirth=@dob, isCaptain=@ic, picture=@pic, photo=@photo, cityId=@cityId WHERE playerId=@id";
                            cmd.Parameters.AddWithValue("@id", IdToEdit);
                            cmd.Parameters.AddWithValue("@pn", tbPlayerName.Text);
                            cmd.Parameters.AddWithValue("@dob", dtpDateOfBirth.Value);
                            cmd.Parameters.AddWithValue("@ic", chkCaptain.Checked);
                            cmd.Parameters.AddWithValue("@pic", f);
                            cmd.Parameters.AddWithValue("@photo", photoBytes);
                            cmd.Parameters.AddWithValue("@cityId", cmbCity.SelectedValue);
                            cmd.ExecuteNonQuery();

                            List<int> existingIds = details.Where(t => t.teamId > 0).Select(t => t.teamId).ToList();
                            string idsStr = existingIds.Count > 0 ? string.Join(",", existingIds) : "0";

                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@playerId", IdToEdit);
                            cmd.CommandText = $"DELETE FROM team WHERE playerId=@playerId AND teamId NOT IN ({idsStr})";
                            cmd.ExecuteNonQuery();

                            foreach (var t in details)
                            {
                                
                                int masterId = GetOrCreateTeamId(t.teamName, con, trx);
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@RefTeamId", masterId); 
                                cmd.Parameters.AddWithValue("@teamName", t.teamName);
                                cmd.Parameters.AddWithValue("@joinDate", t.joinDate);
                                cmd.Parameters.AddWithValue("@retireDate", t.retireDate ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@salary", t.salary);
                                cmd.Parameters.AddWithValue("@playerId", IdToEdit);

                                if (t.teamId > 0)
                                {
                                    cmd.CommandText = "UPDATE team SET RefTeamId=@RefTeamId, teamName=@teamName, joinDate=@joinDate, retireDate=@retireDate, salary=@salary WHERE teamId=@teamId";
                                    cmd.Parameters.AddWithValue("@teamId", t.teamId);
                                }
                                else
                                {
                                    cmd.CommandText = "INSERT INTO team (RefTeamId, teamName, joinDate, retireDate, salary, playerId) VALUES (@RefTeamId, @teamName, @joinDate, @retireDate, @salary, @playerId)";
                                }
                                cmd.ExecuteNonQuery();
                            }

                            trx.Commit();
                            TheForm.LoadDataBindingSource();
                            MessageBox.Show("Data updated Successfully", "Success");
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        trx.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTeamName.Text))
            {
                MessageBox.Show("Team Name is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            if (string.IsNullOrWhiteSpace(tbSalary.Text))
            {
                MessageBox.Show("Salary is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            decimal salaryValue;
            bool isNumber = decimal.TryParse(tbSalary.Text, out salaryValue);

            if (!isNumber)
            {
                MessageBox.Show("Salary must be a valid number (no letters).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            try
            {
                details.Add(new PlayerDetails
                {
                    playerName = tbPlayerName.Text,
                    teamName = tbTeamName.Text,
                    joinDate = dtpJoinDate.Value,
                    retireDate = dtpRetireDate.Checked ? dtpRetireDate.Value : (DateTime?)null,
                    salary = salaryValue 
                });

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;

                tbTeamName.Clear();
                tbSalary.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                using (SqlTransaction trx = con.BeginTransaction())
                {
                    string sql = "delete from team where playerId=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, con, trx))
                    {
                        cmd.Parameters.AddWithValue("@id", IdToEdit);
                        try
                        {
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                            cmd.CommandText = "delete from player where playerId=@id";
                            cmd.Parameters.AddWithValue("@id", IdToEdit);
                            cmd.ExecuteNonQuery();
                            trx.Commit();
                            MessageBox.Show("Data deleted successfully!","Success");
                            TheForm.LoadDataBindingSource();
                            this.Close();
                        }
                        catch (Exception)
                        {

                            trx.Rollback();
                            MessageBox.Show("Failed to delete","Error");
                        }
                    }
                    con.Close();
                }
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
}
