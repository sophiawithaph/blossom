using Blossom.Engine.Drawing;
using Blossom.Engine.Input;

namespace Blossom.Engine.Tests.Dummies
{
    public class DummyFrameContext : IFrameContext
    {
        public required IScreen Screen { get; set; }
        public required IKeyboard Keyboard { get; set; }
        public float Delta { get; set; }

        public IKeyboard GetKeyboardProvider() => Keyboard;
        public float GetDeltaTime() => Delta;
    }
}
