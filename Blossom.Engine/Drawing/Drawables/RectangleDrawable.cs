using System.Drawing;

namespace Blossom.Engine.Drawing.Drawables
{
    public class RectangleDrawable(float left, float top, float width, float height, Color color)
    {
        public float Left { get; set; } = left;
        public float Top { get; set; } = top;
        public float Width { get; set; } = width;
        public float Height { get; set; } = height;
        public Color Color { get; set; } = color;
    }
}
