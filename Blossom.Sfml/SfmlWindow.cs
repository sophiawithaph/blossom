using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Sfml
{
    public class SfmlWindow : Window
    {
        internal SFML.Graphics.RenderWindow? sfmlRenderWindow;

        public override string Title
        {
            get;
            set
            {
                field = value;
                sfmlRenderWindow?.SetTitle(field);
            }
        } = "Untitled Blossom Project";

        private const uint DefaultWidth = 800;
        private const uint DefaultHeight = 600;

        // The logical resolution the game draws in. It stays fixed when the player
        // resizes the window: the view is scaled to fit and letterboxed instead,
        // so these values always match the drawing coordinates.
        public override int Width => (int)DefaultWidth;
        public override int Height => (int)DefaultHeight;

        protected override void ImplOpen()
        {
            var mode = new SFML.Window.VideoMode((DefaultWidth, DefaultHeight));
            sfmlRenderWindow = new SFML.Graphics.RenderWindow(mode, Title);
            sfmlRenderWindow.Closed += OnSfmlRenderWindowClosed;
            sfmlRenderWindow.Resized += OnSfmlRenderWindowResized;
        }

        protected override void ImplClose()
        {
            if (sfmlRenderWindow == null)
                return;

            sfmlRenderWindow.Closed -= OnSfmlRenderWindowClosed;
            sfmlRenderWindow.Resized -= OnSfmlRenderWindowResized;
            sfmlRenderWindow.Close();
            sfmlRenderWindow.Dispose();
            sfmlRenderWindow = null;
        }

        public override void Clear(Color color)
        {
            if (sfmlRenderWindow == null)
                throw new InvalidOperationException();

            sfmlRenderWindow.Clear(new SFML.Graphics.Color(color.R, color.G, color.B, color.A));
        }

        public override void Display()
        {
            if (sfmlRenderWindow == null)
                throw new InvalidOperationException();

            sfmlRenderWindow.Display();
        }

        public override void Draw(CircleDrawable circle)
        {
            if (sfmlRenderWindow == null)
                throw new InvalidOperationException();

            var sfmlCircle = new SFML.Graphics.CircleShape
            {
                Position = new SFML.System.Vector2f(circle.Position.Horizontal, circle.Position.Vertical),
                Radius = circle.Radius,
                FillColor = new SFML.Graphics.Color(circle.Color.R, circle.Color.G, circle.Color.B, circle.Color.A),
            };

            sfmlRenderWindow.Draw(sfmlCircle);
        }

        public override void Draw(RectangleDrawable rectangle)
        {
            if (sfmlRenderWindow == null)
                throw new InvalidOperationException();

            var sfmlRectangle = new SFML.Graphics.RectangleShape
            {
                Position = new SFML.System.Vector2f(rectangle.Position.Horizontal, rectangle.Position.Vertical),
                Size = new SFML.System.Vector2f(rectangle.Size.Horizontal, rectangle.Size.Vertical),
                FillColor = new SFML.Graphics.Color(rectangle.Color.R, rectangle.Color.G, rectangle.Color.B, rectangle.Color.A),
            };

            sfmlRenderWindow.Draw(sfmlRectangle);
        }

        public override void Draw(SpriteDrawable sprite)
        {
            if (sfmlRenderWindow == null)
                throw new InvalidOperationException();

            // We do not throw an error here because treat null texture as not having anything to draw.
            // The draw was technically successful because we drew what was defined... nothing...
            if (sprite.Texture == null)
                return;

            // TODO: Build a cache of textures rather than recreating a new one every draw.
            // Could be some kind of Texture.Load, Texture.Unload logic rather than constructors.
            // That way developers can remove textures from the global texture cache at will.
            var sfmlTexture = new SFML.Graphics.Texture(sprite.Texture.Filename);
            var sfmlSprite = new SFML.Graphics.Sprite(sfmlTexture)
            {
                Position = new SFML.System.Vector2f(sprite.Position.Horizontal, sprite.Position.Vertical),
                Color = new SFML.Graphics.Color(sprite.Tint.R, sprite.Tint.G, sprite.Tint.B, sprite.Tint.A),
            };

            sfmlRenderWindow.Draw(sfmlSprite);
        }

        private void OnSfmlRenderWindowClosed(object? sender, EventArgs e) => InvokeCloseRequested();

        /// <summary>
        /// Keep the logical resolution and its aspect ratio when the window is resized,
        /// scaling it to fit and filling the leftover space with bars (cleared by Clear).
        /// </summary>
        private void OnSfmlRenderWindowResized(object? sender, SFML.Window.SizeEventArgs e)
        {
            // TODO: Review this resize logic.
            // Also it probably shouldn't be in the implementation.

            //if (sfmlRenderWindow == null || e.Size.X == 0 || e.Size.Y == 0)
            //    return;

            //var logicalAspect = (float)DefaultWidth / DefaultHeight;
            //var windowAspect = (float)e.Size.X / e.Size.Y;

            //// Viewport is in fractions of the window (0 to 1).
            //float viewportWidth = 1f, viewportHeight = 1f;
            //if (windowAspect > logicalAspect)
            //    viewportWidth = logicalAspect / windowAspect;   // Too wide: bars left and right.
            //else
            //    viewportHeight = windowAspect / logicalAspect;  // Too tall: bars top and bottom.

            //var view = new SFML.Graphics.View(new SFML.Graphics.FloatRect(
            //    new SFML.System.Vector2f(0, 0),
            //    new SFML.System.Vector2f(DefaultWidth, DefaultHeight)))
            //{
            //    Viewport = new SFML.Graphics.FloatRect(
            //        new SFML.System.Vector2f((1f - viewportWidth) / 2f, (1f - viewportHeight) / 2f),
            //        new SFML.System.Vector2f(viewportWidth, viewportHeight)),
            //};

            //sfmlRenderWindow.SetView(view);
        }

        public override bool HandlesFrameTarget => true;

        public override bool TrySetFrameTarget(int target)
        {
            if (target <= 0)
                throw new InvalidOperationException();

            if (sfmlRenderWindow == null)
                return false;

            sfmlRenderWindow.SetFramerateLimit((uint)target);
            return true;
        }

        protected override void ImplPollEvents()
        {
            sfmlRenderWindow?.DispatchEvents();
        }
    }
}
