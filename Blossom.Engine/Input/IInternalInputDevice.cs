namespace Blossom.Engine.Input
{
    internal interface IInternalInputDevice
    {
        internal abstract void LockInputState();
        internal abstract void ReleaseInputState();
    }
}