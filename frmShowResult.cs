using System;
using System.Windows.Forms;

namespace Math_Project
{
    public partial class frmShowResult : Form
    {
        public frmShowResult()
        {
            InitializeComponent();
        }

        private void lblQuestionNumber_Click(object sender, EventArgs e)
        {

        }

        private void frmShowResult_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            frmMainMenue frmMainMenue = new frmMainMenue();
            frmMainMenue.Show();
            this.Hide();
        }
    }
}
