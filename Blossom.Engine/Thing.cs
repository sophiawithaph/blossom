using Blossom.Engine.Drawing;

namespace Blossom.Engine
{
    public class Thing
    {
        public List<Thing> Things { get; private set; } = [];

        public void Spawn(Thing node) =>
            Things.Add(node);
        
        public void Despawn(Thing node) =>
            Things.Remove(node);
        
        public virtual void Update(IFrameContext frame) { }
        public virtual void Draw(IDrawContext graphics) { }
    }
}
