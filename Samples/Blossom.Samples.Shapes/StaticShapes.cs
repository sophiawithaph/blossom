using Blossom.Engine;
using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Samples.Shapes;

/// <summary>
/// Shapes that never move, to check that rectangles, circles and colours draw correctly.
/// </summary>
public class StaticShapes : Thing
{
    private readonly RectangleDrawable redRectangle = new()
    {
        Position = new(50, 50),
        Size = new Vec(200, 100),
        Color = Color.Red,
    };

    private readonly RectangleDrawable translucentRectangle = new()
    {
        Position = new(150, 100),
        Size = new Vec(200, 100),
        Color = new(0, 0, 255, 128)
    };

    private readonly CircleDrawable greenCircle = new()
    {
        Position = new(500, 60),
        Radius = 80,
        Color = Color.Green,
    };

    public override void Draw(IDrawContext graphics)
    {
        graphics.Draw(redRectangle);
        graphics.Draw(translucentRectangle);
        graphics.Draw(greenCircle);
    }
}
