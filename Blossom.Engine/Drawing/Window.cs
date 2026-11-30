using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Engine.Drawing
{
    public abstract class Window : IWindow
    {
        public event EventHandler<WindowOpenedEventArgs>? OpenedEventHandler;
        public event EventHandler<WindowCloseRequestedEventArgs>? CloseRequestedEventHandler;
        public event EventHandler<WindowClosedEventArgs>? ClosedEventHandler;

        public abstract string Title { get; set; }

        public bool IsOpen { get; private set; }

        public abstract int Width { get; }
        public abstract int Height { get; }

        /// <summary>
        /// Open the window. Does nothing if the window is already open.
        /// </summary>
        public void Open()
        {
            if (IsOpen)
                return;

            OpenNativeWindow();
            IsOpen = true;
            OpenedEventHandler?.Invoke(this, new WindowOpenedEventArgs());
        }

        public virtual void RequestClose()
        {
            CloseRequestedEventHandler?.Invoke(this, new WindowCloseRequestedEventArgs());
        }

        /// <summary>
        /// Close the window. Does nothing if the window is already closed,
        /// so ClosedEventHandler is raised at most once per Open.
        /// </summary>
        public void Close()
        {
            if (!IsOpen)
                return;

            CloseNativeWindow();
            IsOpen = false;
            ClosedEventHandler?.Invoke(this, new WindowClosedEventArgs());
        }

        /// <summary>
        /// Create the backend's native window. Only called while the window is closed.
        /// </summary>
        protected abstract void OpenNativeWindow();

        /// <summary>
        /// Destroy the backend's native window. Only called while the window is open.
        /// </summary>
        protected abstract void CloseNativeWindow();

        public abstract void Display();
        public abstract void Clear(Color color);

        public abstract void Draw(CircleDrawable circle);
        public abstract void Draw(RectangleDrawable rectangle);
        public abstract void Draw(SpriteDrawable sprite);
    }
}
