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

        public Robot(Window gameWindow)
        {
            // Randomly position the robot within the window bounds
            _x = SplashKit.Rnd(gameWindow.Width - ROBOT_SIZE);
            _y = SplashKit.Rnd(gameWindow.Height - ROBOT_SIZE);
            _mainColor = Color.RandomRGB(200);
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
