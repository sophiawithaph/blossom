using Blossom.Engine.Drawing;
using Blossom.Engine.Input;
using System.Diagnostics;

namespace Blossom.Engine
{
    public class Application
    {
        public FrameTargetOptions FrameTargetOptions { get; set; } = new(30, 240);

        private readonly InternalFrameContext internalFrameContext;
        private InternalFrameContext? manualFrameContext = null;
        
        private readonly InternalDrawContext internalDrawContext;

        private readonly IWindow window;
        private readonly IScreen screen;
        private readonly IKeyboard keyboard;

        private readonly Node root;
        private bool shouldQuit = false;

        public Application(Node root, IWindow window, IKeyboard keyboard)
        {
            this.root = root;
            this.window = window;
            this.keyboard = keyboard;
            screen = new InternalScreen(window);

            internalDrawContext = new InternalDrawContext(window);

            this.window.CloseRequestedEventHandler += OnCloseRequestedEventHandler;

            internalFrameContext = new InternalFrameContext
            {
                InternalDelta = 0f,
                InternalScreen = screen,
                InternalKeyboard = keyboard,
            };

            FrameTargetOptions.FloorChangedEventHandler += OnFrameTargetOptionsFloorChanged;
            FrameTargetOptions.TargetChangedEventHandler += OnFrameTargetOptionsTargetChanged;
        }

        private void OnFrameTargetOptionsFloorChanged(object? sender, FrameTargetOptionsFloorChangedEventArgs e)
        {
            
        }

        private void OnFrameTargetOptionsTargetChanged(object? sender, FrameTargetOptionsTargetChangedEventArgs e)
        {
            ApplyFrameTarget();
        }

        private void ApplyFrameTarget()
        {
            if (window.HandlesFrameTarget)
                window.TrySetFrameTarget(FrameTargetOptions.Target);
        }

        /// <summary>
        /// Begin the game loop.
        /// This will run until Application.Quit is called.
        /// </summary>
        public void Run()
        {
            window.Open();
            ApplyFrameTarget();

            var frameStopwatch = Stopwatch.StartNew();

            while (true)
            {
                if (shouldQuit)
                    break;

                // Calculate delta.
                internalFrameContext.InternalDelta = (float)frameStopwatch.Elapsed.TotalSeconds;
                frameStopwatch.Restart();

                Next(internalFrameContext);
            }

            window.Close();
            window.CloseRequestedEventHandler -= OnCloseRequestedEventHandler;
        }

        /// <summary>
        /// Trigger a manual step to the next frame only specifying a delta.
        /// You would normally only do this when implementing a fully custom game loop
        /// instead of using Application.Run.
        /// </summary>
        public void Next(float delta)
        {
            // Initialise the manual frame controller if it does not exist yet.
            // We do this because applications will not all need to step frames manually.
            // This should be relatively low cost and will only happen once.
            manualFrameContext ??= new InternalFrameContext
            {
                InternalScreen = screen,
                InternalKeyboard = keyboard
            };
            
            manualFrameContext.InternalDelta = delta;
            
            // Handle update.
            UpdateNodesRecursive(root, manualFrameContext);

            // Handle render.
            window.Clear(Color.Black);
            DrawNodesRecursive(root);
            window.Display();
        }
        
        /// <summary>
        /// Trigger a manual step to the next frame.
        /// You would normally only do this when implementing a fully custom game loop
        /// instead of using Application.Run.
        /// </summary>
        public void Next(IFrameContext frame)
        {
            // Handle update.
            UpdateNodesRecursive(root, frame);

            // Handle render.
            window.Clear(Color.Black);
            DrawNodesRecursive(root);
            window.Display();
        }

        public void Quit()
        {
            shouldQuit = true;
        }

        private static void UpdateNodesRecursive(Node node, IFrameContext frame)
        {
            node.Update(frame);
            node.Children.ForEach(child => UpdateNodesRecursive(child, frame));
        }

        private void DrawNodesRecursive(Node node)
        {
            node.Draw(internalDrawContext);
            node.Children.ForEach(DrawNodesRecursive);
        }

        private void OnCloseRequestedEventHandler(object? sender, WindowCloseRequestedEventArgs e)
        {
            Quit();
        }
    }
}
