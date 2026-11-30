using Blossom.Engine.Drawing;

namespace Blossom.Engine
{
    public class Node
    {
        public List<Node> Children { get; private set; } = [];

        public void Spawn(Node node) =>
            Children.Add(node);
        
        public void Despawn(Node node) =>
            Children.Remove(node);
        
        public virtual void Update(IFrameContext frame) { }
        public virtual void Draw(IDrawContext graphics) { }
    }
}
