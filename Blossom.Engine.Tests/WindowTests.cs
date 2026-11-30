using Blossom.Engine.Drawing;
using Blossom.Engine.Drawing.Drawables;

namespace Blossom.Engine.Tests
{
    public class WindowTests
    {
        [Fact]
        public void OpenTwice_OpensNativeWindowOnce()
        {
            var window = new CountingWindow();
            var opened = 0;
            window.OpenedEventHandler += (_, _) => opened++;

            window.Open();
            window.Open();

            Assert.True(window.IsOpen);
            Assert.Equal(1, window.OpenNativeWindowCount);
            Assert.Equal(1, opened);
        }

        [Fact]
        public void CloseTwice_ClosesNativeWindowOnce()
        {
            var window = new CountingWindow();
            var closed = 0;
            window.ClosedEventHandler += (_, _) => closed++;

            window.Open();
            window.Close();
            window.Close();

            Assert.False(window.IsOpen);
            Assert.Equal(1, window.CloseNativeWindowCount);
            Assert.Equal(1, closed);
        }

        [Fact]
        public void CloseWithoutOpen_DoesNothing()
        {
            var window = new CountingWindow();
            var closed = 0;
            window.ClosedEventHandler += (_, _) => closed++;

            window.Close();

            Assert.Equal(0, window.CloseNativeWindowCount);
            Assert.Equal(0, closed);
        }

        [Fact]
        public void CloseFromClosedHandler_DoesNotCloseAgain()
        {
            var window = new CountingWindow();
            var closed = 0;
            window.ClosedEventHandler += (_, _) =>
            {
                closed++;
                window.Close();
            };

            window.Open();
            window.Close();

            Assert.Equal(1, window.CloseNativeWindowCount);
            Assert.Equal(1, closed);
        }

        [Fact]
        public void ReopenAfterClose_OpensAgain()
        {
            var window = new CountingWindow();

            window.Open();
            window.Close();
            window.Open();

            Assert.True(window.IsOpen);
            Assert.Equal(2, window.OpenNativeWindowCount);
        }

        private class CountingWindow : Window
        {
            public int OpenNativeWindowCount { get; private set; }
            public int CloseNativeWindowCount { get; private set; }

            public override string Title { get; set; } = "";
            public override int Width => 0;
            public override int Height => 0;

            protected override void OpenNativeWindow() => OpenNativeWindowCount++;
            protected override void CloseNativeWindow() => CloseNativeWindowCount++;

            public override void Display() { }
            public override void Clear(Color color) { }
            public override void Draw(CircleDrawable circle) { }
            public override void Draw(RectangleDrawable rectangle) { }
            public override void Draw(SpriteDrawable sprite) { }
        }
    }
}
