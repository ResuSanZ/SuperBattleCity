using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class Battlefield
    {
        #region Fields

        private List<Wall> _walls;
        private List<Wall> _unbreakwalls;
        private List<EnemyTank> _enemyTanks;
        private Form _form;
        private Random _random = new Random();

        #endregion

        #region Constructor
        public Battlefield(Form form)
        {
            _form = form;
            _walls = new List<Wall>();
            _unbreakwalls = new List<Wall>();
            _enemyTanks = new List<EnemyTank>();
            _random = new Random();
        }

        #endregion

        #region Method
        public void SetupStage(int stageNum)
        {
            switch (stageNum)
            {
                case 1:
                    Setup_Stage1();
                    break;
                case 2:
                    Setup_Stage2();
                    break;
                case 3:
                    Setup_Stage3();
                    break;
            }
        }
        private void Setup_Stage1()
        {

            Size wallSize = new Size(12, 12);
            List<Point> wallPositions = new List<Point>();
            List<Point> unbreakPositions = new List<Point>();

            for (int y = 80; y <= 240; y += 12)
            {
                wallPositions.Add(new Point(80, y));
                wallPositions.Add(new Point(92, y));
                wallPositions.Add(new Point(104, y));
                wallPositions.Add(new Point(116, y));
                wallPositions.Add(new Point(192, y));
                wallPositions.Add(new Point(204, y));
                wallPositions.Add(new Point(216, y));
                wallPositions.Add(new Point(228, y));
                wallPositions.Add(new Point(304, y));
                wallPositions.Add(new Point(316, y));
                wallPositions.Add(new Point(328, y));
                wallPositions.Add(new Point(340, y));
                wallPositions.Add(new Point(416, y));
                wallPositions.Add(new Point(428, y));
                wallPositions.Add(new Point(440, y));
                wallPositions.Add(new Point(452, y));
                wallPositions.Add(new Point(528, y));
                wallPositions.Add(new Point(540, y));
                wallPositions.Add(new Point(552, y));
                wallPositions.Add(new Point(564, y));
            }

            for (int y = 300; y <= 348; y += 12)
            {
                wallPositions.Add(new Point(30, y));
                wallPositions.Add(new Point(42, y));
                wallPositions.Add(new Point(54, y));
                wallPositions.Add(new Point(66, y));
                wallPositions.Add(new Point(78, y));

                wallPositions.Add(new Point(150, y));
                wallPositions.Add(new Point(162, y));
                wallPositions.Add(new Point(174, y));
                wallPositions.Add(new Point(186, y));
                wallPositions.Add(new Point(198, y));
                wallPositions.Add(new Point(210, y));
                wallPositions.Add(new Point(222, y));
                wallPositions.Add(new Point(234, y));
                wallPositions.Add(new Point(246, y));
                wallPositions.Add(new Point(258, y));

                wallPositions.Add(new Point(390, y));
                wallPositions.Add(new Point(402, y));
                wallPositions.Add(new Point(414, y));
                wallPositions.Add(new Point(426, y));
                wallPositions.Add(new Point(438, y));
                wallPositions.Add(new Point(450, y));
                wallPositions.Add(new Point(462, y));
                wallPositions.Add(new Point(474, y));
                wallPositions.Add(new Point(486, y));
                wallPositions.Add(new Point(498, y));

                wallPositions.Add(new Point(570, y));
                wallPositions.Add(new Point(582, y));
                wallPositions.Add(new Point(594, y));
                wallPositions.Add(new Point(606, y));
                wallPositions.Add(new Point(618, y));
            }

            for (int y = 414; y <= 564; y += 12)
            {
                wallPositions.Add(new Point(80, y));
                wallPositions.Add(new Point(92, y));
                wallPositions.Add(new Point(104, y));
                wallPositions.Add(new Point(116, y));

                wallPositions.Add(new Point(528, y));
                wallPositions.Add(new Point(540, y));
                wallPositions.Add(new Point(552, y));
                wallPositions.Add(new Point(564, y));
            }

            for (int y = 414; y <= 504; y += 12)
            {
                wallPositions.Add(new Point(192, y));
                wallPositions.Add(new Point(204, y));
                wallPositions.Add(new Point(216, y));
                wallPositions.Add(new Point(228, y));

                wallPositions.Add(new Point(304, y));
                wallPositions.Add(new Point(316, y));
                wallPositions.Add(new Point(328, y));
                wallPositions.Add(new Point(340, y));

                wallPositions.Add(new Point(416, y));
                wallPositions.Add(new Point(428, y));
                wallPositions.Add(new Point(440, y));
                wallPositions.Add(new Point(452, y));
            }

            for (int y = 568; y <= 624; y += 12)
            {
                wallPositions.Add(new Point(280, y));
                wallPositions.Add(new Point(292, y));

                wallPositions.Add(new Point(352, y));
                wallPositions.Add(new Point(364, y));
            }

            for (int y = 568; y <= 580; y += 12)
            {
                wallPositions.Add(new Point(304, y));
                wallPositions.Add(new Point(316, y));

                wallPositions.Add(new Point(328, y));
                wallPositions.Add(new Point(340, y));
            }

            
            foreach (Point pos in wallPositions)
            {
                Wall wall = new Wall(_form, pos, wallSize, "Break");
                _walls.Add(wall);
                _form.Controls.Add(wall);
                wall.BringToFront();      
            }

            for (int y = 301; y <= 313; y += 12)
            {
                unbreakPositions.Add(new Point(30, y));
                unbreakPositions.Add(new Point(42, y));
                unbreakPositions.Add(new Point(54, y));
                unbreakPositions.Add(new Point(66, y));
                unbreakPositions.Add(new Point(78, y));

                unbreakPositions.Add(new Point(570, y));
                unbreakPositions.Add(new Point(582, y));
                unbreakPositions.Add(new Point(594, y));
                unbreakPositions.Add(new Point(606, y));
                unbreakPositions.Add(new Point(618, y));
            }

            for (int y = 210; y <= 240; y += 12)
            {
                unbreakPositions.Add(new Point(240, y));
                unbreakPositions.Add(new Point(252, y));
                unbreakPositions.Add(new Point(264, y));
                unbreakPositions.Add(new Point(276, y));
                unbreakPositions.Add(new Point(288, y));
                unbreakPositions.Add(new Point(292, y));

                unbreakPositions.Add(new Point(352, y));
                unbreakPositions.Add(new Point(364, y));
                unbreakPositions.Add(new Point(376, y));
                unbreakPositions.Add(new Point(388, y));
                unbreakPositions.Add(new Point(392, y));
                unbreakPositions.Add(new Point(404, y));
            }

            foreach (Point pos in unbreakPositions)
            {
                Wall wall = new Wall(_form, pos, wallSize, "UnBreak");
                _unbreakwalls.Add(wall);
                _form.Controls.Add(wall);
                wall.BringToFront();
            }
        }
        private void Setup_Stage2()
        {

        }
        private void Setup_Stage3()
        {

        }
        public void SpawnEnemy(int stageNum)
        {
            Point spawnLocation = new Point(0, 0);
            String EnemyRandType = "Balance";
            if (stageNum == 1)
            {
                List<Point> spawnPoints = new List<Point> { new Point(248, 151), new Point(360, 151) };
                spawnLocation = spawnPoints[_random.Next(0, spawnPoints.Count)];
                List<String>EnemyType = new List<String> { "Light", "Heavy", "Balance" };
                EnemyRandType = EnemyType[_random.Next(0, EnemyType.Count)];
            }
            else if (stageNum == 2)
            {
                List<Point> spawnPoints = new List<Point> { new Point(0, 0), new Point(0, 0) };
                spawnLocation = spawnPoints[_random.Next(0, spawnPoints.Count)];
            }
            else if (stageNum == 3)
            {
                List<Point> spawnPoints = new List<Point> { new Point(0, 0), new Point(0, 0) };
                spawnLocation = spawnPoints[_random.Next(0, spawnPoints.Count)];
            }
            EnemyTank enemyTank = new EnemyTank(_form, 0, 0, EnemyRandType, spawnLocation);
            _enemyTanks.Add(enemyTank);
        }
        public void SpawnPowerUpItem(int stageNum) 
        { 
        }
        public List<EnemyTank> GetEnemyTanks()
        {
            return _enemyTanks;
        }
        public void ClearStage()
        {
            
            foreach (Wall wall in _walls)
            {
                _form.Controls.Remove(wall);
                wall.Dispose();
            }
            _walls.Clear();

            
            foreach (Wall unbreakWall in _unbreakwalls)
            {
                _form.Controls.Remove(unbreakWall);
                unbreakWall.Dispose();
            }
            _unbreakwalls.Clear();

            foreach (EnemyTank enemyTank in _enemyTanks)
            {
                _form.Controls.Remove(enemyTank._enemyPictureBox);
                enemyTank._enemyPictureBox.Dispose();
            }
            _enemyTanks.Clear();
        }
        #endregion
    }
}