using System;
using SplashKitSDK;

namespace RobotDodge
{
    public class Robot
    {
        private const int ROBOT_SIZE = 50;
        private const int EYE_SIZE = 10;
        private const int MOUTH_WIDTH = 25;
        private const int MOUTH_HEIGHT = 10;
        private const int COLLISION_RADIUS = 20;
        
        private double _x;
        private double _y;
        private Color _mainColor;
        private Vector2D _velocity;

        public Robot(Window gameWindow, Player player)
        {
            // Start robot off-screen at random position
            Random random = new Random();
            int side = random.Next(4); // 0: left, 1: right, 2: top, 3: bottom
            
            switch (side)
            {
                case 0: // Left side
                    _x = -ROBOT_SIZE;
                    _y = random.Next(0, gameWindow.Height - ROBOT_SIZE);
                    break;
                case 1: // Right side
                    _x = gameWindow.Width;
                    _y = random.Next(0, gameWindow.Height - ROBOT_SIZE);
                    break;
                case 2: // Top side
                    _x = random.Next(0, gameWindow.Width - ROBOT_SIZE);
                    _y = -ROBOT_SIZE;
                    break;
                case 3: // Bottom side
                    _x = random.Next(0, gameWindow.Width - ROBOT_SIZE);
                    _y = gameWindow.Height;
                    break;
            }
            
            _mainColor = Color.RandomRGB(200);
            
            // Calculate velocity to move toward player
            Point2D fromPt = SplashKit.PointAt(_x + ROBOT_SIZE / 2, _y + ROBOT_SIZE / 2);
            Point2D toPt = SplashKit.PointAt(player.X + 25, player.Y + 25);
            Vector2D dir = SplashKit.UnitVector(SplashKit.VectorPointToPoint(fromPt, toPt));
            _velocity = SplashKit.VectorMultiply(dir, 2); // Speed of 2
        }

        public double X
        {
            get { return _x; }
        }

        public double Y
        {
            get { return _y; }
        }

        public Color MainColor
        {
            get { return _mainColor; }
        }

        public int Width
        {
            get { return ROBOT_SIZE; }
        }

        public int Height
        {
            get { return ROBOT_SIZE; }
        }

        public Circle CollisionCircle
        {
            get
            {
                // Calculate center of robot for collision circle
                double centerX = _x + ROBOT_SIZE / 2;
                double centerY = _y + ROBOT_SIZE / 2;
                return SplashKit.CircleAt(centerX, centerY, COLLISION_RADIUS);
            }
        }

        public void Update()
        {
            // Move robot by its velocity
            _x += _velocity.X;
            _y += _velocity.Y;
        }

        public bool IsOffscreen(Window screen)
        {
            // Check if robot is off screen using a single return statement
            return _x < -Width || _x > screen.Width || _y < -Height || _y > screen.Height;
        }

        public void Draw()
        {
            // Calculate positions for robot features
            double leftX = _x + 12;
            double rightX = _x + 27;
            double eyeY = _y + 10;
            double mouthY = _y + 30;

            // Draw robot body (gray rectangle)
            SplashKit.FillRectangle(Color.Gray, _x, _y, ROBOT_SIZE, ROBOT_SIZE);

            // Draw left eye (main color)
            SplashKit.FillRectangle(_mainColor, leftX, eyeY, EYE_SIZE, EYE_SIZE);

            // Draw right eye (main color)
            SplashKit.FillRectangle(_mainColor, rightX, eyeY, EYE_SIZE, EYE_SIZE);

            // Draw mouth background (main color)
            SplashKit.FillRectangle(_mainColor, leftX, mouthY, MOUTH_WIDTH, MOUTH_HEIGHT);

            // Draw mouth opening (black rectangle)
            SplashKit.FillRectangle(Color.Black, leftX + 2, mouthY + 2, MOUTH_WIDTH - 4, MOUTH_HEIGHT - 4);
        }
    }
}
