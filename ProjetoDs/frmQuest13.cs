using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace ProjetoDs
{
    public partial class frmQuest13 : Form
    {
        public frmQuest13()
        {
            InitializeComponent();
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
            som.Play();
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
            som.Play();
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
            som.Play();
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
            som.Play();
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void LblQuest_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmQuest14().ShowDialog();
        }

        private void LblQuest_MouseEnter(object sender, EventArgs e)
        {
            lblQuest.Text = "13";
        }

        private void LblQuest_MouseLeave(object sender, EventArgs e)
        {
            lblQuest.Text = "¿?";
        }
    }
}
