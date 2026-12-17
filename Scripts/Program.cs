using MineCrap.ApplicationWnd;
using MineCrap.Rendering;

namespace MineCrap
{
    internal class Program
    {
        internal static uint width = 800;
        internal static uint height = 600;

        private static Window? currentWnd = null;

        private static void Main()
        {
            var window = new Window();

            var renderer = new Renderer();
            Pipeline.AddRenderClass(renderer);

            Pipeline.Initialize();

            bool running = true;
            while (running)
            {
                if (!window.ProcessMessages())
                {
                    running = false;
                    break;
                }

                Pipeline.Draw();
            }

            window = null;
        }

        internal static Window GetWindow()
        {
            if (currentWnd == null) throw new ArgumentNullException("CurrentWND is null");
            else return currentWnd;
        }
    }
}