using Blossom.Engine.Drawing;
using Blossom.Engine.Input;

namespace Blossom.Engine
{
    public interface IFrameContext
    {
        float Delta { get; }
        IScreen Screen { get; }
        IKeyboard Keyboard { get; }
        IMouse Mouse { get; }
    }
}
