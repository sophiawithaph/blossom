namespace Blossom.Engine.Input;

public interface IMouse : IButtonInputDevice<MouseButton>
{
    /// <summary>
    /// Where the mouse was when this frame began.
    /// </summary>
    Vec Position { get; }

    /// <summary>
    /// How far and in what direction the mouse has moved since the last frame.
    /// </summary>
    Vec Movement { get; }

    /// <summary>
    /// Wheel movement gathered over the last frame.
    /// </summary>
    float Scroll { get; }
}