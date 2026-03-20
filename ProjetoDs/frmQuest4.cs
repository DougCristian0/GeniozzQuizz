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
    public partial class frmQuest4 : Form
    {
        public frmQuest4()
        {
            InitializeComponent();
        }

        private void pbxEtec_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmQuest5().ShowDialog();
        }

        private void btnA_Click(object sender, EventArgs e)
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

        private void btnC_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
            som.Play();
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
            som.Play();
            MessageBox.Show("YOU FAILED");
            this.Hide();
            new frmMenu().ShowDialog();
        }
    }
}
