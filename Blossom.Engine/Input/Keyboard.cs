namespace Blossom.Engine.Input
{
    public class Keyboard : IInternalInputDevice
    {
        public enum Button
        {
            A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z,
        }

        private static readonly int buttonCount = Enum.GetValues<Button>().Length;
        private readonly bool[] held = new bool[buttonCount];
        private readonly bool[] pressed = new bool[buttonCount];
        private readonly bool[] released = new bool[buttonCount];

        public bool IsButtonHeld(Button button) => held[Index(button)];
        public bool IsButtonPressed(Button button) => pressed[Index(button)];
        public bool IsButtonReleased(Button button) => released[Index(button)];

        /// <summary>
        /// Record that a button went down. A press for a button that is already held
        /// is ignored, so OS key repeat can never report the button as pressed again.
        /// </summary>
        protected void SetButtonPressed(Button button)
        {
            var i = Index(button);

            if (held[i])
                return;

            held[i] = true;
            pressed[i] = true;
        }

        /// <summary>
        /// Record that a button went up. A release for a button that is not held is
        /// ignored, e.g. a key that was already down before the window had focus.
        /// </summary>
        protected void SetButtonReleased(Button button)
        {
            var i = Index(button);

            if (!held[i])
                return;

            held[i] = false;
            released[i] = true;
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
