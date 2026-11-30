using Blossom.Engine.Drawing;

namespace Blossom.Engine.Tests.Helpers
{
    public class IncrementOnDrawNode(Counter counter) : Node
    {
        public override void Draw(IDrawContext graphics) => counter.Increment();
    }
}
