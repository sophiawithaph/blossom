namespace Blossom.Engine.Drawing
{
    public class WindowOpenedEventArgs : EventArgs;
    public class WindowCloseRequestedEventArgs : EventArgs;
    public class WindowClosedEventArgs : EventArgs;

    public interface IWindow : IDrawContext
    {
        event EventHandler<WindowOpenedEventArgs>? OpenedEventHandler;
        event EventHandler<WindowCloseRequestedEventArgs> CloseRequestedEventHandler;
        event EventHandler<WindowClosedEventArgs>? ClosedEventHandler;

        bool IsOpen { get; }

        int Width { get; }
        int Height { get; }

        void Open();
        void Close();

        void Display();
        void Clear(Color color);

        bool HandlesFrameTarget { get; }
        bool TrySetFrameTarget(int target);
    }
}
