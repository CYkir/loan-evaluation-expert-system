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
    public partial class frmReferences : Form
    {
        public frmReferences()
        {
            InitializeComponent();
        }

        private void btnEvaluateRef_Click(object sender, EventArgs e)
        {


            if (rbGood.Checked)
            {
                MessageBox.Show("Investigate further", "Result");
            }
            else
            {
                MessageBox.Show("Refuse the Loan", "Result");
            }

            // pindah ke form final
            frmFinal frmfin = new frmFinal();
            frmfin.Show();
            this.Close();

        }

        



    }
}
