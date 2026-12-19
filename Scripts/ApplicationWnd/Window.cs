using System.Numerics;
using System.Runtime.InteropServices;

using MineCrap.Rendering;
using MineCrap.Win32Natives;

namespace MineCrap.ApplicationWnd
{
    internal class Window
    {
        private readonly IntPtr nullPtr = IntPtr.Zero;

        internal nint hInstance;
        internal nint hWnd;

        internal nint windowDelegate = Marshal.GetFunctionPointerForDelegate<WndProcDelegate>(WndProc);

        private const string CLASS_NAME = "MineCrapWindowClass";

        private static int previousMouseX = 0;
        private static int previousMouseY = 0;

        private static Vector2 mouseDelta = Vector2.Zero;
        private static Vector2 mousePosition = Vector2.Zero;

        private Natives.WNDCLASSEX wndClass;

        internal Window()
        {
            hInstance = Natives.GetModuleHandle(null);

            wndClass.cbSize = (uint)Marshal.SizeOf<Natives.WNDCLASSEX>();
            wndClass.lpszClassName = CLASS_NAME;
            wndClass.hInstance = hInstance;
            wndClass.hCursor = Natives.LoadImage(nullPtr, "Assets/mine_crap.cur", Natives.IMAGE_CURSOR, 32, 32, Natives.LR_LOADFROMFILE);
            wndClass.hIcon = Natives.LoadImage(nullPtr, "Assets/mine_crap.ico", Natives.IMAGE_ICON, 32, 32, Natives.LR_LOADFROMFILE);
            wndClass.hIconSm = Natives.LoadImage(nullPtr, "Assets/mine_crap.ico", Natives.IMAGE_ICON, 16, 16, Natives.LR_LOADFROMFILE);
            wndClass.lpfnWndProc = windowDelegate;

            Natives.RegisterClassEx(ref wndClass);

            var rect = new Natives.RECT()
            {
                Left = 250,
                Top = 250,
            };
            rect.Right = rect.Left + (int)Program.width;
            rect.Bottom = rect.Top + (int)Program.height;

            Natives.AdjustWindowRect(ref rect, Natives.WS_OVERLAPPEDWINDOW, false);

            hWnd = Natives.CreateWindowEx(0, CLASS_NAME, "MineCrap", Natives.WS_OVERLAPPEDWINDOW, rect.Left * 2, rect.Bottom / 2, rect.Right - rect.Left, rect.Bottom - rect.Top, nullPtr, nullPtr, hInstance, nullPtr);

            Natives.ShowWindow(hWnd, 1);
        }
        ~Window() => Natives.UnregisterClass(CLASS_NAME, hInstance);

        internal delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        private static IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch(msg)
            {
                case 0x0010: // WM_CLOSE
                    {
                        Natives.DestroyWindow(hWnd);
                        return 0;
                    }
                case 0x0002: // WM_DESTROY
                    {
                        Natives.PostQuitMessage(0);
                        return 0;
                    }
                case 0x0005: // WM_RESIZE
                    {
                        if (wParam.ToInt64() == 1) return 0;

                        Natives.GetClientRect(hWnd, out var rect);

                        uint newWidth = (uint)(rect.Right - rect.Left);
                        uint newHeight = (uint)(rect.Bottom - rect.Top);
                        if (newWidth <= 0 || newHeight <= 0) return 0;

                        Pipeline.Resize(newWidth, newHeight);
                        return 0;
                    }
                case 0x0200: // WM_MOUSEMOVE
                    {
                        int x = (short)lParam.ToInt64();
                        int y = (short)(lParam.ToInt64() >> 16);

                        mouseDelta = new Vector2(previousMouseX - (float)x, previousMouseY - (float)y);
                        mousePosition = new Vector2(x, y);

                        previousMouseX = x;
                        previousMouseY = y;

                        return 0;
                    }
            }

            return Natives.DefWindowProc(hWnd, msg, wParam, lParam);
        }

        internal Vector2 GetMouseDelta()
        {
            var returningResult = mouseDelta;
            mouseDelta = Vector2.Zero;

            return returningResult;
        }
        internal Vector2 GetMousePosition() => mousePosition;

        internal bool ProcessMessages()
        {
            var msg = new Natives.MSG();

            while (Natives.PeekMessage(out msg, nullPtr, 0u, 0u, 0x0001))
            {
                if (msg.message == 0x12) return false; // WM_QUIT

                Natives.TranslateMessage(ref msg);
                Natives.DispatchMessage(ref msg);
            }

            return true;
        }
    }
}
