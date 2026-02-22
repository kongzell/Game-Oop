namespace OOP_v._3
{
    partial class Zombie_GAME
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblAmmo = new System.Windows.Forms.Label();
            this.lblKill = new System.Windows.Forms.Label();
            this.lblHealth = new System.Windows.Forms.Label();
            this.healthbar = new System.Windows.Forms.ProgressBar();
            this.Player = new System.Windows.Forms.PictureBox();
            this.zombietimer = new System.Windows.Forms.Timer(this.components);
            this.menuZombiepanel = new System.Windows.Forms.Panel();
            this.menulose = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).BeginInit();
            this.menuZombiepanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAmmo
            // 
            this.lblAmmo.AutoSize = true;
            this.lblAmmo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmmo.Location = new System.Drawing.Point(12, 19);
            this.lblAmmo.Name = "lblAmmo";
            this.lblAmmo.Size = new System.Drawing.Size(128, 31);
            this.lblAmmo.TabIndex = 0;
            this.lblAmmo.Text = "Ammo: 0";
            // 
            // lblKill
            // 
            this.lblKill.AutoSize = true;
            this.lblKill.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKill.Location = new System.Drawing.Point(248, 19);
            this.lblKill.Name = "lblKill";
            this.lblKill.Size = new System.Drawing.Size(87, 31);
            this.lblKill.TabIndex = 1;
            this.lblKill.Text = "Kill: 0";
            // 
            // lblHealth
            // 
            this.lblHealth.AutoSize = true;
            this.lblHealth.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHealth.Location = new System.Drawing.Point(476, 19);
            this.lblHealth.Name = "lblHealth";
            this.lblHealth.Size = new System.Drawing.Size(99, 31);
            this.lblHealth.TabIndex = 2;
            this.lblHealth.Text = "Health";
            // 
            // healthbar
            // 
            this.healthbar.Location = new System.Drawing.Point(597, 19);
            this.healthbar.Name = "healthbar";
            this.healthbar.Size = new System.Drawing.Size(265, 30);
            this.healthbar.TabIndex = 3;
            this.healthbar.Value = 100;
            // 
            // Player
            // 
            this.Player.Image = global::OOP_v._3.Properties.Resources.Hup;
            this.Player.Location = new System.Drawing.Point(395, 454);
            this.Player.Name = "Player";
            this.Player.Size = new System.Drawing.Size(71, 100);
            this.Player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.Player.TabIndex = 4;
            this.Player.TabStop = false;
            // 
            // zombietimer
            // 
            this.zombietimer.Enabled = true;
            this.zombietimer.Interval = 20;
            this.zombietimer.Tick += new System.EventHandler(this.timerEvent);
            // 
            // menuZombiepanel
            // 
            this.menuZombiepanel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.menuZombiepanel.Controls.Add(this.label2);
            this.menuZombiepanel.Controls.Add(this.label1);
            this.menuZombiepanel.Controls.Add(this.menulose);
            this.menuZombiepanel.Location = new System.Drawing.Point(232, 105);
            this.menuZombiepanel.Name = "menuZombiepanel";
            this.menuZombiepanel.Size = new System.Drawing.Size(365, 396);
            this.menuZombiepanel.TabIndex = 5;
            // 
            // menulose
            // 
            this.menulose.AutoSize = true;
            this.menulose.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menulose.ForeColor = System.Drawing.Color.White;
            this.menulose.Location = new System.Drawing.Point(65, 38);
            this.menulose.Name = "menulose";
            this.menulose.Size = new System.Drawing.Size(107, 39);
            this.menulose.TabIndex = 0;
            this.menulose.Text = "Menu";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(141, 258);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 33);
            this.label1.TabIndex = 1;
            this.label1.Text = "Quit";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(118, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 33);
            this.label2.TabIndex = 2;
            this.label2.Text = "Restart";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BackgroundImage = global::OOP_v._3.Properties.Resources.pause;
            this.pictureBox1.Image = global::OOP_v._3.Properties.Resources.pause;
            this.pictureBox1.Location = new System.Drawing.Point(808, 55);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(54, 49);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Zombie_GAME
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(884, 661);
            this.Controls.Add(this.menuZombiepanel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblAmmo);
            this.Controls.Add(this.healthbar);
            this.Controls.Add(this.lblHealth);
            this.Controls.Add(this.lblKill);
            this.Controls.Add(this.Player);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "Zombie_GAME";
            this.Text = "Zombie_GAME";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Zombie_GAME_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Zombie_GAME_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.Player)).EndInit();
            this.menuZombiepanel.ResumeLayout(false);
            this.menuZombiepanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAmmo;
        private System.Windows.Forms.Label lblKill;
        private System.Windows.Forms.Label lblHealth;
        private System.Windows.Forms.ProgressBar healthbar;
        private System.Windows.Forms.PictureBox Player;
        private System.Windows.Forms.Timer zombietimer;
        private System.Windows.Forms.Panel menuZombiepanel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label menulose;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}