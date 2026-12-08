namespace Blossom.Engine.Input;

public interface IMouse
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

    /// <summary>
    /// This should be true when the button is actively being pressed down.
    /// </summary>
    /// <returns></returns>
    bool IsButtonHeld(MouseButton button);

    /// <summary>
    /// This should only be true for the first frame a button is pressed down.
    /// </summary>
    /// <returns></returns>
    bool IsButtonPressed(MouseButton button);

    /// <summary>
    /// This should only be true for the first frame a button is no longer pressed down.
    /// </summary>
    /// <returns></returns>
    bool IsButtonReleased(MouseButton button);
}