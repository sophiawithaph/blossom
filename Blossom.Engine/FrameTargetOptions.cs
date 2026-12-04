using Blossom.Engine.Drawing;

namespace Blossom.Engine
{
    public class FrameTargetOptionsFloorChangedEventArgs : EventArgs;
    public class FrameTargetOptionsTargetChangedEventArgs : EventArgs;

    public class FrameTargetOptions
    {
        public event EventHandler<FrameTargetOptionsFloorChangedEventArgs>? FloorChangedEventHandler;
        public event EventHandler<FrameTargetOptionsTargetChangedEventArgs>? TargetChangedEventHandler;

        public int Floor
        {
            get;
            set
            {
                field = value;
                FloorInSeconds = 1f / value;
                FloorChangedEventHandler?.Invoke(this, new FrameTargetOptionsFloorChangedEventArgs());
            }
        }

        public int Target
        {
            get;
            set
            {
                field = value;
                TargetInSeconds = 1f / value;
                TargetChangedEventHandler?.Invoke(this, new FrameTargetOptionsTargetChangedEventArgs());
            }
        }

        public float FloorInSeconds { get; private set; }
        public float TargetInSeconds { get; private set; }

        public FrameTargetOptions(int floor, int target)
        {
            Floor = floor;
            Target = target;
        }
    }
}
