using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class ShieldUpgrade : PowerUp
    {
        #region Constructor
        public ShieldUpgrade(Form form, Point spawnLocation) : base(new PictureBox(), form, spawnLocation)
        {
            _item = new PictureBox();
            _item.Size = new Size(24, 24);
            _item.BackColor = Color.Purple;
            _item.Location = spawnLocation;
            _item.Tag = this;
            form.Controls.Add(_item);
            _item.BringToFront();
        }
        #endregion

        #region Method
        public override void Skill(PlayerTank playerTank)
        {
            playerTank._shieldON = true;

            Label labelShieldStatus = new Label();
            labelShieldStatus.AutoSize = true;
            labelShieldStatus.Font = new Font("Palatino Linotype", 24F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            labelShieldStatus.ForeColor = Color.White;
            labelShieldStatus.Location = new Point(655, 322);
            labelShieldStatus.Name = "labelShieldStatus";
            labelShieldStatus.Size = new Size(203, 44);
            labelShieldStatus.TabIndex = 13;
            labelShieldStatus.Text = "--Shield On--";
            labelShieldStatus.Visible = true;
            _form.Controls.Add(labelShieldStatus);
            labelShieldStatus.BringToFront();

            Timer shieldTimer = new Timer();
            shieldTimer.Interval = 10000;
            shieldTimer.Tick += (sender, e) =>
            {
                playerTank._shieldON = false;
                shieldTimer.Stop();
                labelShieldStatus.Visible = true;
                shieldTimer.Dispose();
                labelShieldStatus.Dispose();
            };
            shieldTimer.Start();
            Remove();
        }
        #endregion
    }
}
