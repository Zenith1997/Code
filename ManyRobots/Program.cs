using System;
using SplashKitSDK;

namespace RobotDodge
{
    public class Program
    {
        public static void Main()
        {
            // Create the game window
            Window gameWindow = new Window("Robot Dodge", 800, 600);
            
            // Create the game object
            RobotDodge game = new RobotDodge(gameWindow);
            
            // Main game loop
            while (!game.Quit && !gameWindow.CloseRequested)
            {
                // Process window events
                SplashKit.ProcessEvents();
                
                // Handle player input
                game.HandleInput();
                
                // Update game state
                game.Update();
                
                // Draw everything
                game.Draw();
            }
            
            // Clean up
            gameWindow.Close();
        }
    }
}
