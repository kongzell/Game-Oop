using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OOP_v._3
{
    public partial class Pac_Man : Form
    {
        public Pac_Man()
        {
            InitializeComponent();
            resetGame();
            gbmainpanel.Hide();
        }

        bool goUP, goDOWN, goLEFT, goRIGHT, GAMEOVER;
        int score, playerSPEED, redGhostSpeed, yellowGhostSpeed, pinkGhostSpeed;

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Select_the_game option = new Select_the_game();
            option.ShowDialog();
        }

        private void btnrestart_Click(object sender, EventArgs e)
        {
            resetGame();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            gbmainpanel.Show();
        }

        private void gametimer_Tick(object sender, EventArgs e)
        {
            lblScore.Text = "Score: " + score;

            if (goUP == true)
            {
                
                    playerPacman.Top -= playerSPEED;
                    playerPacman.Image = Properties.Resources.pacUp;
                
            }
            if (goDOWN == true)
            {
                
                    playerPacman.Top += playerSPEED;
                    playerPacman.Image = Properties.Resources.pacdown;
                
            }
            if (goLEFT == true)
            {
                
                    playerPacman.Left -= playerSPEED;
                    playerPacman.Image = Properties.Resources.pacleft;
                
            }
            if (goRIGHT == true)
            {
                
                    playerPacman.Left += playerSPEED;
                    playerPacman.Image = Properties.Resources.pacright;
                
            }

            foreach (Control x in this.Controls)
            {

                if (x is PictureBox)
                {
                    if ((string)x.Tag == "coin" && x.Visible == true)
                    {
                        if (playerPacman.Bounds.IntersectsWith(x.Bounds))
                        {
                            score += 1;
                            x.Visible = false;
                        }
                    }

                    if ((string)x.Tag == "Ghost")
                    {
                        if (playerPacman.Bounds.IntersectsWith(x.Bounds))
                        {
                            GameOver("YOU LOSE!!!");
                        }
                    }
                    if ((string)x.Tag == "wall")
                    {
                        if (playerPacman.Bounds.IntersectsWith(x.Bounds))
                        {
                            GameOver("YOU LOSE!!!");
                        }
                    }
                    if (score == 38)
                    {
                        GameOver("YOU WIN!!!");
                    }
                }
            }

            redGhost.Left += redGhostSpeed;
            if (redGhost.Bounds.IntersectsWith(pictureBox7.Bounds) || redGhost.Left > 599)
            {
                redGhost.Left = 341;
            }
            yellowGhost.Top += yellowGhostSpeed;
            if (yellowGhost.Bounds.IntersectsWith(pictureBox1.Bounds)|| yellowGhost.Bounds.IntersectsWith(pictureBox4.Bounds))
            {
                yellowGhostSpeed =  -yellowGhostSpeed;
            }
            pinkGhost.Top += pinkGhostSpeed;
            if (pinkGhost.Bounds.IntersectsWith(pictureBox1.Bounds) || pinkGhost.Bounds.IntersectsWith(pictureBox3.Bounds))
            {
                pinkGhostSpeed = -pinkGhostSpeed;
            }
        }

        private void Pac_Man_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                goUP = false;
            }
            if (e.KeyCode == Keys.S)
            {
                goDOWN = false;
            }
            if (e.KeyCode == Keys.D)
            {
                goRIGHT = false;
            }
            if (e.KeyCode == Keys.A)
            {
                goLEFT = false;
            }
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void Pac_Man_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                goUP = true;
            }
            if (e.KeyCode == Keys.S)
            {
                goDOWN = true;
            }
            if (e.KeyCode == Keys.D)
            {
                goRIGHT = true;
            }
            if (e.KeyCode == Keys.A)
            {
                goLEFT = true;
            }
        }
        private void resetGame()
        {
            lblScore.Text = "Score:0";
            score = 0;
            redGhostSpeed = 5;
            yellowGhostSpeed = 5;
            pinkGhostSpeed = 5;
            playerSPEED = 7;

            GAMEOVER = false;
            playerPacman.Left = 12;
            playerPacman.Top = 63;

            yellowGhost.Left = 142;
            yellowGhost.Top = 185;

            pinkGhost.Left = 522;
            pinkGhost.Top = 334;

            redGhost.Left = 341;
            redGhost.Top = 334;

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox)
                {
                    x.Visible = true;
                }
            }
            gbmainpanel.Hide();
            gametimer.Start();
        }

        private void GameOver(string message)
        {
            GAMEOVER = true;
            gametimer.Stop();
            gbmainpanel.Show();
            lblmenulosewin.Text = message;
        }
    }
}
