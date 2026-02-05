using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public abstract class PowerUp
    {
        #region Fields
        protected PictureBox _item;
        protected Form _form;
        #endregion

        #region Constructor
        public PowerUp(PictureBox item,Form form,Point spawnLocation)
        {
            _item = item;
            _form = form;
        }
        #endregion

        #region Methods
        public abstract void Skill(PlayerTank playerTank);

        public void Remove()
        {
            _form.Controls.Remove(_item);
            _item.Dispose();
        }
        #endregion
    }
}
