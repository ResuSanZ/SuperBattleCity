using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class HeadQuarter
    {
        #region Field
        private PictureBox _Headquarter;
        #endregion

        #region Property
        public bool IsActive { get; set; }
        #endregion

        #region Constructor
        public HeadQuarter(PictureBox HQ)
        {
            _Headquarter = HQ;
            _Headquarter.Tag = this;
            IsActive = true;
        }
        #endregion

        #region Method
        public void OnHit()
        {
            IsActive = false;
            _Headquarter.BackColor = System.Drawing.Color.Red;
        }
        #endregion
    }
}
