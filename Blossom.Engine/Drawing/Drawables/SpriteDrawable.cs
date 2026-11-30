namespace Blossom.Engine.Drawing.Drawables
{
    public class SpriteDrawable
    {
        public float Left { get; set; } = 0;
        public float Top { get; set; } = 0;
        public Texture? Texture { get; set; }
        public Color Tint { get; set; } = Color.White;

        public SpriteDrawable(float left, float top, Texture texture, Color tint)
        {
            Left = left;
            Top = top;
            Texture = texture;
            Tint = tint;
        }

        public SpriteDrawable(Texture texture)
        {
            Texture = texture;
        }

        public SpriteDrawable(string filename)
        {
            Texture = new Texture(filename);
        }
    }
}
