namespace Blossom.Engine.Input
{
    public class Keyboard : IInternalInputDevice
    {
        public enum Button
        {
            Unhandled,
            A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z,
        }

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

        private static int Index(Button button)
        {
            var i = (int)button;

            if ((uint)i >= (uint)buttonCount)
                throw new ArgumentOutOfRangeException(nameof(button));

            return i;
        }

        void IInternalInputDevice.LockInputState()
        {
            
        }

        void IInternalInputDevice.ReleaseInputState()
        {
            // Clear the single frame inputs.
            Array.Clear(pressed);
            Array.Clear(released);
        }
    }
}
