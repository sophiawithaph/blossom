using Blossom.Engine.Input;

namespace Blossom.Engine.Tests.Dummies
{
    public class DummyKeyboard : IKeyboard
    {
        public bool IsButtonHeld(KeyboardButton key)
        {
            return false;
        }
    }
}
