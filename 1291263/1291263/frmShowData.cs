using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1291263
{
    public partial class frmShowData : Form
    {
        BindingSource bsP=new BindingSource();
        BindingSource bsT=new BindingSource();
        DataSet ds;

        public frmShowData()
        {
            InitializeComponent();
        }

        private void frmShowData_Load(object sender, EventArgs e)
        {
            LoadDataBindingSource();
        }

        public void LoadDataBindingSource()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                using(SqlDataAdapter sda = new SqlDataAdapter("Select p.*,c.* from player p inner join cities c on p.cityId=c.cityId", con))
                {
                    ds=new DataSet();
                    sda.Fill(ds,"player");
                    sda.SelectCommand.CommandText = "select * from team";
                    sda.Fill(ds, "team");

                    ds.Tables["player"].Columns.Add(new DataColumn("image", typeof(byte[])));
                    for (int i = 0; i < ds.Tables["player"].Rows.Count; i++)
                    {
                        ds.Tables["player"].Rows[i]["image"] = File.ReadAllBytes($@"../../Images/{ds.Tables["player"].Rows[i]["picture"]}");
                    }
                    DataRelation rel = new DataRelation("FK_P_T", ds.Tables["player"].Columns["playerId"], ds.Tables["team"].Columns["playerId"]);
                    ds.Relations.Add(rel);
                    bsP.DataSource = ds;
                    bsP.DataMember = "player";
                    bsT.DataSource = bsP;
                    bsT.DataMember = "FK_P_T";
                    dataGridView1.DataSource = bsT;
                    if (dataGridView1.Columns.Contains("playerId"))
                        dataGridView1.Columns["playerId"].Visible = false;

                    if (dataGridView1.Columns.Contains("RefTeamId"))
                        dataGridView1.Columns["RefTeamId"].Visible = false;

                    if (dataGridView1.Columns.Contains("teamId"))
                        dataGridView1.Columns["teamId"].Visible = false;
                    AddDataBindings();
                }
            }
        }
        private void AddDataBindings()
        {
            lblPlayerId.DataBindings.Clear();
            lblPlayerId.DataBindings.Add("Text", bsP, "playerId");

            lblPlayerName.DataBindings.Clear();
            lblPlayerName.DataBindings.Add("Text", bsP, "playerName");

            lblDateOfBirth.DataBindings.Clear();
            lblDateOfBirth.DataBindings.Add("Text", bsP, "dateOfBirth");

            Binding bm =new Binding("Text",bsP,"dateOfBirth",true);
            bm.Format += Bm_Format;
            lblDateOfBirth.DataBindings.Clear();
            lblDateOfBirth.DataBindings.Add(bm);

            pictureBox2.DataBindings.Clear();
            pictureBox2.DataBindings.Add(new Binding("Image", bsP, "image", true));

            chkCaptain2.DataBindings.Clear();
            chkCaptain2.DataBindings.Add("Checked", bsP, "isCaptain", true);

            lblCity.DataBindings.Clear();
            lblCity.DataBindings.Add("Text", bsP, "cityName");
        }

        private void Bm_Format(object sender, ConvertEventArgs e)
        {
            DateTime d = (DateTime)e.Value;
            e.Value = d.ToString("dd-MM-yyyy");
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            bsP.MoveFirst();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (bsP.Position > 0)
            {
                bsP.MovePrevious();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (bsP.Position < bsP.Count - 1)
            {
                bsP.MoveNext();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            bsP.MoveLast();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bsP.Count == 0 || bsP.Current == null)
            {
                MessageBox.Show("There is no data to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView rowView = bsP.Current as DataRowView;

            if (rowView == null) return;

            int v = int.Parse(rowView.Row["playerId"].ToString());

            new frmEdit { TheForm = this, IdToEdit = v }.ShowDialog();
        }
    }
}
