using System;
using SplashKitSDK;

namespace RobotDodge
{
    public class RobotDodge
    {
        private Player _player;
        private Window _gameWindow;
        private Robot _testRobot;

        public RobotDodge(Window gameWindow)
        {
            _gameWindow = gameWindow;
            _player = new Player(100, 100); // Start player at position (100, 100)
            _testRobot = RandomRobot();
        }

        public bool Quit
        {
            get
            {
                return _player.Quit;
            }
        }

        public void HandleInput()
        {
            _player.HandleInput(_gameWindow);
        }

        public void Draw()
        {
            // Clear the game window
            _gameWindow.Clear(Color.White);
            
            // Draw the robot first (behind the player)
            _testRobot.Draw();
            
            // Draw the player on top
            _player.Draw();
            
            // Refresh the window
            _gameWindow.Refresh(60);
        }

        public void Update()
        {
            // Check for collision between player and robot
            if (_player.CollidedWith(_testRobot))
            {
                // Create a new robot at a random location
                _testRobot = RandomRobot();
            }
        }

        private Robot RandomRobot()
        {
            return new Robot(_gameWindow);
        }
    }
}
