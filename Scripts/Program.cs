using MineCrap.ApplicationWnd;
using MineCrap.Enums;
using MineCrap.Rendering;
using MineCrap.Rendering.Libararies;

namespace MineCrap
{
    internal class Program
    {
        internal static uint width = 800;
        internal static uint height = 600;

        internal static bool vsync = false;

        private static Window? currentWnd = null;

        private static void Main()
        {
            currentWnd = new Window();
            if (currentWnd == null) throw new ArgumentNullException("CurrentWND is null");

            var renderer = new Renderer(RenderRoles.ThreeDimensional);
            Pipeline.AddRenderClass(renderer);

            Pipeline.Initialize();

            bool running = true;
            while (running)
            {
                if (!currentWnd.ProcessMessages())
                {
                    running = false;
                    break;
                }

                Pipeline.Draw();
            }

            currentWnd = null;
        }

        internal static Window GetWindow()
        {
            if (currentWnd == null) throw new ArgumentNullException("CurrentWND is null");
            else return currentWnd;
        }
    }
}