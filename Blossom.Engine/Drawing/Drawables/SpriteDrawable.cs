namespace Blossom.Engine.Drawing.Drawables
{
    public class SpriteDrawable : Drawable
    {
        public Texture? Texture { get; set; } = null;
        public Color Tint { get; set; } = Color.White;
    }
}
