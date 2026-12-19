namespace MineCrap.Components
{
    internal class Mathematics
    {
        internal static int SquareNumber(int number)
        {
            return number * number;
        }
        internal static float SquareNumber(float number)
        {
            return number * number;
        }

        internal static int CubeNumber(int number)
        {
            return number * number * number;
        }
        internal static float CubeNumber(float number)
        {
            return number * number * number;
        }

        internal static float DegreesToRadians(float degrees)
        {
            return degrees * (MathF.PI / 180);
        }
        internal static float RadiansToDegrees(float radians)
        {
            return radians * (180 / MathF.PI);
        }
    }
}
