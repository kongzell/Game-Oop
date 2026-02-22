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
    public partial class Zombie_GAME : Form
    {

        bool goLEFT, goRIGHT, goUP, goDOWN,GameOver;
        string facing = "up";
        int playerHealth = 100;
        int speed = 10;
        int ammo = 10;
        int zombieSpeed = 3;
        Random rand = new Random();
        int score = 0;

        List<PictureBox> zombieList = new List<PictureBox>();

        public Zombie_GAME()
        {
            InitializeComponent();
            RestartGame();
            menuZombiepanel.Hide();
        }

        private void timerEvent(object sender, EventArgs e)
        {

            if (playerHealth > 1)
            {
                healthbar.Value = playerHealth;
            }

            else
            {
                menuZombiepanel.Show();
                menulose.Text = "LOSE!!!";
                GameOver = true;
                Player.Image = Properties.Resources.dead;
                zombietimer.Stop();
            }
            lblAmmo.Text = "Ammo: " + ammo;
            lblKill.Text = "Kill: " + score;

            if (goLEFT == true && Player.Left > 0)
            { 
                Player.Left -= speed;
            }
            if (goRIGHT == true && Player.Left + Player.Width < this.ClientSize.Width)
            {
                Player.Left += speed;
            }
            if (goUP == true && Player.Top > 0)
            { 
                Player.Top -= speed;
            }
            if (goDOWN == true && Player.Top + Player.Height < this.ClientSize.Height)
            { 
                Player.Top += speed;
            }

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "ammo")
                {
                    if (Player.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.Controls.Remove(x);
                        ((PictureBox)x).Dispose();
                        ammo += 5;
                    }
                }


                if (x is PictureBox && (string)x.Tag == "zombie")
                {
                    if (Player.Bounds.IntersectsWith(x.Bounds))
                    {
                        playerHealth -= 1;
                    }


                    if (x.Left > Player.Left)
                    { 
                        x.Left -= zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zleft;
                    }

                    if (x.Left < Player.Left)
                    {
                        x.Left += zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zright;
                    }
                    if (x.Top < Player.Top)
                    {
                        x.Top += zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zdown;
                    }

                    if (x.Top > Player.Top)
                    {
                        x.Top -= zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zup;
                    }
                }


                foreach (Control j in this.Controls)
                {
                    if (j is PictureBox && (string)j.Tag == "bullet" && x is PictureBox && (string)x.Tag == "zombie")
                    {
                        if (x.Bounds.IntersectsWith(j.Bounds))
                        {
                            score++;

                            this.Controls.Remove(j);
                            ((PictureBox)j).Dispose();
                            this.Controls.Remove(x);
                            ((PictureBox)x).Dispose();
                            zombieList.Remove(((PictureBox)x));
                            MakeZombie();
                        }
                    }
                }
            }
        }

        private void Zombie_GAME_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.KeyCode == Keys.W)
            { 
                goUP = true;
                facing = "up";
                Player.Image = Properties.Resources.Hup;
            }

            if (e.KeyCode == Keys.S)
            {
                goDOWN = true;
                facing = "down";
                Player.Image = Properties.Resources.Hdown;
            }

            if (e.KeyCode == Keys.A)
            {
                goLEFT = true;
                facing = "left";
                Player.Image = Properties.Resources.Hleft;
            }

            if (e.KeyCode == Keys.D)
            {
                goRIGHT = true;
                facing = "right";
                Player.Image = Properties.Resources.Hright;
            }
        }

        private void Zombie_GAME_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                goUP = false;
            }

            if (e.KeyCode == Keys.S)
            {
                goDOWN =false;
            }

            if (e.KeyCode == Keys.A)
            {
                goLEFT = false;
            }

            if (e.KeyCode == Keys.D)
            {
                goRIGHT = false;
            }

            if (e.KeyCode == Keys.Space && ammo >0 && GameOver == false)
            {
                ammo--;
                ShootBullet(facing);
                if (ammo < 1)
                {
                    DropAmmo();
                }


            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            zombietimer.Stop();
            menuZombiepanel.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            menuZombiepanel.Hide();
            RestartGame();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
            Select_the_game option = new Select_the_game();
            option.ShowDialog();
        }

        private void ShootBullet(string direstion)
        { 
            Bullet shootBullet = new Bullet();
            shootBullet.direction = direstion;
            shootBullet.bulletLeft = Player.Left + (Player.Width / 2);
            shootBullet.bulletTop = Player.Top + (Player.Height / 2);
            shootBullet.Makebullet(this);
        }

        private void MakeZombie()
        { 
            PictureBox zombie = new PictureBox();
            zombie.Tag = "zombie";
            zombie.Image = Properties.Resources.zdown;
            zombie.Left = rand.Next(0, 900);
            zombie.Top = rand.Next(0, 800);
            zombie.SizeMode = PictureBoxSizeMode.AutoSize;
            zombieList.Add(zombie);
            this.Controls.Add(zombie);
            Player.BringToFront();
        }

        private void DropAmmo()
        { 
            PictureBox ammo = new PictureBox();
            ammo.Image = Properties.Resources.ammo_Image;
            ammo.SizeMode = PictureBoxSizeMode.AutoSize;
            ammo.Left = rand.Next(10, this.ClientSize.Width - ammo.Width);
            ammo.Top = rand.Next(60, this.ClientSize.Height - ammo.Height);
            ammo.Tag = "ammo";
            this.Controls.Add(ammo);

            ammo.BringToFront();
            Player.BringToFront();
        }

        private void RestartGame()
        { 
            Player.Image = Properties.Resources.Hup;

            foreach (PictureBox i in zombieList)
            { 
                this.Controls.Remove(i);
            }

            zombieList.Clear();

            for (int i = 0; i < 3; i++)
            {
                MakeZombie();
            }

            goUP = false;
            goDOWN = false;
            goLEFT = false;
            goRIGHT = false;
            GameOver = false;

            playerHealth = 100;
            score = 0;
            ammo = 10;

            zombietimer.Start();
            
        }
    }
}
