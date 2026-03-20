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
    public partial class frmQuest14 : Form
    {
        public frmQuest14()
        {
            InitializeComponent();
        }
        /*
        private void btnA_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmQuest15().ShowDialog();
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }*/

        private void PbxBotao_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmQuest15().ShowDialog();
        }

        private void PbxBotao_MouseEnter(object sender, EventArgs e)
        {
            pbxBotao.Image = ProjetoDs.Properties.Resources.oculto;
        }

        private void PbxBotao_MouseLeave(object sender, EventArgs e)
        {
            pbxBotao.Image = ProjetoDs.Properties.Resources.nada;
        }
    }
}
