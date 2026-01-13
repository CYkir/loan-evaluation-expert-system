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
    public partial class frmEducation : Form
    {
        public frmEducation()
        {
            InitializeComponent();
        }

        private void btnEvaluateEducation_Click(object sender, EventArgs e)
        {
            frmFinal frmfin = new frmFinal();

            if (ExpertSystemDemo.Employment.strEmployed == "Yes")
            {
                if (this.rbHigh.Checked == true)
                {
                    MessageBox.Show("Grant the Loan", "Recomendation");
                }
                else
                {
                    MessageBox.Show("Investigate further", "Result");
                }
            }
            else if (this.rbHigh.Checked == true)
            {
                MessageBox.Show("Investigate further", "Recomendation");
            }
            else
            {
                MessageBox.Show("Refuse the Loan", "Recomendation");
            }

            frmfin.Show();
            this.Close();
        }
    }
}
