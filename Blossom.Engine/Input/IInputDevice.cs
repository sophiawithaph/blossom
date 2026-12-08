namespace Blossom.Engine.Input
{
    internal interface IInputDevice
    {
        void LockInputState();
        void ReleaseInputState();
    }
}