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

        public virtual bool HandlesFrameTarget => false;

        /// <summary>
        /// Open the window. Does nothing if the window is already open.
        /// </summary>
        public void Open()
        {
            if (IsOpen)
                return;

            ImplOpen();
            IsOpen = true;
            OpenedEventHandler?.Invoke(this, new WindowOpenedEventArgs());
        }

        /// <summary>
        /// Call this when the user tries to close the window, e.g. presses the cross in the corner.
        /// It invokes a CloseRequestedEventHandler which triggers the Application to try and quit.
        /// </summary>
        protected void InvokeCloseRequested()
        {
            CloseRequestedEventHandler?.Invoke(this, new WindowCloseRequestedEventArgs());
        }

        /// <summary>
        /// Closes the window. Does nothing if the window is already closed,
        /// so ClosedEventHandler is raised at most once per Open.
        /// </summary>
        public void Close()
        {
            if (!IsOpen)
                return;

            ImplClose();
            IsOpen = false;
            ClosedEventHandler?.Invoke(this, new WindowClosedEventArgs());
        }

        /// <summary>
        /// Protected implementation for opening the window.
        /// </summary>
        protected abstract void ImplOpen();

        /// <summary>
        /// Protected implementation for closing the window.
        /// </summary>
        protected abstract void ImplClose();

        public abstract void Display();
        public abstract void Clear(Color color);

        public abstract void Draw(CircleDrawable circle);
        public abstract void Draw(RectangleDrawable rectangle);
        public abstract void Draw(SpriteDrawable sprite);

        public virtual bool TrySetFrameTarget(int target)
        {
            return false;
        }

        internal void PollEvents() => ImplPollEvents();
        protected virtual void ImplPollEvents() { }
    }
}
