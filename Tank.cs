using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using SuperBattleCity;
using System.Linq;

public abstract class Tank
{
    #region Fields
    protected PictureBox _tankPictureBox;
    protected Form _form;
    protected int _atk;
    protected int _hp;
    #endregion

    #region Properties
    public int ATK {
        get { return _atk; }
        set { _atk = value; }
    }
    public int HP {
        get { return _hp; }
        set { _hp = value; }
    }
    #endregion

    #region Constructor
    public Tank(PictureBox tankPictureBox, Form form,  int atk, int hp)
    {
        _tankPictureBox = tankPictureBox;
        _form = form;
        ATK = atk;
        HP = hp;
    }
    #endregion

    #region Methods
    public abstract void Shoot();
    public abstract void TakeDamage(int damage);
    #endregion
}
