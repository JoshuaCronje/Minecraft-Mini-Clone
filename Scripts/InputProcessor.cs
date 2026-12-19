using MineCrap.Enums;
using System.Numerics;
using System.Runtime.InteropServices;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace MineCrap
{
    public class InputProcessor
    {
        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        public static bool GetLeftClick()
        {
            if (GetAsyncKeyState(0x0001) != 0) return true;

            return false;
        }
        public static bool GetRightClick()
        {
            if (GetAsyncKeyState(0x0002) != 0) return true;

            return false;
        }
        public static bool GetMiddleClick()
        {
            if (GetAsyncKeyState(0x0010) != 0) return true;

            return false;
        }

        public static bool GetKeyDown(Keybinds keyCode)
        {
            if (GetAsyncKeyState((int)keyCode) != 0) return true;

            return false;
        }
        public static bool GetKeyUp(Keybinds keyCode)
        {
            if (GetAsyncKeyState((int)keyCode) == 0) return true;

            return false;
        }

        internal static Vector3 GetDirectionFromMovementKeyCodes(float pitch, float yaw)
        {
            Vector3 forward = new Vector3(-MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), -MathF.Cos(yaw) * MathF.Cos(pitch));
            Vector3 right = new Vector3(MathF.Cos(yaw), 0, -MathF.Sin(yaw));
            Vector3 up = new Vector3(0, 1, 0);

            Vector3 direction = Vector3.Zero;
            if (GetKeyDown(Keybinds.W)) direction += forward;
            if (GetKeyDown(Keybinds.S)) direction += -forward;
            if (GetKeyDown(Keybinds.A)) direction += -right;
            if (GetKeyDown(Keybinds.D)) direction += right;
            if (GetKeyDown(Keybinds.Space)) direction += up;
            if (GetKeyDown(Keybinds.Shift)) direction += -up;

            if (direction.LengthSquared() > 0) direction = Vector3.Normalize(direction);
            else direction = Vector3.Zero;

            return direction;
        }
    }
}
