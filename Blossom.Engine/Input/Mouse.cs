namespace Blossom.Engine.Input
{
    public class Mouse : IInternalInputDevice
    {
        public enum Button
        {
            Unhandled,
            Left,
            Right,
            Middle,
        }

        // Written by events (between frames).
        public Vec Position { get; private set; }
        public Vec Movement { get; private set; }
        public float Scroll { get; private set; }

        // Written by events (between frames).
        private Vec pendingPosition;
        private float pendingScroll;
        private bool hasPosition;

        private static readonly int buttonCount = Enum.GetValues<Button>().Length;
        private readonly bool[] held = new bool[buttonCount];
        private readonly bool[] pressed = new bool[buttonCount];
        private readonly bool[] released = new bool[buttonCount];

        public bool IsButtonHeld(Button button) => held[Index(button)];
        public bool IsButtonPressed(Button button) => pressed[Index(button)];
        public bool IsButtonReleased(Button button) => released[Index(button)];

        protected void SetButtonPressed(Button button)
        {
            held[(int)button] = true;
            pressed[(int)button] = true;
        }

        protected void SetButtonReleased(Button button)
        {
            held[(int)button] = false;
            released[(int)button] = true;
        }

        protected void RecordScrollChanged(float delta)
        {
            pendingScroll += delta;
        }

        protected void RecordPositionChanged(Vec newPosition)
        {
            pendingPosition = newPosition;

            // On the first event, start from the real position so Movement doesn't jump from (0, 0).
            if (!hasPosition)
            {
                Position = newPosition;
                hasPosition = true;
            }
        }

        private static int Index(Button button)
        {
            var i = (int)button;

            if ((uint)i >= (uint)buttonCount)
                throw new ArgumentOutOfRangeException(nameof(button));

            return i;
        }

        void IInternalInputDevice.LockInputState()
        {
            Movement = pendingPosition - Position;
            Position = pendingPosition;

            Scroll = pendingScroll;
            pendingScroll = 0f;
        }

        void IInternalInputDevice.ReleaseInputState()
        {
            // Clear the single frame inputs.
            Array.Clear(pressed);
            Array.Clear(released);

            // Reset the movement and scroll.
            Movement = Vec.Zero;
            Scroll = 0;
        }
    }
}
