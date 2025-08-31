using System;
using SplashKitSDK;

namespace SpaceGame
{
    public class Program
    {
        public static void Main()
        {
            SpaceGame game = new SpaceGame();
            game.Run();
        }
    }

    public class SpaceGame
    {
        private const int WINDOW_WIDTH = 600;
        private const int WINDOW_HEIGHT = 600;
        private const int SHIP_START_X = 110;
        private const int SHIP_START_Y = 110;
        private const int SHIP_MOVEMENT_SPEED = 4;
        private const int SHIP_ROTATION_SPEED = 4;
        private const int FRAME_RATE = 60;
        
        private Spaceship _playerShip;
        private Window _gameWindow;

        public SpaceGame()
        {
            LoadGameResources();
            _playerShip = new Spaceship(SHIP_START_X, SHIP_START_Y);
        }

        private void LoadGameResources()
        {
            try
            {
                SplashKit.LoadBitmap("Bullet", "Aquarii.png");
                SplashKit.LoadBitmap("Gliese", "Gliese.png");
                SplashKit.LoadBitmap("Pegasi", "Pegasi.png");
                SplashKit.LoadBitmap("Aquarii", "Fire.png");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game resources: {ex.Message}");
            }
        }

        public void Run()
        {
            _gameWindow = new Window("BlastOff", WINDOW_WIDTH, WINDOW_HEIGHT);

            while (!_gameWindow.CloseRequested)
            {
                SplashKit.ProcessEvents();
                HandlePlayerInput();
                UpdateGame();
                RenderFrame();
            }

            Cleanup();
        }

        private void HandlePlayerInput()
        {
            // Ship movement controls
            if (SplashKit.KeyDown(KeyCode.UpKey))
            {
                _playerShip.MoveForward(SHIP_MOVEMENT_SPEED);
            }
            
            if (SplashKit.KeyDown(KeyCode.DownKey))
            {
                _playerShip.MoveForward(-SHIP_MOVEMENT_SPEED);
            }
            
            if (SplashKit.KeyDown(KeyCode.LeftKey))
            {
                _playerShip.Rotate(-SHIP_ROTATION_SPEED);
            }
            
            if (SplashKit.KeyDown(KeyCode.RightKey))
            {
                _playerShip.Rotate(SHIP_ROTATION_SPEED);
            }

            // Fire bullet
            if (SplashKit.KeyTyped(KeyCode.SpaceKey))
            {
                _playerShip.Shoot();
            }
        }

        private void UpdateGame()
        {
            _playerShip.Update();
        }

        private void RenderFrame()
        {
            _gameWindow.Clear(Color.Black);
            _playerShip.Draw();
            _gameWindow.Refresh(FRAME_RATE);
        }

        private void Cleanup()
        {
            _gameWindow.Close();
            _gameWindow = null;
        }
    }

    public class Spaceship
    {
        private const double INITIAL_ANGLE = 270.0;
        private const double FULL_ROTATION = 360.0;
        
        private double _positionX;
        private double _positionY;
        private double _rotationAngle;
        private Bitmap _shipBitmap;
        private Bullet _currentBullet;

        public Spaceship(double startX, double startY)
        {
            _positionX = startX;
            _positionY = startY;
            _rotationAngle = INITIAL_ANGLE;
            _currentBullet = new Bullet();
            LoadShipBitmap();
        }

        private void LoadShipBitmap()
        {
            try
            {
                _shipBitmap = SplashKit.BitmapNamed("Aquarii");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ship bitmap: {ex.Message}");
            }
        }

        public double PositionX
        {
            get { return _positionX; }
            set { _positionX = value; }
        }

        public double PositionY
        {
            get { return _positionY; }
            set { _positionY = value; }
        }

        public double RotationAngle
        {
            get { return _rotationAngle; }
            set { _rotationAngle = value; }
        }

        public void Rotate(double rotationAmount)
        {
            _rotationAngle = (_rotationAngle + rotationAmount) % FULL_ROTATION;
            if (_rotationAngle < 0)
            {
                _rotationAngle += FULL_ROTATION;
            }
        }

        public void MoveForward(double distance)
        {
            if (_shipBitmap == null) return;

            // Calculate movement based on current rotation
            double radians = _rotationAngle * Math.PI / 180.0;
            double deltaX = Math.Cos(radians) * distance;
            double deltaY = Math.Sin(radians) * distance;

            _positionX += deltaX;
            _positionY += deltaY;
        }

        public void Draw()
        {
            if (_shipBitmap != null)
            {
                DrawingOptions rotationOptions = SplashKit.OptionRotateBmp(_rotationAngle);
                _shipBitmap.Draw(_positionX, _positionY, rotationOptions);
            }
            
            _currentBullet.Draw();
        }

        public void Shoot()
        {
            if (_shipBitmap == null) return;

            // Calculate bullet starting position (front of ship)
            double radians = _rotationAngle * Math.PI / 180.0;
            double bulletStartX = _positionX + Math.Cos(radians) * _shipBitmap.Width / 2;
            double bulletStartY = _positionY + Math.Sin(radians) * _shipBitmap.Height / 2;

            _currentBullet = new Bullet(bulletStartX, bulletStartY, _rotationAngle);
        }

        public void Update()
        {
            _currentBullet.Update();
        }
    }

    public class Bullet
    {
        private const int BULLET_SPEED = 8;
        private const double BULLET_OFFSET_X = 0.5; // Center horizontally
        private const double BULLET_OFFSET_Y = 0.5; // Center vertically
        
        private Bitmap _bulletBitmap;
        private double _positionX;
        private double _positionY;
        private double _rotationAngle;
        private bool _isActive;

        public Bullet(double x, double y, double angle)
        {
            _positionX = x;
            _positionY = y;
            _rotationAngle = angle;
            _isActive = true;
            LoadBulletBitmap();
            CenterBulletPosition();
        }

        public Bullet()
        {
            _isActive = false;
        }

        private void LoadBulletBitmap()
        {
            try
            {
                _bulletBitmap = SplashKit.BitmapNamed("Bullet");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading bullet bitmap: {ex.Message}");
                _isActive = false;
            }
        }

        private void CenterBulletPosition()
        {
            if (_bulletBitmap != null)
            {
                _positionX -= _bulletBitmap.Width * BULLET_OFFSET_X;
                _positionY -= _bulletBitmap.Height * BULLET_OFFSET_Y;
            }
        }

        public void Update()
        {
            if (!_isActive || _bulletBitmap == null) return;

            // Move bullet forward in the direction it's facing
            double radians = _rotationAngle * Math.PI / 180.0;
            double deltaX = Math.Cos(radians) * BULLET_SPEED;
            double deltaY = Math.Sin(radians) * BULLET_SPEED;

            _positionX += deltaX;
            _positionY += deltaY;

            // Deactivate bullet if it goes off screen
            if (IsOffScreen())
            {
                _isActive = false;
            }
        }

        private bool IsOffScreen()
        {
            return (_positionX > SplashKit.ScreenWidth() || _positionX < 0) ||
                   (_positionY > SplashKit.ScreenHeight() || _positionY < 0);
        }

        public void Draw()
        {
            if (_isActive && _bulletBitmap != null)
            {
                DrawingOptions rotationOptions = SplashKit.OptionRotateBmp(_rotationAngle);
                _bulletBitmap.Draw(_positionX, _positionY, rotationOptions);
            }
        }
    }
}
