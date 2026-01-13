using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpertSystemDemo
{
    public partial class frmIncome : Form
    {
        public frmIncome()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            frmEmployment emp = new frmEmployment();
            frmReferences refx = new frmReferences();

            if (rbHigh.Checked)
            {
                MessageBox.Show("Grant the Loan", "Result");
            }
            else if (rbMed.Checked)
            {
                this.Hide();
                emp.Show();
            }
            else
            {
                this.Hide();
                refx.Show();
            }
        }
    }
}
