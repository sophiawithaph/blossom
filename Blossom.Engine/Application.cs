using Blossom.Engine.Drawing;
using Blossom.Engine.Input;
using System.Diagnostics;

namespace Blossom.Engine
{
    public class Application
    {
        // Provide options for the application grouped under clearly named options
        // classes.
        public FrameTargetOptions FrameTargetOptions { get; set; } = new(30, 60);

        private readonly InternalFrameContext internalFrameContext;
        private InternalFrameContext? manualFrameContext = null;
        
        private readonly InternalDrawContext internalDrawContext;

        private readonly Window window;
        private readonly IScreen screen;

        private readonly Mouse mouse;
        private readonly Keyboard keyboard;
        private readonly IInternalInputDevice[] internalInputDevices;

        private readonly Thing root;
        private bool shouldQuit = false;

        public Application(Thing root, Window window, Keyboard keyboard, Mouse mouse)
        {
            this.root = root;
            this.window = window;
            this.keyboard = keyboard;
            this.mouse = mouse;
            screen = new InternalScreen(window);

            internalDrawContext = new InternalDrawContext(window);

            this.window.CloseRequestedEventHandler += OnWindowCloseRequested;

            internalFrameContext = new InternalFrameContext
            {
                InternalDelta = 0f,
                InternalScreen = screen,
                InternalKeyboard = keyboard,
                InternalMouse = mouse,
            };

            // Register the input devices.
            internalInputDevices = [mouse, keyboard];

            FrameTargetOptions.FloorChangedEventHandler += OnFrameTargetOptionsFloorChanged;
            FrameTargetOptions.TargetChangedEventHandler += OnFrameTargetOptionsTargetChanged;
        }

        /// <summary>
        /// Begin the game loop.
        /// This will run until Application.Quit is called.
        /// </summary>
        public void Run()
        {
            window.Open();
            ApplyFrameTarget();
            root.Things.ApplyStagedChanges();

            var frameStopwatch = Stopwatch.StartNew();

            while (true)
            {
                if (shouldQuit)
                    break;

                // Calculate delta.
                var rawDelta = (float)frameStopwatch.Elapsed.TotalSeconds;

                // Artificially slow the game down if delta becomes too big (the frame takes too long).
                // This helps prevent big choppy movement and can keep collisions consistent for the current
                // implementation of this engine.
                // If the user wants to disable clamped frames they can just set the FrameTargetOptions.Floor to 0.
                var clampedDelta = Math.Min(rawDelta, FrameTargetOptions.FloorInSeconds);
                internalFrameContext.InternalDelta = clampedDelta;

                // Restart the stopwatch so we will be able to calculate the delta for the next frame.
                frameStopwatch.Restart();

                Next(internalFrameContext);
            }

            window.Close();
            window.CloseRequestedEventHandler -= OnWindowCloseRequested;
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
                InternalKeyboard = keyboard,
                InternalMouse = mouse,
            };

            // We have to update the delta for every new manual frame.
            manualFrameContext.InternalDelta = delta;
            
            Next(manualFrameContext);
        }
        
        /// <summary>
        /// Trigger a manual step to the next frame.
        /// You would normally only do this when implementing a fully custom game
        /// loop instead of using Application.Run.
        /// </summary>
        public void Next(IFrameContext frame)
        {
            window.PollEvents();
            LockInputState();

            // Handle update.
            UpdateThingTree(root, frame);

            // Handle render.
            window.Clear(Color.Black);
            DrawThingTree(root);
            window.Display();

            // Apply staged changes.
            root.Things.ApplyStagedChanges();

            ReleaseInputState();
        }

        public void Quit()
        {
            shouldQuit = true;
        }

        /// <summary>
        /// Use recursion to update the specified Thing and all of it's children.
        /// </summary>
        /// <param name="root"></param>
        /// <param name="frame"></param>
        private static void UpdateThingTree(Thing root, IFrameContext frame)
        {
            root.Update(frame);

            foreach (var child in root.Things)
                UpdateThingTree(child, frame);
        }

        /// <summary>
        /// Use recursion to draw the specified Thing and all of it's children.
        /// </summary>
        /// <param name="thing"></param>
        private void DrawThingTree(Thing thing)
        {
            thing.Draw(internalDrawContext);

            foreach (var child in thing.Things)
                DrawThingTree(child);
        }

        private void OnWindowCloseRequested(object? sender, WindowCloseRequestedEventArgs e)
        {
            Quit();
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
            // TODO: Handle frame targets in the Application rather than relying
            // on the window to implement it.
            if (window.HandlesFrameTarget)
                window.TrySetFrameTarget(FrameTargetOptions.Target);
        }

        private void LockInputState()
        {
            foreach (var internalInputDevice in internalInputDevices)
                internalInputDevice.LockInputState();
        }

        private void ReleaseInputState()
        {
            foreach (var internalInputDevice in internalInputDevices)
                internalInputDevice.ReleaseInputState();
        }
    }
}
