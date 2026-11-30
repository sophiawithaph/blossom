using Blossom.Engine.Drawing;
using Blossom.Engine.Tests.Helpers;

namespace Blossom.Engine.Tests
{
    public class NodeTests
    {
        [Fact]
        public void Instance()
        {
            var root = new Node();
            var child = new Node();
            
            root.Spawn(child);
            
            Assert.Single(root.Children);
            Assert.Contains(child, root.Children);
        }

        [Fact]
        public void Destroy()
        {
            var root = new Node();
            var child = new Node();
            root.Spawn(child);

            root.Despawn(child);

            Assert.Empty(root.Children);
        }

        private class IncrementOnNextNode(Counter counter) : Node
        {
            public override void Update(IFrameContext frame) => counter.Increment();
        }

        private class IncrementOnDrawNode(Counter counter) : Node
        {
            public override void Draw(IDrawContext graphics) => counter.Increment();
        }
    }
}
