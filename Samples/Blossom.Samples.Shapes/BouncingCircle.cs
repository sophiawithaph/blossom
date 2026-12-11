using Blossom.Engine;
using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;
using Blossom.Engine.Input;

namespace Blossom.Samples.Shapes;

/// <summary>
/// A circle that moves at a constant speed and bounces off the screen edges,
/// to check that frame delta and screen size work.
/// </summary>
public class BouncingCircle : Thing
{
    private const float Radius = 30;

    private readonly CircleDrawable circle = new(100, 300, Radius, Color.White);
    private float velocityX = 240; // Pixels per second.
    private float velocityY = 180;

    public override void Update(IFrameContext frame)
    {
        circle.Left += velocityX * frame.Delta;
        circle.Top += velocityY * frame.Delta;

        // Left and Top are the top-left corner of the circle's bounding box.
        var maxLeft = frame.Screen.Width - Radius * 2;
        var maxTop = frame.Screen.Height - Radius * 2;

        if (circle.Left < 0 || circle.Left > maxLeft)
        {
            velocityX = -velocityX;
            circle.Left = Math.Clamp(circle.Left, 0, maxLeft);
        }

        if (circle.Top < 0 || circle.Top > maxTop)
        {
            velocityY = -velocityY;
            circle.Top = Math.Clamp(circle.Top, 0, maxTop);
        }

        if (frame.Keyboard.IsButtonPressed(Keyboard.Button.A))
            Debug.Info("A key was pressed");

        if (frame.Mouse.IsButtonPressed(Mouse.Button.Left))
            Debug.Info("Left click was pressed");
    }

    public override void Draw(IDrawContext graphics) => graphics.Draw(circle);
}
