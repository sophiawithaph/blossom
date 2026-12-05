using Blossom.Engine.Drawing;

namespace Blossom.Engine.Tests.Helpers
{
    public class IncrementOnDrawNode(Counter counter) : Thing
    {
        public override void Draw(IDrawContext graphics) => counter.Increment();
    }
}
