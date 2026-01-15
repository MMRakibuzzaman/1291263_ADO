using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1291263
{
    public partial class MDetail : Form
    {
        public MDetail()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void masterDetailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMasterDetail frmMasterDetail = new frmMasterDetail();
            frmMasterDetail.MdiParent = this;
            frmMasterDetail.Show();
        }

        private void showDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowData frmShowData = new frmShowData();
            frmShowData.MdiParent = this;
            frmShowData.Show();
        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStaff_SP es = new frmStaff_SP();
            es.MdiParent = this;
            es.Show();
        }

        private void playerInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPlayerReport pr = new frmPlayerReport();
            pr.MdiParent = this;
            pr.Show();
        }

        private void cityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCityEntry ce=new frmCityEntry();
            ce.MdiParent = this;
            ce.Show();
        }

        private void roleEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRoleEntry re=new frmRoleEntry();
            re.MdiParent = this;
            re.Show();
        }
    }
}
