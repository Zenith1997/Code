using System;
using SplashKitSDK;

public class Program
{
    public static void Main()
    {
        Window gameWindow = new Window("Robot Dodge", 800, 600);
        Player player = new Player(gameWindow);

        while (!gameWindow.CloseRequested && !player.Quit)
        {
            SplashKit.ProcessEvents();

            player.HandleInput();
            player.StayOnWindow(gameWindow);

            gameWindow.Clear(Color.White);
            player.Draw();
            gameWindow.Refresh(60);
        }
    }
}
