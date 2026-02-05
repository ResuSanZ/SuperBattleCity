using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class EnemyTank : Tank
    {
        #region Fields
        public PictureBox _enemyPictureBox;
        private int speed;
        private Random _random;

        private string _currentDirection;
        private List<PictureBox> _Enemybullets;
        private int _bulletSpeed = 10;
        private bool _canShoot = true;
        private int _shootDelay = 1500;
        #endregion

        #region Constructor
        public EnemyTank(Form form, int atk, int hp, string type, Point spawnLocation)
            : base(new PictureBox(), form, atk, hp)
        {
            _random = new Random();
            _enemyPictureBox = _tankPictureBox;
            _enemyPictureBox.Size = new Size(48, 48);
            _enemyPictureBox.BackColor = Color.Black;
            _enemyPictureBox.Location = spawnLocation;
            _enemyPictureBox.Tag = this;

            _Enemybullets = new List<PictureBox>();
            _currentDirection = "Up";

            if (type == "Light")
            {
                this.ATK = 1; this.HP = 5; speed = 15;
                _enemyPictureBox.BackColor = Color.Red;
            }
            else if (type == "Heavy")
            {
                this.ATK = 5; this.HP = 10; speed = 5;
                _enemyPictureBox.BackColor = Color.Green;
            }
            else if (type == "Balance")
            {
                this.ATK = 5; this.HP = 5; speed = 10;
                _enemyPictureBox.BackColor = Color.Blue;
            }

            form.Controls.Add(_enemyPictureBox);
            _enemyPictureBox.BringToFront();
        }
        #endregion

        #region Enemy_Bullet
        public override void Shoot()
        {
            if (!_canShoot || this.HP <= 0)
                return;

            PictureBox Enemybullet = new PictureBox
            {
                Size = new Size(30, 30),
                BackColor = Color.White,
                Location = new Point(
                    _tankPictureBox.Left + _tankPictureBox.Width / 4 - 4,
                    _tankPictureBox.Top + _tankPictureBox.Height / 4 - 4
                ),
                Tag = "EnemyBullet"
            };

            _form.Controls.Add(Enemybullet);
            Enemybullet.BringToFront();
            _Enemybullets.Add(Enemybullet);
            
            string bulletDirection = _currentDirection;

            Timer bulletTimer = new Timer();
            bulletTimer.Interval = 50;
            bulletTimer.Tick += (sender, e) => MoveBullet(Enemybullet, bulletDirection, bulletTimer);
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
                else if (target.Tag is PlayerTank playerTank)
                {
                    playerTank.TakeDamage(this.ATK);
                    RemoveBullet(bullet, timer);
                }
                else if (target.Tag?.ToString() == "UnBreakWall")
                {
                    RemoveBullet(bullet, timer);
                    return;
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
            _Enemybullets.Remove(bullet);
            bullet.Dispose();
            timer.Stop();
        }

        #endregion

        #region Enemy_Movement
        public void AutoMove()
        {

            int direction = _random.Next(0, 4);
            Point nextPosition = _enemyPictureBox.Location;

            switch (direction)
            {
                case 0:
                    if (_enemyPictureBox.Top > 35)
                    {
                        _currentDirection = "Up";
                        nextPosition.Y -= speed;
                    }
                    break;
                case 1:
                    if (_enemyPictureBox.Bottom < 628)
                    {
                        _currentDirection = "Down";
                        nextPosition.Y += speed;
                    }
                    break;
                case 2:
                    if (_enemyPictureBox.Left > 32)
                    {
                        _currentDirection = "Left";
                        nextPosition.X -= speed;
                    }
                    break;
                case 3:
                    if (_enemyPictureBox.Right < 630)
                    {
                        _currentDirection = "Right";
                        nextPosition.X += speed;
                    }
                    break;
            }

            if (CanMove(nextPosition))
            {
                _enemyPictureBox.Location = nextPosition;
            }
        }


        private bool CanMove(Point nextPosition)
        {
            Rectangle nextBounds = new Rectangle(nextPosition, _enemyPictureBox.Size);
            foreach (Control control in _form.Controls)
            {
                if (control is PictureBox target && target.Tag != null &&
                    (target.Tag.ToString() == "Wall" || target.Tag.ToString() == "UnBreakWall" || target.Tag is PlayerTank))
                {
                    if (nextBounds.IntersectsWith(target.Bounds))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        #endregion

        #region Methods
        public override void TakeDamage(int damage)
        {
            this.HP -= damage;
            if (this.HP <= 0)
            {
                DisposeTank();
            }
        }

        private void DisposeTank()
        {
            _form.Controls.Remove(_enemyPictureBox);
            MainGame.enemyCount--;
            _enemyPictureBox.Dispose();
        }
        #endregion
    }
}