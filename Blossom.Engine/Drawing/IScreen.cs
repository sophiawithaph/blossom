namespace Blossom.Engine.Drawing
{
    /// <summary>
    /// A read-only view of the surface the game renders to, for use during Update.
    /// Drawing happens in Draw through IDrawContext, not through this interface.
    /// </summary>
    public interface IScreen
    {
        int Width { get; }
        int Height { get; }
    }
}
