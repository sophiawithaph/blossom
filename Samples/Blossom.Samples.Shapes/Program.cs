using Blossom.Engine;
using Blossom.Samples.Shapes;
using Blossom.Sfml;

// Draws a few static shapes and a circle that bounces off the edges of the screen.
// Close the window or press Escape to quit.
var root = new Thing();
root.Attach(new StaticShapes());
root.Attach(new BouncingCircle());
root.Things.ApplyStagedChanges();

var window = new SfmlWindow { Title = "Blossom Samples: Shapes" };
var application = new Application(root, window, new SfmlKeyboard());
application.Run();
