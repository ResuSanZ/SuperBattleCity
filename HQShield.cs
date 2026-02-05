using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class HQShield : PowerUp
    {
        #region Property
        private List<Wall> _walls;
        #endregion

        #region Constructor
        public HQShield(Form form, Point spawnLocation) : base(new PictureBox(), form, spawnLocation)
        {
            _walls = new List<Wall>();
            _item = new PictureBox();
            _item.Size = new Size(24, 24);
            _item.BackColor = Color.LightGray;
            _item.Location = spawnLocation;
            _item.Tag = this;
            form.Controls.Add(_item);
            _item.BringToFront();
        }
        #endregion

        #region Method
        public override void Skill(PlayerTank playerTank)
        {
            Size wallSize = new Size(12, 12);
            List<Point> wallPositions = new List<Point>();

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
                Wall wall = new Wall(_form, pos, wallSize, "UnBreak");
                _walls.Add(wall);
                _form.Controls.Add(wall);
                wall.BringToFront();
            }


            Timer shieldTimer = new Timer();
            shieldTimer.Interval = 10000;
            shieldTimer.Tick += (sender, e) =>
            {
                foreach (Wall wall in _walls)
                {
                    _form.Controls.Remove(wall);
                    wall.Dispose();
                }
                _walls.Clear();

                shieldTimer.Stop();
                shieldTimer.Dispose();
            };
            shieldTimer.Start();
            Remove();
        }
        #endregion
    }
}
