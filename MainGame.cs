using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace SuperBattleCity
{
    public partial class MainGame : Form
    {
        #region Fields
        public static string playerName = "Resu";
        public static int enemyCount = 10;
        public int stageNum = 1;

        private GameController _controller;
        private PlayerTank playerTank;
        private Battlefield battlefield;
        private HeadQuarter headquarter;
        #endregion

        #region Setup_Game
        public MainGame()
        {
            InitializeComponent();
            PlayerNameLabel.Text = playerName;
            _controller = new GameController(Player,this);
            playerTank = new PlayerTank(Player, this, 5, 5);
            headquarter = new HeadQuarter(HQ);
            battlefield = new Battlefield(this);
            battlefield.SetupStage(stageNum);
            GameTimer.Start();
            enemyTimer.Start();
        }
        #endregion

        #region Timer
        private void DuringGame(object sender, EventArgs e)
        {
            //Spawn Special Item

            //StarUpgrade star = new StarUpgrade(this,new Point(30,30));
            //ShieldUpgrade shield = new ShieldUpgrade(this, new Point(30, 30));
            //HQShield hQShield = new HQShield(this,new Point(195,540));
        }

        private void enemyTimer_Tick(object sender, EventArgs e)
        {
            foreach (EnemyTank enemyTank in battlefield.GetEnemyTanks())
            {
                enemyTank.AutoMove();
                enemyTank.Shoot();
            }
        }

        private void dataUpdateTimer_Tick(object sender, EventArgs e)
        {
            EnemiesCountLabel.Text = Convert.ToString(enemyCount);
            LivesLabel.Text = Convert.ToString(playerTank.Lifes);
            HpLabel.Text = Convert.ToString(playerTank.HP);
            StageLabel.Text = $"Stage : {stageNum}";
            int EnemyInField = GetEnemyTankCount();

            if (EnemyInField < 2 && enemyCount >= 2)
            {
                battlefield.SpawnEnemy(stageNum);
            }

            foreach (Control control in this.Controls)
            {
                if (control is PictureBox target)
                {
                    if (Player.Bounds.IntersectsWith(target.Bounds))
                    {
                        if (target.Tag is StarUpgrade star)
                        {
                            star.Skill(playerTank);
                        }
                        else if (target.Tag is ShieldUpgrade shield)
                        {
                            shield.Skill(playerTank);
                        }
                        else if (target.Tag is HQShield hq_shield)
                        {
                            hq_shield.Skill(playerTank);
                        }
                    }
                }
            }

            if (enemyCount == 0) {
                switch (stageNum)
                {
                    case 1:
                        stageNum = GoNextStage(stageNum);
                        break;
                    case 2:
                        stageNum = GoNextStage(stageNum);
                        break;
                    case 3:
                        WinGame();
                        break;
                       
                }
            }

            if (playerTank.Lifes == 0 || headquarter.IsActive == false)
            {
                GameOver();
            }
        }
        #endregion

        #region Methods
        private int GoNextStage(int stageNum)
        {
            GameTimer.Stop();
            enemyTimer.Stop();
            battlefield.ClearStage();

            stageNum++;
            battlefield.SetupStage(stageNum);
            enemyCount = 10;
            Player.Location = new Point(195, 580);
            GameTimer.Start();
            enemyTimer.Start();
            return stageNum;
        }
        private void GameOver()
        {
            GameTimer.Stop();
            enemyTimer.Stop();
            pictureRetry.Visible = true;
            _controller._canpress = false;
            playerTank._canpress = false;
            labelGameOver.Visible = true;
        }
        private void WinGame() 
        { 
        
        }
        private void pictureRetry_Click(object sender, EventArgs e)
        {
            playerTank.Lifes = 2;
            enemyCount = 10;
            headquarter.IsActive = true;
            _controller._canpress = true;
            playerTank._canpress = true;

            Player.Location = new Point(195, 580);
            pictureRetry.Visible = false;
            labelGameOver.Visible = false;
            battlefield.ClearStage();
            battlefield.SetupStage(stageNum);
            GameTimer.Start();
            enemyTimer.Start();
        }
        private void MainGame_KeyDown(object sender, KeyEventArgs e)
        {
            _controller.HandleKeyPress(e.KeyCode);
            playerTank.HandleKeyPress(e.KeyCode);
        }
        public int GetEnemyTankCount()
        {
            int count = 0;

            foreach (Control control in this.Controls)
            {
                if (control is PictureBox && control.Tag is EnemyTank)
                {
                    count++;
                }
            }

            return count;
        }
        #endregion
    }
}
