using System.Drawing;

namespace Blossom.Engine.Drawing.Drawables
{
    public class CircleDrawable(float left, float top, float radius, Color color)
    {
        public float Left { get; set; } = left;
        public float Top { get; set; } = top;
        public float Radius { get; set; } = radius;
        public Color Color { get; set; } = color;
    }
}
