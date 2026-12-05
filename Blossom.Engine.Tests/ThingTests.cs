using Blossom.Engine.Drawing;
using Blossom.Engine.Tests.Helpers;

namespace Blossom.Engine.Tests
{
    public class ThingTests
    {
        [Fact]
        public void Instance()
        {
            var root = new Thing();
            var child = new Thing();
            
            root.Attach(child);
            
            Assert.Single(root.Things);
            Assert.Contains(child, root.Things);
        }

        [Fact]
        public void Destroy()
        {
            var root = new Thing();
            var child = new Thing();
            root.Attach(child);

            root.Detach(child);

            Assert.Empty(root.Things);
        }

        private class IncrementOnNextThing(Counter counter) : Thing
        {
            public override void Update(IFrameContext frame) => counter.Increment();
        }

        private class IncrementOnDrawThing(Counter counter) : Thing
        {
            public override void Draw(IDrawContext graphics) => counter.Increment();
        }
    }
}
