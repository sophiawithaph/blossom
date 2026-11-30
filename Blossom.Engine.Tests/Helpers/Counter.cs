namespace Blossom.Engine.Tests.Helpers
{
    public class Counter : ICounter
    {
        public int Value = 0;
        public int Increment() => Value++;
    }
}
