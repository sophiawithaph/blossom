using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Engine.Drawing
{
    public interface IDrawContext
    {
        void Draw(CircleDrawable circle);
        void Draw(RectangleDrawable rectangle);
        void Draw(SpriteDrawable sprite);
    }
}
