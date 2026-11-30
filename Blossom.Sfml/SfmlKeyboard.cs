using Blossom.Engine.Input;

namespace Blossom.Sfml
{
    public class SfmlKeyboard : IKeyboard
    {
        public bool IsKeyDown(Key key) => SFML.Window.Keyboard.IsKeyPressed(Map(key));

        private SFML.Window.Keyboard.Key Map(Key key)
        {
            return key switch
            {
                Key.A => SFML.Window.Keyboard.Key.A,
                Key.B => SFML.Window.Keyboard.Key.B,
                Key.C => SFML.Window.Keyboard.Key.C,
                Key.D => SFML.Window.Keyboard.Key.D,
                Key.E => SFML.Window.Keyboard.Key.E,
                Key.F => SFML.Window.Keyboard.Key.F,
                Key.G => SFML.Window.Keyboard.Key.G,
                Key.H => SFML.Window.Keyboard.Key.H,
                Key.I => SFML.Window.Keyboard.Key.I,
                Key.J => SFML.Window.Keyboard.Key.J,
                Key.K => SFML.Window.Keyboard.Key.K,
                Key.L => SFML.Window.Keyboard.Key.L,
                Key.M => SFML.Window.Keyboard.Key.M,
                Key.N => SFML.Window.Keyboard.Key.N,
                Key.O => SFML.Window.Keyboard.Key.O,
                Key.P => SFML.Window.Keyboard.Key.P,
                Key.Q => SFML.Window.Keyboard.Key.Q,
                Key.R => SFML.Window.Keyboard.Key.R,
                Key.S => SFML.Window.Keyboard.Key.S,
                Key.T => SFML.Window.Keyboard.Key.T,
                Key.U => SFML.Window.Keyboard.Key.U,
                Key.V => SFML.Window.Keyboard.Key.V,
                Key.W => SFML.Window.Keyboard.Key.W,
                Key.X => SFML.Window.Keyboard.Key.X,
                Key.Y => SFML.Window.Keyboard.Key.Y,
                Key.Z => SFML.Window.Keyboard.Key.Z,
                _ => throw new ArgumentOutOfRangeException(nameof(key))
            };
        }
    }
}
