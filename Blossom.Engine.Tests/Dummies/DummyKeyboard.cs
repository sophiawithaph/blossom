using Blossom.Engine.Input;

namespace Blossom.Engine.Tests.Dummies
{
    /// <summary>
    /// A keyboard whose native events are raised by the test, standing in for a backend
    /// such as Blossom.Sfml.
    /// </summary>
    public class DummyKeyboard : Keyboard
    {
        public void Press(Button button) => SetButtonPressed(button);
        public void Release(Button button) => SetButtonReleased(button);
    }
}
