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
    public partial class frmEmployment : Form
    {
        public frmEmployment()
        {
            InitializeComponent();
        }

        private void btnEvaluateEmployment_Click(object sender, EventArgs e)
        {
            frmEducation edu = new frmEducation();

            if (rbEmployed.Checked)
            {
                Employment.strEmployed = "Yes";
                Employment.strUnEmployed = "No";
            }
            else
            {
                Employment.strEmployed = "No";
                Employment.strUnEmployed = "Yes";
            }

            edu.Show();
            this.Close();
        }
    }
}
