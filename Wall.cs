using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace SuperBattleCity
{
    public class Wall : PictureBox
    {
        #region Field
        private string _wall_type;
        #endregion

        #region Property
        public string WallType
        {
            get { return _wall_type; }
            set { _wall_type = value; }
        }
        #endregion

        #region Constructor
        public Wall(Form form, Point location, Size size, string wallType)
        {
            if (wallType == "UnBreak")
            {
                this.BackColor = Color.White;
                this.Size = size;
                this.Location = location;
                this.Tag = "UnBreakWall";
            }
            else
            {
                this.BackColor = Color.Brown;
                this.Size = size;
                this.Location = location;
                this.Tag = "Wall";
            }
            form.Controls.Add(this);
            this.BringToFront();
            this.Visible = true;
        }
        #endregion  
    }

}
