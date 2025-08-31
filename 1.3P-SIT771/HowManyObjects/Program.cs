using System;
using SplashKitSDK;

namespace HowManyObjects
{
    public class Program
    {
        public static void Main()
        {
            Window helloWindow;
            Window anotherWindow;
            Window yetAnotherWindow;

            helloWindow = new Window("Hello World", 800, 600);
            anotherWindow = new Window("Another Window", 300, 300);

            yetAnotherWindow = helloWindow;

            helloWindow.MoveTo(110, 340);
            

            anotherWindow.Clear(Color.Green);
            anotherWindow.Refresh(60);

            yetAnotherWindow.Clear(Color.Blue);
            yetAnotherWindow.Refresh(60);

            Bitmap pegasi = new Bitmap("Pegasi", "Pegasi.png");

            helloWindow.DrawBitmap(pegasi, 10, 50);
            anotherWindow.DrawBitmap(pegasi, 50, 10);

            helloWindow.Refresh(60);
            anotherWindow.Refresh(60);

            SoundEffect knock = new SoundEffect("Knock", "Knocking-8464603.wav");
            knock.Play();

            SplashKit.Delay(5000);
        }
    }
}
