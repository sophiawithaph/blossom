namespace Blossom.Engine.Tests.Helpers
{
    public class IncrementOnNextNode(Counter counter) : Thing
    {
        public override void Update(IFrameContext frame) => counter.Increment();
    }
}
