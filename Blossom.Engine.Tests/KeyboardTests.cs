using Blossom.Engine.Input;
using Blossom.Engine.Tests.Dummies;
using Button = Blossom.Engine.Input.Keyboard.Button;

namespace Blossom.Engine.Tests
{
    /// <summary>
    /// Native key events are raised between frames, as a backend does while polling
    /// window events, and the state is read by a Thing during Update.
    /// </summary>
    public class KeyboardTests
    {
        [Fact]
        public void RepeatedPressWhileHeld_IsPressedOnFirstFrameOnly()
        {
            var (application, keyboard, recorder) = Create();

            keyboard.Press(Button.A);
            application.Next(0f);

            // Simulate OS key repeat over the following frames.
            for (var frame = 0; frame < 5; frame++)
            {
                keyboard.Press(Button.A);
                application.Next(0f);
            }

            Assert.Equal([true, false, false, false, false, false], recorder.Pressed);
            Assert.All(recorder.Held, Assert.True);
        }

        [Fact]
        public void RepeatedPressWithinOneFrame_IsPressedOnce()
        {
            var (application, keyboard, recorder) = Create();

            keyboard.Press(Button.A);
            keyboard.Press(Button.A);
            keyboard.Press(Button.A);
            application.Next(0f);
            application.Next(0f);

            Assert.Equal([true, false], recorder.Pressed);
        }

        [Fact]
        public void PressAfterRelease_IsPressedAgain()
        {
            var (application, keyboard, recorder) = Create();

            keyboard.Press(Button.A);
            application.Next(0f);
            keyboard.Release(Button.A);
            application.Next(0f);
            keyboard.Press(Button.A);
            application.Next(0f);

            Assert.Equal([true, false, true], recorder.Pressed);
            Assert.Equal([false, true, false], recorder.Released);
        }

        [Fact]
        public void ReleaseWithoutPress_IsIgnored()
        {
            var (application, keyboard, recorder) = Create();

            keyboard.Release(Button.A);
            application.Next(0f);

            Assert.Equal([false], recorder.Released);
            Assert.Equal([false], recorder.Held);
        }

        [Fact]
        public void RepeatedRelease_IsReleasedOnce()
        {
            var (application, keyboard, recorder) = Create();

            keyboard.Press(Button.A);
            application.Next(0f);
            keyboard.Release(Button.A);
            application.Next(0f);
            keyboard.Release(Button.A);
            application.Next(0f);

            Assert.Equal([false, true, false], recorder.Released);
        }

        private static (Application, DummyKeyboard, ButtonRecorder) Create()
        {
            var keyboard = new DummyKeyboard();
            var recorder = new ButtonRecorder(Button.A);
            var application = new Application(recorder, new DummyWindow(), keyboard, new DummyMouse());
            return (application, keyboard, recorder);
        }

        /// <summary>
        /// Records the state of one button on every frame.
        /// </summary>
        private class ButtonRecorder(Button button) : Thing
        {
            public List<bool> Pressed { get; } = [];
            public List<bool> Held { get; } = [];
            public List<bool> Released { get; } = [];

            public override void Update(IFrameContext frame)
            {
                Pressed.Add(frame.Keyboard.IsButtonPressed(button));
                Held.Add(frame.Keyboard.IsButtonHeld(button));
                Released.Add(frame.Keyboard.IsButtonReleased(button));
            }
        }
    }
}
