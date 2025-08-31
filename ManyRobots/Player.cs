using System;
using SplashKitSDK;

namespace RobotDodge
{
    public class Player
    {
        private const int PLAYER_SPEED = 4;
        private const int PLAYER_SIZE = 50;
        
        private Bitmap _playerBitmap;
        private double _x;
        private double _y;
        private bool _quit;

        public Player(double startX, double startY)
        {
            _x = startX;
            _y = startY;
            _quit = false;
            LoadPlayerBitmap();
        }

        private void LoadPlayerBitmap()
        {
            try
            {
                _playerBitmap = SplashKit.BitmapNamed("Player");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading player bitmap: {ex.Message}");
            }
        }

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public bool Quit
        {
            get { return _quit; }
        }

        public void HandleInput(Window gameWindow)
        {
            // Handle player movement
            if (SplashKit.KeyDown(KeyCode.UpKey))
            {
                _y -= PLAYER_SPEED;
            }
            
            if (SplashKit.KeyDown(KeyCode.DownKey))
            {
                _y += PLAYER_SPEED;
            }
            
            if (SplashKit.KeyDown(KeyCode.LeftKey))
            {
                _x -= PLAYER_SPEED;
            }
            
            if (SplashKit.KeyDown(KeyCode.RightKey))
            {
                _x += PLAYER_SPEED;
            }

            // Handle quit
            if (SplashKit.KeyTyped(KeyCode.EscapeKey))
            {
                _quit = true;
            }

            // Keep player on window
            StayOnWindow(gameWindow);
        }

        private void StayOnWindow(Window gameWindow)
        {
            // Keep player within window bounds
            if (_x < 0)
            {
                _x = 0;
            }
            
            if (_x > gameWindow.Width - PLAYER_SIZE)
            {
                _x = gameWindow.Width - PLAYER_SIZE;
            }
            
            if (_y < 0)
            {
                _y = 0;
            }
            
            if (_y > gameWindow.Height - PLAYER_SIZE)
            {
                _y = gameWindow.Height - PLAYER_SIZE;
            }
        }

        public void Draw()
        {
            if (_playerBitmap != null)
            {
                _playerBitmap.Draw(_x, _y);
            }
            else
            {
                // Fallback drawing if bitmap fails to load
                SplashKit.FillRectangle(Color.Blue, _x, _y, PLAYER_SIZE, PLAYER_SIZE);
            }
        }

        public bool CollidedWith(Robot robot)
        {
            if (_playerBitmap == null) return false;
            
            return _playerBitmap.CircleCollision(_x, _y, robot.CollisionCircle);
        }
    }
}
