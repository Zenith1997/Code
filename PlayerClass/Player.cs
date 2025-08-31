using SplashKitSDK;

public class Player
{
    private Bitmap _PlayerBitmap;
    private const int SPEED = 5;

    public double X { get; set; }
    public double Y { get; set; }

    public bool Quit { get; private set; } = false;

    public int Width => _PlayerBitmap.Width;
    public int Height => _PlayerBitmap.Height;

    public Player(Window gameWindow)
    {
        _PlayerBitmap = new Bitmap("Player", "Player.png");

        X = (gameWindow.Width - Width) / 2;
        Y = (gameWindow.Height - Height) / 2;
    }

    public void Draw()
    {
        _PlayerBitmap.Draw(X, Y);
    }

    public void HandleInput()
    {
        if (SplashKit.KeyDown(KeyCode.RightKey)) X += SPEED;
        if (SplashKit.KeyDown(KeyCode.LeftKey)) X -= SPEED;
        if (SplashKit.KeyDown(KeyCode.UpKey)) Y -= SPEED;
        if (SplashKit.KeyDown(KeyCode.DownKey)) Y += SPEED;

        if (SplashKit.KeyTyped(KeyCode.EscapeKey))
        {
            Quit = true;
        }
    }

    public void StayOnWindow(Window window)
    {
        const int GAP = 10;

        if (X < GAP) X = GAP;
        if (Y < GAP) Y = GAP;

        if (X + Width > window.Width - GAP)
            X = window.Width - Width - GAP;

        if (Y + Height > window.Height - GAP)
            Y = window.Height - Height - GAP;
    }
}
