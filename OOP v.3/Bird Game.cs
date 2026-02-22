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
    public partial class Bird_Game : Form
    {
        int pipeSpeed = 8;
        int gravity = 15;
        int score = 0;
        int S = 0;

        bool gameOver = false;

        Random rand = new Random();
        public Bird_Game()
        {
            InitializeComponent();
            Birdgametimer.Stop();
            menupanel.Hide();
        }

        private void timerEvent(object sender, EventArgs e)
        {
            flappyBrid.Top += gravity;
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;
            llblScore.Text = "Score: " + score;

            if (pipeBottom.Left < -150)
            {
                pipeBottom.Left = rand.Next(700,1000);
                score++;
            }
            if (pipeTop.Left < -180)
            {
                pipeTop.Left = rand.Next(900,1250);
                score++;
            }
            if (flappyBrid.Bounds.IntersectsWith(pipeBottom.Bounds) ||
                flappyBrid.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBrid.Bounds.IntersectsWith(ground.Bounds) || flappyBrid.Top < -25
                )
            {
                endGame();
            }
            if (score > 5)
            {
                pipeSpeed = 15;

            }
            if (flappyBrid.Top < 25)
            {
                endGame();
            }
        }

        private void Bird_Game_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -15;
            }
        }

        private void Bird_Game_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 15;
            }
        }
        private void endGame()
        {
            Birdgametimer.Stop();
            lblmenuloosewin.Text = "Game over!!!";
            gameOver = true;
            menupanel.Show();
        }

        private void btnselect_MouseHover(object sender, EventArgs e)
        {
            btnselect.Image = Properties.Resources.start__2_;
        }

        private void btnselect_MouseLeave(object sender, EventArgs e)
        {
            btnselect.Image = Properties.Resources.start__1_;
        }

        private void btnright_Click(object sender, EventArgs e)
        {
            S += 1;
            sel(S);
        }

        private void btnleft_Click(object sender, EventArgs e)
        {
            S += 2;
            sel(S);
        }
        private int sel (int sel)
        {
            if (sel % 2 == 0)
            {
                selectbird.Image = Properties.Resources.bird;
            }
            else
            {
                selectbird.Image = Properties.Resources.pacright;
            }
            flappyBrid.Image = selectbird.Image;

            return sel;
        }

        private void btnselect_Click(object sender, EventArgs e)
        {
            selectbirdpanel.Hide();
            Birdgametimer.Start();
        }
        private void restart()
        { 
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Birdgametimer.Stop();
            menupanel.Show();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            menupanel.Hide();
            gameOver = false;
            llblScore.Text = "Score: 0";
            score = 0;
            pipeSpeed = 8;

            flappyBrid.Location = new Point(61, 124);
            pipeTop.Left = rand.Next(750,1100);
            pipeBottom.Left = rand.Next(700,1300);
            Birdgametimer.Start();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Select_the_game option = new Select_the_game();
            option.ShowDialog();
        }
    }
}
