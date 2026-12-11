using Blossom.Engine.Drawing;
using Blossom.Engine.Input;

namespace Blossom.Engine
{
    internal class InternalFrameContext : IFrameContext
    {
        public required IScreen InternalScreen { get; init; }
        public required Keyboard InternalKeyboard { get; init; }
        public required Mouse InternalMouse { get; init; }
        public float InternalDelta { get; set; }

        public IScreen Screen => InternalScreen;
        public Keyboard Keyboard => InternalKeyboard;
        public Mouse Mouse => InternalMouse;
        public float Delta => InternalDelta;
    }
}
