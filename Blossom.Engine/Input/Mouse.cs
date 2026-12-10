namespace Blossom.Engine.Input
{
    public class Mouse : IMouse, IInternalInputDevice
    {
        private static readonly int buttonCount = Enum.GetValues<MouseButton>().Length;

        private readonly bool[] held = new bool[buttonCount];
        private readonly bool[] pressed = new bool[buttonCount];
        private readonly bool[] released = new bool[buttonCount];

        public Vec Position => throw new NotImplementedException();

        public Vec Movement => throw new NotImplementedException();

        public float Scroll => throw new NotImplementedException();

        public bool IsButtonHeld(MouseButton button) => held[Index(button)];
        public bool IsButtonPressed(MouseButton button) => pressed[Index(button)];
        public bool IsButtonReleased(MouseButton button) => released[Index(button)];

        protected void SetButtonPressed(MouseButton button)
        {
            held[(int)button] = true;
            pressed[(int)button] = true;
        }

        protected void SetButtonReleased(MouseButton button)
        {
            held[(int)button] = false;
            released[(int)button] = true;
        }

        private static int Index(MouseButton button)
        {
            var i = (int)button;

            if ((uint)i >= (uint)buttonCount)
                throw new ArgumentOutOfRangeException(nameof(button));

            return i;
        }

        void IInternalInputDevice.LockInputState() { }

        void IInternalInputDevice.ReleaseInputState()
        {
            // Clear the single frame inputs.
            Array.Clear(pressed);
            Array.Clear(released);
        }
    }
}
