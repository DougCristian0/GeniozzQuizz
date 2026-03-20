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
    public partial class frmQuest12 : Form
    {
        public frmQuest12()
        {
            InitializeComponent();
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            var data = DateTime.Now;

            if (data.Hour <= 6 && data.Hour >= 0 || data.Hour <= 23 && data.Hour >= 14)
            {
                this.Hide();
                new frmQuest13().ShowDialog();
            }
            else
            {
                System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
                som.Play();
                MessageBox.Show("YOU FAILED");
                this.Hide();
                new frmMenu().ShowDialog();
            }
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
            var data = DateTime.Now;

            if (data.Hour < 13 && data.Hour > 14)
            {
                this.Hide();
                new frmQuest13().ShowDialog();
            }
            else
            {
                System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
                som.Play();
                MessageBox.Show("YOU FAILED");
                this.Hide();
                new frmMenu().ShowDialog();
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            var data = DateTime.Now;

            if (data.Hour >= 7 && data.Hour <= 11)
            {
                this.Hide();
                new frmQuest13().ShowDialog();
            }
            else
            {
                System.Media.SoundPlayer som = new System.Media.SoundPlayer(ProjetoDs.Properties.Resources.wasted);
                som.Play();
                MessageBox.Show("YOU FAILED");
                this.Hide();
                new frmMenu().ShowDialog();
            }
        }
    }
}
