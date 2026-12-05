using Blossom.Engine.Drawing;

namespace Blossom.Engine
{
    public class Thing
    {
        public StagedThingCollection Things { get; private set; } = new();

        public void Mount(Thing thing) =>
            Things.Mount(thing);
        
        public void Dismount(Thing thing) =>
            Things.Dismount(thing);
        
        public virtual void Update(IFrameContext frame) { }
        public virtual void Draw(IDrawContext graphics) { }
    }
}
