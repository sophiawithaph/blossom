using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Engine.Tests.Dummies
{
    internal class DummyWindow : Window
    {
        public override string Title { get; set; } = "";

        public override int Width => 800;
        public override int Height => 600;

        protected override void ImplOpen() { }
        protected override void ImplClose() { }

        public override void Clear(Color color) { }
        public override void Display() { }

        public override void Draw(CircleDrawable circle) { }
        public override void Draw(RectangleDrawable rectangle) { }
        public override void Draw(SpriteDrawable sprite) { }
    }
}
