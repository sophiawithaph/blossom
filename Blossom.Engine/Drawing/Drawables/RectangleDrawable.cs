using System.Drawing;

namespace Blossom.Engine.Drawing.Drawables
{
    public class RectangleDrawable : Drawable
    {
        public Vec Size { get; set; } = new Vec(8f, 8f);
        public Color Color { get; set; } = Color.White;
    }
}
