using SuperBattleCity;
using System.Drawing;
using System.Windows.Forms;

public class GameController
{
    #region Fields
    private PictureBox _player;
    private Form _form;
    private int _moveStep = 6; // How far the player moves per step
    public bool _canpress = true;
    #endregion

    #region Constructor
    public GameController(PictureBox player, Form form)
    {
        _player = player;
        _form = form;
    }
    #endregion

    #region Methods
    private bool CanMove(Point nextPosition)
    {
        Rectangle nextBounds = new Rectangle(nextPosition, _player.Size);
        foreach (Control control in _form.Controls)
        {
            if (control is PictureBox target && target.Tag != null && (target.Tag.ToString() == "Wall" || target.Tag.ToString() == "UnBreakWall" || target.Tag is EnemyTank))
            {
                if (nextBounds.IntersectsWith(target.Bounds))
                {
                    return false;
                }
            }
        }
        return true;
    }

    public void MoveUp()
    {
        _player.Image = SuperBattleCity.Properties.Resources.Player_Up;

        Point nextPosition = new Point(_player.Left, _player.Top - _moveStep);
        if (CanMove(nextPosition) && _player.Top > 30)
        {
            _player.Top -= _moveStep;
        }
    }

    public void MoveDown()
    {
        _player.Image = SuperBattleCity.Properties.Resources.Player_Down;
        Point nextPosition = new Point(_player.Left, _player.Top + _moveStep);
        if (CanMove(nextPosition) && _player.Bottom < 628)
        {
            _player.Top += _moveStep;
        }
    }

    public void MoveLeft()
    {
        _player.Image = SuperBattleCity.Properties.Resources.Player_Left;
        Point nextPosition = new Point(_player.Left - _moveStep, _player.Top);
        if (CanMove(nextPosition) && _player.Left > 32)
        {
            _player.Left -= _moveStep;
        }
    }

    public void MoveRight()
    {
        _player.Image = SuperBattleCity.Properties.Resources.Player_Right;
        Point nextPosition = new Point(_player.Left + _moveStep, _player.Top);
        if (CanMove(nextPosition) && _player.Right < 630)
        {
            _player.Left += _moveStep;
        }
    }

    public void HandleKeyPress(Keys key)
    {
        if (_canpress)
        {
            switch (key)
            {
                case Keys.W:
                    MoveUp();
                    break;
                case Keys.S:
                    MoveDown();
                    break;
                case Keys.A:
                    MoveLeft();
                    break;
                case Keys.D:
                    MoveRight();
                    break;
            }
        }
    }
    #endregion
}
