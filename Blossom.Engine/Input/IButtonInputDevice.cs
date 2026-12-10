namespace Blossom.Engine.Input
{
    public interface IButtonInputDevice<T>
    {
        /// <summary>
        /// This should be true when the button is actively being pressed down.
        /// </summary>
        /// <returns></returns>
        bool IsButtonHeld(T button);

        /// <summary>
        /// This should only be true for the first frame a button is pressed down.
        /// </summary>
        /// <returns></returns>
        bool IsButtonPressed(T button);

        /// <summary>
        /// This should only be true for the first frame a button is no longer pressed down.
        /// </summary>
        /// <returns></returns>
        bool IsButtonReleased(T button);
    }
}
