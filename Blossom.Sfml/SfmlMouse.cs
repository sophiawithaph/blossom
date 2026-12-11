using Blossom.Engine;
using Blossom.Engine.Input;

namespace Blossom.Sfml
{
    public class SfmlMouse : Mouse
    {
        private readonly SfmlWindow window;
        private SFML.Graphics.RenderWindow? sfmlRenderWindow;

        public SfmlMouse(SfmlWindow window)
        {
            this.window = window;

            window.OpenedEventHandler += OnWindowOpened;
            window.ClosedEventHandler += OnWindowClosed;
        }

        private void OnWindowOpened(object? sender, Engine.Drawing.WindowOpenedEventArgs e)
        {
            sfmlRenderWindow = window.sfmlRenderWindow
                ?? throw new InvalidOperationException();

            sfmlRenderWindow.MouseButtonPressed += OnSfmlRenderWindowMouseButtonPressed;
            sfmlRenderWindow.MouseButtonReleased += OnSfmlRenderWindowMouseButtonReleased;
            sfmlRenderWindow.MouseMoved += OnSfmlRenderWindowMouseMoved;
            sfmlRenderWindow.MouseWheelScrolled += OnSfmlRenderWindowMouseWheelScrolled;
        }

        private void OnWindowClosed(object? sender, Engine.Drawing.WindowClosedEventArgs e)
        {
            if (sfmlRenderWindow == null)
                return; // Nothing was attached, so there's nothing to detach.

            sfmlRenderWindow.MouseButtonPressed -= OnSfmlRenderWindowMouseButtonPressed;
            sfmlRenderWindow.MouseButtonReleased -= OnSfmlRenderWindowMouseButtonReleased;
            sfmlRenderWindow.MouseMoved -= OnSfmlRenderWindowMouseMoved;
            sfmlRenderWindow.MouseWheelScrolled -= OnSfmlRenderWindowMouseWheelScrolled;
            sfmlRenderWindow = null;
        }

        private void OnSfmlRenderWindowMouseButtonPressed(object? sender, SFML.Window.MouseButtonEventArgs e)
        {
            if (TryMap(e.Button, out var b)) SetButtonPressed(b);
        }

        private void OnSfmlRenderWindowMouseButtonReleased(object? sender, SFML.Window.MouseButtonEventArgs e)
        {
            if (TryMap(e.Button, out var b)) SetButtonReleased(b);
        }

        private void OnSfmlRenderWindowMouseMoved(object? sender, SFML.Window.MouseMoveEventArgs e)
        {
            var newPosition = new Vec(e.Position.X, e.Position.Y);
            RecordPositionChanged(newPosition);
        }

        private void OnSfmlRenderWindowMouseWheelScrolled(object? sender, SFML.Window.MouseWheelScrollEventArgs e)
        {
            if (e.Wheel == SFML.Window.Mouse.Wheel.Vertical)
                RecordScrollChanged(e.Delta);
        }

        private static bool TryMap(SFML.Window.Mouse.Button sfml, out MouseButton button)
        {
            switch (sfml)
            {
                case
                    SFML.Window.Mouse.Button.Left: button = MouseButton.Left;
                    return true;
                case
                    SFML.Window.Mouse.Button.Right: button = MouseButton.Right;
                    return true;
                case
                    SFML.Window.Mouse.Button.Middle: button = MouseButton.Middle;
                    return true;
                default:
                    button = default;
                    return false;
            }
        }
    }
}