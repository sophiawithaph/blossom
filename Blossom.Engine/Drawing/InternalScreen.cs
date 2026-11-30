namespace Blossom.Engine.Drawing
{
    /// <summary>
    /// Exposes only the window's dimensions, so nodes cannot reach the window itself
    /// by casting the screen back to IWindow.
    /// </summary>
    internal class InternalScreen(IWindow window) : IScreen
    {
        public int Width => window.Width;
        public int Height => window.Height;
    }
}
