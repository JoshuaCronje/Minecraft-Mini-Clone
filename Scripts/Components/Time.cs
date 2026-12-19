using System.Diagnostics;

namespace MineCrap.Components
{
    public class Time
    {
        private static Stopwatch stopwatch = new();

        public static float deltaTime = 0;
        public static float currentTime = 0;
        public static float lastFrameTime = 0;

        internal static void Initialize()
        {
            stopwatch.Start();

            currentTime = (float)stopwatch.Elapsed.TotalSeconds;
            deltaTime = 0f;
            lastFrameTime = currentTime;
        }

        internal static void UpdateTime()
        {
            currentTime = (float)stopwatch.Elapsed.TotalSeconds;
            deltaTime = currentTime - lastFrameTime;
            lastFrameTime = currentTime;
        }
    }
}
