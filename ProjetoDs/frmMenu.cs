using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoDs
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmQuest1().ShowDialog();
        }

        private void BtnCred_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmCredito().ShowDialog();
        }
    }
}
