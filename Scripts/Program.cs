using MineCrap.ApplicationWnd;
using MineCrap.Components;
using MineCrap.Enums;
using MineCrap.Rendering;
using System.Numerics;

namespace MineCrap
{
    internal class Program
    {
        internal static uint width = 800;
        internal static uint height = 400;

        internal static bool vsync = false;

        private static Window? currentWnd = null;
        private static Camera? camera = null;

        private static void Main()
        {
            currentWnd = new Window();
            if (currentWnd == null) throw new ArgumentNullException("CurrentWND is null");

            var renderer = new Renderer(RenderRoles.ThreeDimensional);
            Pipeline.AddRenderClass(renderer);
            Pipeline.Initialize();

            camera = new Camera(width, height, Vector3.Zero);

            Time.Initialize();

            bool running = true;
            while (running)
            {
                if (!currentWnd.ProcessMessages())
                {
                    running = false;
                    break;
                }

                Pipeline.Draw();

                Time.UpdateTime();

                camera.Move();
                camera.Rotate();
            }

            currentWnd = null;
        }

        internal static Window GetWindow()
        {
            if (currentWnd == null) throw new ArgumentNullException("CurrentWND is null");
            else return currentWnd;
        }

        internal static Camera GetCamera()
        {
            if (camera == null) throw new ArgumentNullException("Camera is null");
            else return camera;
        }
    }
}