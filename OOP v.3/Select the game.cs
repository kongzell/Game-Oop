using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_v._3
{
    public partial class Select_the_game : Form
    {
        public Select_the_game()
        {
            InitializeComponent();
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources.category;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources.menu__2_;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Form1 option = new Form1();
            option.ShowDialog();
        }

        private void btnPacMan_MouseHover(object sender, EventArgs e)
        {
            btnPacMan.Image = Properties.Resources.pacright;
        }

        private void btnPacMan_MouseLeave(object sender, EventArgs e)
        {
            btnPacMan.Image = Properties.Resources.packman;
        }

        private void btnZombieGame_MouseHover(object sender, EventArgs e)
        {
            btnZombieGame.Image = Properties.Resources.zombie;
        }

        private void btnZombieGame_MouseLeave(object sender, EventArgs e)
        {
            btnZombieGame.Image= Properties.Resources.man;
        }

        private void btnBirdGame_MouseHover(object sender, EventArgs e)
        {
            btnBirdGame.Image = Properties.Resources.bird;
        }

        private void btnBirdGame_MouseLeave(object sender, EventArgs e)
        {
            btnBirdGame.Image = Properties.Resources.dove;
        }

        private void btnPacMan_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Pac_Man option = new Pac_Man();
            option.ShowDialog();
        }

        private void btnBirdGame_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Bird_Game option = new Bird_Game();
            option.ShowDialog();
        }

        private void btnZombieGame_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Zombie_GAME option = new Zombie_GAME();
            option.ShowDialog();
        }
    }
}
