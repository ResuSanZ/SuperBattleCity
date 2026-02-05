namespace SuperBattleCity
{
    partial class MainGame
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
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.Field = new System.Windows.Forms.Label();
            this.StageLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.EnemiesCountLabel = new System.Windows.Forms.Label();
            this.PlayerNameLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LivesLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.HpLabel = new System.Windows.Forms.Label();
            this.HQ = new System.Windows.Forms.PictureBox();
            this.Player = new System.Windows.Forms.PictureBox();
            this.enemyTimer = new System.Windows.Forms.Timer(this.components);
            this.dataUpdateTimer = new System.Windows.Forms.Timer(this.components);
            this.pictureRetry = new System.Windows.Forms.PictureBox();
            this.labelGameOver = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.HQ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureRetry)).BeginInit();
            this.SuspendLayout();
            // 
            // GameTimer
            // 
            this.GameTimer.Interval = 1000;
            this.GameTimer.Tick += new System.EventHandler(this.DuringGame);
            // 
            // Field
            // 
            this.Field.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.Field.BackColor = System.Drawing.Color.Black;
            this.Field.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Field.Location = new System.Drawing.Point(30, 30);
            this.Field.Name = "Field";
            this.Field.Size = new System.Drawing.Size(600, 600);
            this.Field.TabIndex = 0;
            // 
            // StageLabel
            // 
            this.StageLabel.AutoSize = true;
            this.StageLabel.Font = new System.Drawing.Font("Palatino Linotype", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StageLabel.ForeColor = System.Drawing.Color.White;
            this.StageLabel.Location = new System.Drawing.Point(636, 126);
            this.StageLabel.Name = "StageLabel";
            this.StageLabel.Size = new System.Drawing.Size(202, 64);
            this.StageLabel.TabIndex = 1;
            this.StageLabel.Text = "Stage : 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(679, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(203, 44);
            this.label2.TabIndex = 2;
            this.label2.Text = "Enemies Left";
            // 
            // EnemiesCountLabel
            // 
            this.EnemiesCountLabel.AutoSize = true;
            this.EnemiesCountLabel.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnemiesCountLabel.ForeColor = System.Drawing.Color.White;
            this.EnemiesCountLabel.Location = new System.Drawing.Point(636, 247);
            this.EnemiesCountLabel.Name = "EnemiesCountLabel";
            this.EnemiesCountLabel.Size = new System.Drawing.Size(35, 44);
            this.EnemiesCountLabel.TabIndex = 3;
            this.EnemiesCountLabel.Text = "0";
            // 
            // PlayerNameLabel
            // 
            this.PlayerNameLabel.AutoSize = true;
            this.PlayerNameLabel.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerNameLabel.ForeColor = System.Drawing.Color.White;
            this.PlayerNameLabel.Location = new System.Drawing.Point(643, 375);
            this.PlayerNameLabel.Name = "PlayerNameLabel";
            this.PlayerNameLabel.Size = new System.Drawing.Size(193, 44);
            this.PlayerNameLabel.TabIndex = 4;
            this.PlayerNameLabel.Text = "PlayerName";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(643, 419);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 44);
            this.label1.TabIndex = 5;
            this.label1.Text = "Lives :";
            // 
            // LivesLabel
            // 
            this.LivesLabel.AutoSize = true;
            this.LivesLabel.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LivesLabel.ForeColor = System.Drawing.Color.White;
            this.LivesLabel.Location = new System.Drawing.Point(748, 422);
            this.LivesLabel.Name = "LivesLabel";
            this.LivesLabel.Size = new System.Drawing.Size(35, 44);
            this.LivesLabel.TabIndex = 6;
            this.LivesLabel.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(643, 466);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 44);
            this.label3.TabIndex = 7;
            this.label3.Text = "HP :";
            // 
            // HpLabel
            // 
            this.HpLabel.AutoSize = true;
            this.HpLabel.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HpLabel.ForeColor = System.Drawing.Color.White;
            this.HpLabel.Location = new System.Drawing.Point(730, 466);
            this.HpLabel.Name = "HpLabel";
            this.HpLabel.Size = new System.Drawing.Size(35, 44);
            this.HpLabel.TabIndex = 8;
            this.HpLabel.Text = "0";
            // 
            // HQ
            // 
            this.HQ.BackColor = System.Drawing.Color.IndianRed;
            this.HQ.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.HQ.Location = new System.Drawing.Point(304, 582);
            this.HQ.Name = "HQ";
            this.HQ.Size = new System.Drawing.Size(48, 48);
            this.HQ.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.HQ.TabIndex = 10;
            this.HQ.TabStop = false;
            // 
            // Player
            // 
            this.Player.BackColor = System.Drawing.Color.Black;
            this.Player.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Player.Image = global::SuperBattleCity.Properties.Resources.Player_Up;
            this.Player.Location = new System.Drawing.Point(195, 580);
            this.Player.Name = "Player";
            this.Player.Size = new System.Drawing.Size(48, 48);
            this.Player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Player.TabIndex = 9;
            this.Player.TabStop = false;
            // 
            // enemyTimer
            // 
            this.enemyTimer.Tick += new System.EventHandler(this.enemyTimer_Tick);
            // 
            // dataUpdateTimer
            // 
            this.dataUpdateTimer.Enabled = true;
            this.dataUpdateTimer.Interval = 1;
            this.dataUpdateTimer.Tick += new System.EventHandler(this.dataUpdateTimer_Tick);
            // 
            // pictureRetry
            // 
            this.pictureRetry.BackColor = System.Drawing.Color.LightCyan;
            this.pictureRetry.Location = new System.Drawing.Point(644, 578);
            this.pictureRetry.Name = "pictureRetry";
            this.pictureRetry.Size = new System.Drawing.Size(228, 50);
            this.pictureRetry.TabIndex = 11;
            this.pictureRetry.TabStop = false;
            this.pictureRetry.Visible = false;
            this.pictureRetry.Click += new System.EventHandler(this.pictureRetry_Click);
            // 
            // labelGameOver
            // 
            this.labelGameOver.AutoSize = true;
            this.labelGameOver.BackColor = System.Drawing.Color.Transparent;
            this.labelGameOver.Font = new System.Drawing.Font("Palatino Linotype", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGameOver.ForeColor = System.Drawing.Color.Black;
            this.labelGameOver.Location = new System.Drawing.Point(633, 43);
            this.labelGameOver.Name = "labelGameOver";
            this.labelGameOver.Size = new System.Drawing.Size(260, 64);
            this.labelGameOver.TabIndex = 12;
            this.labelGameOver.Text = "GameOver";
            this.labelGameOver.Visible = false;
            // 
            // MainGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DodgerBlue;
            this.ClientSize = new System.Drawing.Size(884, 661);
            this.Controls.Add(this.labelGameOver);
            this.Controls.Add(this.pictureRetry);
            this.Controls.Add(this.HQ);
            this.Controls.Add(this.Player);
            this.Controls.Add(this.HpLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LivesLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PlayerNameLabel);
            this.Controls.Add(this.EnemiesCountLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.StageLabel);
            this.Controls.Add(this.Field);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainGame";
            this.Text = "SuperBattleCitty";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainGame_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.HQ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureRetry)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Field;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Label StageLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label EnemiesCountLabel;
        private System.Windows.Forms.Label PlayerNameLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LivesLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label HpLabel;
        private System.Windows.Forms.PictureBox Player;
        private System.Windows.Forms.PictureBox HQ;
        private System.Windows.Forms.Timer enemyTimer;
        private System.Windows.Forms.Timer dataUpdateTimer;
        private System.Windows.Forms.PictureBox pictureRetry;
        private System.Windows.Forms.Label labelGameOver;
    }
}

