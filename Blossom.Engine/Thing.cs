using Blossom.Engine.Drawing;

namespace Blossom.Engine
{
    public class Thing
    {
        public StagedThingCollection Things { get; private set; } = new();

        public void Attach(Thing thing) =>
            Things.Attach(thing);
        
        public void Detach(Thing thing) =>
            Things.Detach(thing);
        
        public virtual void Update(IFrameContext frame) { }
        public virtual void Draw(IDrawContext graphics) { }
    }
}
