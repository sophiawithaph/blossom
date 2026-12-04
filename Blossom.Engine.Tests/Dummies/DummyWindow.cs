using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Engine.Tests.Dummies
{
    internal class DummyWindow : IWindow
    {
        public event EventHandler<WindowOpenedEventArgs>? OpenedEventHandler;
        public event EventHandler<WindowCloseRequestedEventArgs>? CloseRequestedEventHandler;
        public event EventHandler<WindowClosedEventArgs>? ClosedEventHandler;

        public bool IsOpen { get; private set; }

        public int Width { get; set; } = 800;
        public int Height { get; set; } = 600;

        public void Open()
        {
            if (IsOpen)
                return;

            IsOpen = true;
            OpenedEventHandler?.Invoke(this, new WindowOpenedEventArgs());
        }

        public void InvokeWindowCloseRequested() =>
            CloseRequestedEventHandler?.Invoke(this, new WindowCloseRequestedEventArgs());

        public void Close()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            ClosedEventHandler?.Invoke(this, new WindowClosedEventArgs());
        }

        public void Clear(Color color) { }

        public void Display() { }

        public void Draw(CircleDrawable circle) { }
        public void Draw(RectangleDrawable rectangle) { }
        public void Draw(SpriteDrawable sprite) { }
        
        public bool HandlesFrameTarget { get; } = false;
        
        public bool TrySetFrameTarget(int target)
        {
            return false;
        }
    }
}
