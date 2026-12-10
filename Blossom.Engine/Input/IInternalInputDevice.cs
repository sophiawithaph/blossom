namespace Blossom.Engine.Input
{
    internal interface IInternalInputDevice
    {
        void LockInputState();
        void ReleaseInputState();
    }
}