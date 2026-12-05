using Blossom.Engine;
using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Samples.Shapes;

/// <summary>
/// Shapes that never move, to check that rectangles, circles and colours draw correctly.
/// </summary>
public class StaticShapes : Thing
{
    private readonly RectangleDrawable redRectangle = new(50, 50, 200, 100, Color.Red);
    private readonly RectangleDrawable translucentRectangle = new(150, 100, 200, 100, new Color(0, 0, 255, 128));
    private readonly CircleDrawable greenCircle = new(500, 60, 80, Color.Green);

    public override void Draw(IDrawContext graphics)
    {
        graphics.Draw(redRectangle);
        graphics.Draw(translucentRectangle);
        graphics.Draw(greenCircle);
    }
}
