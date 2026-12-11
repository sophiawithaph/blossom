using Blossom.Engine.Input;
using static SFML.Window.Keyboard;

namespace Blossom.Sfml
{
    public class SfmlKeyboard : Keyboard
    {
        private readonly SfmlWindow window;
        private SFML.Graphics.RenderWindow? sfmlRenderWindow;

        public SfmlKeyboard(SfmlWindow window)
        {
            this.window = window;

            window.OpenedEventHandler += OnWindowOpened;
            window.ClosedEventHandler += OnWindowClosed;
        }

        private void OnWindowOpened(object? sender, Engine.Drawing.WindowOpenedEventArgs e)
        {
            sfmlRenderWindow = window.sfmlRenderWindow
                ?? throw new InvalidOperationException();

            sfmlRenderWindow.SetKeyRepeatEnabled(false);
            sfmlRenderWindow.KeyPressed += OnSfmlRenderWindowKeyPressed;
            sfmlRenderWindow.KeyReleased += OnSfmlRenderWindowKeyReleased;
        }

        private void OnSfmlRenderWindowKeyPressed(object? sender, SFML.Window.KeyEventArgs e)
        {
            if (TryMap(e.Code, out var b)) SetButtonPressed(b);
        }

        private void OnSfmlRenderWindowKeyReleased(object? sender, SFML.Window.KeyEventArgs e)
        {
            if (TryMap(e.Code, out var b)) SetButtonReleased(b);
        }

        private void OnWindowClosed(object? sender, Engine.Drawing.WindowClosedEventArgs e)
        {
            if (sfmlRenderWindow == null)
                return; // Nothing was attached, so there's nothing to detach.

            sfmlRenderWindow.KeyPressed -= OnSfmlRenderWindowKeyPressed;
            sfmlRenderWindow.KeyReleased -= OnSfmlRenderWindowKeyReleased;
            sfmlRenderWindow = null;
        }

        private static bool TryMap(SFML.Window.Keyboard.Key sfml, out Button button)
        {
            button = sfml switch
            {
                SFML.Window.Keyboard.Key.A => Button.A,
                SFML.Window.Keyboard.Key.B => Button.B,
                SFML.Window.Keyboard.Key.C => Button.C,
                SFML.Window.Keyboard.Key.D => Button.D,
                SFML.Window.Keyboard.Key.E => Button.E,
                SFML.Window.Keyboard.Key.F => Button.F,
                SFML.Window.Keyboard.Key.G => Button.G,
                SFML.Window.Keyboard.Key.H => Button.H,
                SFML.Window.Keyboard.Key.I => Button.I,
                SFML.Window.Keyboard.Key.J => Button.J,
                SFML.Window.Keyboard.Key.K => Button.K,
                SFML.Window.Keyboard.Key.L => Button.L,
                SFML.Window.Keyboard.Key.M => Button.M,
                SFML.Window.Keyboard.Key.N => Button.N,
                SFML.Window.Keyboard.Key.O => Button.O,
                SFML.Window.Keyboard.Key.P => Button.P,
                SFML.Window.Keyboard.Key.Q => Button.Q,
                SFML.Window.Keyboard.Key.R => Button.R,
                SFML.Window.Keyboard.Key.S => Button.S,
                SFML.Window.Keyboard.Key.T => Button.T,
                SFML.Window.Keyboard.Key.U => Button.U,
                SFML.Window.Keyboard.Key.V => Button.V,
                SFML.Window.Keyboard.Key.W => Button.W,
                SFML.Window.Keyboard.Key.X => Button.X,
                SFML.Window.Keyboard.Key.Y => Button.Y,
                SFML.Window.Keyboard.Key.Z => Button.Z,
                _ => Button.Unhandled,
            };

            if (button == Button.Unhandled)
                return false;
            else
                return true;
        }
    }
}
