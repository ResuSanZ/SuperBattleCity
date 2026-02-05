using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class PlayerTank : Tank
    {
        #region Fields
        private int _lifes = 1;
        public bool _canpress = true;
        public bool _shieldON = false;
        
        private string _currentDirection;
        private List<PictureBox> _bullets;
        private int _bulletSpeed = 10;
        private bool _canShoot = true;
        private int _shootDelay = 500;
        #endregion

        #region Property
        public int Lifes
        {
            get { return _lifes; }
            set { _lifes = value; }
        }
        #endregion

        #region Constructor
        public PlayerTank(PictureBox tankPictureBox, Form form, int atk, int hp)
            : base(tankPictureBox, form, atk, hp)
        {
            _tankPictureBox.Tag = this;
            _bullets = new List<PictureBox>();
            _currentDirection = "Up";
        }
        #endregion

        #region Player_Bullet
        public override void Shoot()
        {
            if (!_canShoot)
                return;

            PictureBox bullet = new PictureBox
            {
                Size = new Size(30, 30),
                BackColor = Color.White,
                Location = new Point(
                    _tankPictureBox.Left + _tankPictureBox.Width / 4 - 4,
                    _tankPictureBox.Top + _tankPictureBox.Height / 4 - 4
                ),
                Tag = "Bullet"
            };

            _form.Controls.Add(bullet);
            bullet.BringToFront();
            _bullets.Add(bullet);

            string bulletDirection = _currentDirection;

            Timer bulletTimer = new Timer();
            bulletTimer.Interval = 50;
            bulletTimer.Tick += (sender, e) => MoveBullet(bullet, bulletDirection, bulletTimer);
            bulletTimer.Start();

            _canShoot = false;
            Timer cooldownTimer = new Timer();
            cooldownTimer.Interval = _shootDelay;
            cooldownTimer.Tick += (sender, e) =>
            {
                _canShoot = true;
                cooldownTimer.Stop();
            };
            cooldownTimer.Start();
        }

        private void MoveBullet(PictureBox bullet, string direction, Timer timer)
        {
            switch (direction)
            {
                case "Up":
                    bullet.Top -= _bulletSpeed;
                    break;
                case "Down":
                    bullet.Top += _bulletSpeed;
                    break;
                case "Left":
                    bullet.Left -= _bulletSpeed;
                    break;
                case "Right":
                    bullet.Left += _bulletSpeed;
                    break;
            }

            if (bullet.Top < 29 || bullet.Left < 29 || bullet.Right > 630 || bullet.Bottom > _form.ClientSize.Height - 29)
            {
                RemoveBullet(bullet, timer);
                return;
            }

            List<Control> collidedTargets = new List<Control>();

            foreach (Control control in _form.Controls)
            {
                if (control is PictureBox target && target != bullet && target != _tankPictureBox)
                {
                    if (bullet.Bounds.IntersectsWith(target.Bounds))
                    {
                        collidedTargets.Add(target);
                    }
                }
            }

            foreach (Control target in collidedTargets)
            {
                if (target.Tag?.ToString() == "Wall")
                {
                    _form.Controls.Remove(target);
                    target.Dispose();
                }
                else if (target.Tag?.ToString() == "UnBreakWall")
                {
                    RemoveBullet(bullet, timer);
                    return;
                }
                else if (target.Tag?.ToString() == "EnemyBullet")
                {
                    _form.Controls.Remove(target);
                    target.Dispose();
                }
                else if (target.Tag is EnemyTank enemyTank)
                {
                    enemyTank.TakeDamage(this.ATK);
                    RemoveBullet(bullet, timer);
                }
                else if (target.Tag is HeadQuarter headQuarter)
                {
                    headQuarter.OnHit();
                    RemoveBullet(bullet, timer);
                }
            }

            if (collidedTargets.Count > 0)
            {
                RemoveBullet(bullet, timer);
            }
        }

        private void RemoveBullet(PictureBox bullet, Timer timer)
        {
            _form.Controls.Remove(bullet);
            _bullets.Remove(bullet);
            bullet.Dispose();
            timer.Stop();
        }
        #endregion

        #region Methods
        public void HandleKeyPress(Keys key)
        {
            if (_canpress)
            {
                switch (key)
                {
                    case Keys.W:
                        _currentDirection = "Up";
                        break;
                    case Keys.S:
                        _currentDirection = "Down";
                        break;
                    case Keys.A:
                        _currentDirection = "Left";
                        break;
                    case Keys.D:
                        _currentDirection = "Right";
                        break;
                    case Keys.E:
                        Shoot();
                        break;
                }
            }
        }

        public override void TakeDamage(int damage)
        {
            if (_shieldON)
            {
                return;
            }

            this.HP -= damage;
            if (this.HP <= 0)
            {
                this.Lifes -= 1;
                this.HP = 5;
                _tankPictureBox.Location = new Point(195, 580);
            }
        }
        #endregion

    }
}
