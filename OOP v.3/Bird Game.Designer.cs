namespace OOP_v._3
{
    partial class Bird_Game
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
            this.llblScore = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Birdgametimer = new System.Windows.Forms.Timer(this.components);
            this.selectbirdpanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnright = new System.Windows.Forms.PictureBox();
            this.btnleft = new System.Windows.Forms.PictureBox();
            this.selectbird = new System.Windows.Forms.PictureBox();
            this.pipeTop = new System.Windows.Forms.PictureBox();
            this.ground = new System.Windows.Forms.PictureBox();
            this.flappyBrid = new System.Windows.Forms.PictureBox();
            this.pipeBottom = new System.Windows.Forms.PictureBox();
            this.btnselect = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.menupanel = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblmenuloosewin = new System.Windows.Forms.Label();
            this.btnreset = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Label();
            this.selectbirdpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnright)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnleft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectbird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flappyBrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeBottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnselect)).BeginInit();
            this.menupanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // llblScore
            // 
            this.llblScore.AutoSize = true;
            this.llblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblScore.Location = new System.Drawing.Point(7, 504);
            this.llblScore.Name = "llblScore";
            this.llblScore.Size = new System.Drawing.Size(165, 42);
            this.llblScore.TabIndex = 0;
            this.llblScore.Text = "Score: 0";
            // 
            // Birdgametimer
            // 
            this.Birdgametimer.Enabled = true;
            this.Birdgametimer.Interval = 20;
            this.Birdgametimer.Tick += new System.EventHandler(this.timerEvent);
            // 
            // selectbirdpanel
            // 
            this.selectbirdpanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.selectbirdpanel.Controls.Add(this.label2);
            this.selectbirdpanel.Controls.Add(this.btnselect);
            this.selectbirdpanel.Controls.Add(this.btnright);
            this.selectbirdpanel.Controls.Add(this.btnleft);
            this.selectbirdpanel.Controls.Add(this.selectbird);
            this.selectbirdpanel.Controls.Add(this.label1);
            this.selectbirdpanel.Location = new System.Drawing.Point(79, 86);
            this.selectbirdpanel.Name = "selectbirdpanel";
            this.selectbirdpanel.Size = new System.Drawing.Size(398, 365);
            this.selectbirdpanel.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(43, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Chalector";
            // 
            // btnright
            // 
            this.btnright.Image = global::OOP_v._3.Properties.Resources.right_arrow;
            this.btnright.Location = new System.Drawing.Point(299, 141);
            this.btnright.Name = "btnright";
            this.btnright.Size = new System.Drawing.Size(84, 55);
            this.btnright.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnright.TabIndex = 3;
            this.btnright.TabStop = false;
            this.btnright.Click += new System.EventHandler(this.btnright_Click);
            // 
            // btnleft
            // 
            this.btnleft.Image = global::OOP_v._3.Properties.Resources.left_arrow;
            this.btnleft.Location = new System.Drawing.Point(27, 141);
            this.btnleft.Name = "btnleft";
            this.btnleft.Size = new System.Drawing.Size(72, 55);
            this.btnleft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnleft.TabIndex = 2;
            this.btnleft.TabStop = false;
            this.btnleft.Click += new System.EventHandler(this.btnleft_Click);
            // 
            // selectbird
            // 
            this.selectbird.Image = global::OOP_v._3.Properties.Resources.bird;
            this.selectbird.Location = new System.Drawing.Point(135, 122);
            this.selectbird.Name = "selectbird";
            this.selectbird.Size = new System.Drawing.Size(129, 104);
            this.selectbird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.selectbird.TabIndex = 1;
            this.selectbird.TabStop = false;
            // 
            // pipeTop
            // 
            this.pipeTop.Image = global::OOP_v._3.Properties.Resources.pipedown;
            this.pipeTop.Location = new System.Drawing.Point(292, -64);
            this.pipeTop.Name = "pipeTop";
            this.pipeTop.Size = new System.Drawing.Size(89, 253);
            this.pipeTop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pipeTop.TabIndex = 3;
            this.pipeTop.TabStop = false;
            // 
            // ground
            // 
            this.ground.Image = global::OOP_v._3.Properties.Resources.ground;
            this.ground.Location = new System.Drawing.Point(-22, 467);
            this.ground.Name = "ground";
            this.ground.Size = new System.Drawing.Size(604, 95);
            this.ground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ground.TabIndex = 2;
            this.ground.TabStop = false;
            // 
            // flappyBrid
            // 
            this.flappyBrid.Image = global::OOP_v._3.Properties.Resources.bird;
            this.flappyBrid.Location = new System.Drawing.Point(79, 139);
            this.flappyBrid.Name = "flappyBrid";
            this.flappyBrid.Size = new System.Drawing.Size(55, 50);
            this.flappyBrid.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flappyBrid.TabIndex = 1;
            this.flappyBrid.TabStop = false;
            // 
            // pipeBottom
            // 
            this.pipeBottom.Image = global::OOP_v._3.Properties.Resources.pipe;
            this.pipeBottom.Location = new System.Drawing.Point(399, 328);
            this.pipeBottom.Name = "pipeBottom";
            this.pipeBottom.Size = new System.Drawing.Size(89, 234);
            this.pipeBottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pipeBottom.TabIndex = 4;
            this.pipeBottom.TabStop = false;
            // 
            // btnselect
            // 
            this.btnselect.Image = global::OOP_v._3.Properties.Resources.start__1_;
            this.btnselect.Location = new System.Drawing.Point(121, 245);
            this.btnselect.Name = "btnselect";
            this.btnselect.Size = new System.Drawing.Size(161, 120);
            this.btnselect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnselect.TabIndex = 4;
            this.btnselect.TabStop = false;
            this.btnselect.Click += new System.EventHandler(this.btnselect_Click);
            this.btnselect.MouseLeave += new System.EventHandler(this.btnselect_MouseLeave);
            this.btnselect.MouseHover += new System.EventHandler(this.btnselect_MouseHover);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(152, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "Player";
            // 
            // menupanel
            // 
            this.menupanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.menupanel.Controls.Add(this.btnQuit);
            this.menupanel.Controls.Add(this.btnreset);
            this.menupanel.Controls.Add(this.lblmenuloosewin);
            this.menupanel.Location = new System.Drawing.Point(76, 97);
            this.menupanel.Name = "menupanel";
            this.menupanel.Size = new System.Drawing.Size(398, 365);
            this.menupanel.TabIndex = 6;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OOP_v._3.Properties.Resources.pause;
            this.pictureBox1.Location = new System.Drawing.Point(494, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(47, 38);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lblmenuloosewin
            // 
            this.lblmenuloosewin.AutoSize = true;
            this.lblmenuloosewin.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmenuloosewin.Location = new System.Drawing.Point(43, 20);
            this.lblmenuloosewin.Name = "lblmenuloosewin";
            this.lblmenuloosewin.Size = new System.Drawing.Size(170, 55);
            this.lblmenuloosewin.TabIndex = 0;
            this.lblmenuloosewin.Text = "MENU";
            // 
            // btnreset
            // 
            this.btnreset.AutoSize = true;
            this.btnreset.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreset.Location = new System.Drawing.Point(128, 157);
            this.btnreset.Name = "btnreset";
            this.btnreset.Size = new System.Drawing.Size(137, 39);
            this.btnreset.TabIndex = 1;
            this.btnreset.Text = "Restart";
            this.btnreset.Click += new System.EventHandler(this.btnreset_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.AutoSize = true;
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.Location = new System.Drawing.Point(150, 229);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(85, 39);
            this.btnQuit.TabIndex = 2;
            this.btnQuit.Text = "Quit";
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // Bird_Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(549, 555);
            this.Controls.Add(this.menupanel);
            this.Controls.Add(this.llblScore);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.selectbirdpanel);
            this.Controls.Add(this.pipeTop);
            this.Controls.Add(this.ground);
            this.Controls.Add(this.pipeBottom);
            this.Controls.Add(this.flappyBrid);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "Bird_Game";
            this.Text = "Bird_Game";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Bird_Game_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Bird_Game_KeyUp);
            this.selectbirdpanel.ResumeLayout(false);
            this.selectbirdpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnright)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnleft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectbird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ground)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flappyBrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnselect)).EndInit();
            this.menupanel.ResumeLayout(false);
            this.menupanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label llblScore;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox flappyBrid;
        private System.Windows.Forms.PictureBox ground;
        private System.Windows.Forms.PictureBox pipeTop;
        private System.Windows.Forms.PictureBox pipeBottom;
        private System.Windows.Forms.Timer Birdgametimer;
        private System.Windows.Forms.Panel selectbirdpanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox btnright;
        private System.Windows.Forms.PictureBox btnleft;
        private System.Windows.Forms.PictureBox selectbird;
        private System.Windows.Forms.PictureBox btnselect;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel menupanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label btnQuit;
        private System.Windows.Forms.Label btnreset;
        private System.Windows.Forms.Label lblmenuloosewin;
    }
}