
using System;
using SplashKitSDK;

public class Program
{
    public static void Main()
    {
        Window window = new Window("Make a Scene", 400, 600);

        // Load images
        Bitmap scene1 = new Bitmap("Scene1", "scene1.png");
        Bitmap scene2 = new Bitmap("Scene2", "scene2.png");
        Bitmap scene3 = new Bitmap("Scene3", "scene3.png");

        // Load sounds
        SoundEffect attitude = new SoundEffect("Attitude", "attitude.mp3");
        SoundEffect transform = new SoundEffect("Transform", "transform.mp3");
        SoundEffect fire = new SoundEffect("Fire", "stand.mp3");

        window.Clear(Color.White);
        scene1.Draw(0, 0);
        attitude.Play();
        window.Refresh(60);
        SplashKit.Delay(4000);


        window.Clear(Color.White);
        scene2.Draw(0, 0);
        transform.Play();
        window.Refresh(60);
        SplashKit.Delay(6000);


        window.Clear(Color.White);
        scene3.Draw(0, 0);
        fire.Play();
        window.Refresh(60);
        SplashKit.Delay(6000);


        window.Close();
    }
}
