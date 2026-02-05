using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class StarUpgrade : PowerUp
    {
        #region Constructor
        public StarUpgrade(Form form, Point spawnLocation) : base(new PictureBox(), form, spawnLocation)
        {
            _item = new PictureBox();
            _item.Size = new Size(24, 24);
            _item.BackColor = Color.Yellow;
            _item.Location = spawnLocation;
            _item.Tag = this;
            form.Controls.Add(_item);
            _item.BringToFront();
        }
        #endregion

        #region Method
        public override void Skill(PlayerTank playerTank)
        {
            playerTank.ATK += 1;
            playerTank.HP += 1;
            Remove();
        }
        #endregion
    }
}
