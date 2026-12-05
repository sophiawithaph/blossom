using Blossom.Engine.Tests.Dummies;
using Blossom.Engine.Tests.Helpers;

namespace Blossom.Engine.Tests
{
    public class ApplicationTests
    {
        [Fact]
        public void UpdateNodesRecursive()
        {
            var counter = new Counter();
            var root = new IncrementOnNextNode(counter);
            var child1 = new IncrementOnNextNode(counter);
            var child2 = new IncrementOnNextNode(counter);
            var child3 = new IncrementOnNextNode(counter);
            var child4 = new IncrementOnNextNode(counter);
            
            var application = new Application(root, new DummyWindow(), new DummyKeyboard());
            
            root.Attach(child1);
            root.Attach(child2);
            child1.Attach(child3);
            child2.Attach(child4);

            application.Next(0f);

            Assert.Equal(5, counter.Value);
        }

        [Fact]
        public void DrawNodesRecursive()
        {
            var counter = new Counter();
            var root = new IncrementOnDrawNode(counter);
            var child1 = new IncrementOnDrawNode(counter);
            var child2 = new IncrementOnDrawNode(counter);
            var child3 = new IncrementOnDrawNode(counter);
            var child4 = new IncrementOnDrawNode(counter);
            
            var application = new Application(root, new DummyWindow(), new DummyKeyboard());
            
            root.Attach(child1);
            root.Attach(child2);
            child1.Attach(child3);
            child2.Attach(child4);

            application.Next(0f);

            Assert.Equal(5, counter.Value);
        }
    }
}
