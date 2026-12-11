using Blossom.Engine.Drawing;
using Blossom.Engine.Input;

namespace Blossom.Engine
{
    public interface IFrameContext
    {
        float Delta { get; }
        IScreen Screen { get; }
        Keyboard Keyboard { get; }
        Mouse Mouse { get; }
    }
}
