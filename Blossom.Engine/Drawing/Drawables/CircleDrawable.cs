using System.Drawing;

namespace Blossom.Engine.Drawing.Drawables
{
    public class CircleDrawable : Drawable
    {
        public float Radius { get; set; } = 8f;
        public Color Color { get; set; } = Color.White;
    }
}
