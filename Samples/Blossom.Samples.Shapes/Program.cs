using Blossom.Engine;
using Blossom.Engine.Drawing;
using Blossom.Samples.Shapes;
using Blossom.Sfml;

// Draws a few static shapes and a circle that bounces off the edges of the screen.
// Close the window or press Escape to quit.
var root = new Thing();
root.Mount(new StaticShapes());
root.Mount(new BouncingCircle());

var window = new SfmlWindow { Title = "Blossom Samples: Shapes" };

var application = new Application(root, window, new SfmlKeyboard(), new SfmlMouse(window));
application.Run();