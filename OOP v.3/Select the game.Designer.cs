namespace OOP_v._3
{
    partial class Select_the_game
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnZombieGame = new System.Windows.Forms.PictureBox();
            this.btnBirdGame = new System.Windows.Forms.PictureBox();
            this.btnPacMan = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnZombieGame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnBirdGame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPacMan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(220, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(353, 42);
            this.label1.TabIndex = 3;
            this.label1.Text = "Back to main menu";
            // 
            // btnZombieGame
            // 
            this.btnZombieGame.Image = global::OOP_v._3.Properties.Resources.man;
            this.btnZombieGame.Location = new System.Drawing.Point(630, 115);
            this.btnZombieGame.Name = "btnZombieGame";
            this.btnZombieGame.Size = new System.Drawing.Size(158, 178);
            this.btnZombieGame.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnZombieGame.TabIndex = 7;
            this.btnZombieGame.TabStop = false;
            this.btnZombieGame.Click += new System.EventHandler(this.btnZombieGame_Click);
            this.btnZombieGame.MouseLeave += new System.EventHandler(this.btnZombieGame_MouseLeave);
            this.btnZombieGame.MouseHover += new System.EventHandler(this.btnZombieGame_MouseHover);
            // 
            // btnBirdGame
            // 
            this.btnBirdGame.Image = global::OOP_v._3.Properties.Resources.dove;
            this.btnBirdGame.Location = new System.Drawing.Point(63, 115);
            this.btnBirdGame.Name = "btnBirdGame";
            this.btnBirdGame.Size = new System.Drawing.Size(119, 104);
            this.btnBirdGame.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnBirdGame.TabIndex = 6;
            this.btnBirdGame.TabStop = false;
            this.btnBirdGame.Click += new System.EventHandler(this.btnBirdGame_Click);
            this.btnBirdGame.MouseLeave += new System.EventHandler(this.btnBirdGame_MouseLeave);
            this.btnBirdGame.MouseHover += new System.EventHandler(this.btnBirdGame_MouseHover);
            // 
            // btnPacMan
            // 
            this.btnPacMan.Image = global::OOP_v._3.Properties.Resources.packman;
            this.btnPacMan.Location = new System.Drawing.Point(336, 256);
            this.btnPacMan.Name = "btnPacMan";
            this.btnPacMan.Size = new System.Drawing.Size(119, 104);
            this.btnPacMan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnPacMan.TabIndex = 5;
            this.btnPacMan.TabStop = false;
            this.btnPacMan.Click += new System.EventHandler(this.btnPacMan_Click);
            this.btnPacMan.MouseLeave += new System.EventHandler(this.btnPacMan_MouseLeave);
            this.btnPacMan.MouseHover += new System.EventHandler(this.btnPacMan_MouseHover);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OOP_v._3.Properties.Resources.menu__2_;
            this.pictureBox1.Location = new System.Drawing.Point(336, 54);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(119, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            this.pictureBox1.MouseLeave += new System.EventHandler(this.pictureBox1_MouseLeave);
            this.pictureBox1.MouseHover += new System.EventHandler(this.pictureBox1_MouseHover);
            // 
            // Select_the_game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnZombieGame);
            this.Controls.Add(this.btnBirdGame);
            this.Controls.Add(this.btnPacMan);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Select_the_game";
            this.Text = "Select_the_game";
            ((System.ComponentModel.ISupportInitialize)(this.btnZombieGame)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnBirdGame)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPacMan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox btnPacMan;
        private System.Windows.Forms.PictureBox btnBirdGame;
        private System.Windows.Forms.PictureBox btnZombieGame;
    }
}