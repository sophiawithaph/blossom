using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Engine.Drawing
{
    /// <summary>
    /// Provides an abstract API to communicate with any IWindowProvider in order to draw graphics to the screen.
    /// </summary>
    /// <param name="window"></param>
    internal class InternalDrawContext(IWindow window) : IDrawContext
    {
        public void Draw(CircleDrawable circle) => window.Draw(circle);
        public void Draw(RectangleDrawable rectangle) => window.Draw(rectangle);
        public void Draw(SpriteDrawable sprite) => window.Draw(sprite);
    }
}
