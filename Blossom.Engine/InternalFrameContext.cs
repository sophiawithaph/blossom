using Blossom.Engine.Drawing;
using Blossom.Engine.Input;

namespace Blossom.Engine
{
    internal class InternalFrameContext : IFrameContext
    {
        public required IScreen InternalScreen { get; init; }
        public required IKeyboard InternalKeyboard { get; init; }
        public required IMouse InternalMouse { get; init; }
        public float InternalDelta { get; set; }

        public IScreen Screen => InternalScreen;
        public IKeyboard Keyboard => InternalKeyboard;
        public IMouse Mouse => InternalMouse;
        public float Delta => InternalDelta;
    }
}
