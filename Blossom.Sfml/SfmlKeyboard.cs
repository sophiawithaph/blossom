using Blossom.Engine.Input;

namespace Blossom.Sfml
{
    public class SfmlKeyboard : IKeyboard
    {
        public bool IsButtonHeld(KeyboardButton key)
            => SFML.Window.Keyboard.IsKeyPressed(Map(key));

        public bool IsButtonPressed(KeyboardButton button)
        {
            throw new NotImplementedException();
        }

        public bool IsButtonReleased(KeyboardButton button)
        {
            throw new NotImplementedException();
        }

        private SFML.Window.Keyboard.Key Map(KeyboardButton key)
        {
            return key switch
            {
                KeyboardButton.A => SFML.Window.Keyboard.Key.A,
                KeyboardButton.B => SFML.Window.Keyboard.Key.B,
                KeyboardButton.C => SFML.Window.Keyboard.Key.C,
                KeyboardButton.D => SFML.Window.Keyboard.Key.D,
                KeyboardButton.E => SFML.Window.Keyboard.Key.E,
                KeyboardButton.F => SFML.Window.Keyboard.Key.F,
                KeyboardButton.G => SFML.Window.Keyboard.Key.G,
                KeyboardButton.H => SFML.Window.Keyboard.Key.H,
                KeyboardButton.I => SFML.Window.Keyboard.Key.I,
                KeyboardButton.J => SFML.Window.Keyboard.Key.J,
                KeyboardButton.K => SFML.Window.Keyboard.Key.K,
                KeyboardButton.L => SFML.Window.Keyboard.Key.L,
                KeyboardButton.M => SFML.Window.Keyboard.Key.M,
                KeyboardButton.N => SFML.Window.Keyboard.Key.N,
                KeyboardButton.O => SFML.Window.Keyboard.Key.O,
                KeyboardButton.P => SFML.Window.Keyboard.Key.P,
                KeyboardButton.Q => SFML.Window.Keyboard.Key.Q,
                KeyboardButton.R => SFML.Window.Keyboard.Key.R,
                KeyboardButton.S => SFML.Window.Keyboard.Key.S,
                KeyboardButton.T => SFML.Window.Keyboard.Key.T,
                KeyboardButton.U => SFML.Window.Keyboard.Key.U,
                KeyboardButton.V => SFML.Window.Keyboard.Key.V,
                KeyboardButton.W => SFML.Window.Keyboard.Key.W,
                KeyboardButton.X => SFML.Window.Keyboard.Key.X,
                KeyboardButton.Y => SFML.Window.Keyboard.Key.Y,
                KeyboardButton.Z => SFML.Window.Keyboard.Key.Z,
                _ => throw new ArgumentOutOfRangeException(nameof(key))
            };
        }
    }
}
