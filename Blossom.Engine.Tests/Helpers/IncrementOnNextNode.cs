namespace Blossom.Engine.Tests.Helpers
{
    public class IncrementOnNextNode(Counter counter) : Node
    {
        public override void Update(IFrameContext frame) => counter.Increment();
    }
}
