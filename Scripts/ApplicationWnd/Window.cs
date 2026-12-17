using System.Runtime.InteropServices;

using MineCrap.Win32Natives;

namespace MineCrap.ApplicationWnd
{
    internal class Window
    {
        private readonly IntPtr nullPtr = IntPtr.Zero;

        internal nint hInstance;
        internal nint hWnd;

        private const string CLASS_NAME = "MineCrapWindowClass";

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
            wndClass.lpfnWndProc = Marshal.GetFunctionPointerForDelegate<WndProcDelegate>(WndProc);

            Natives.RegisterClassEx(ref wndClass);

            var rect = new Natives.RECT()
            {
                Left = 250,
                Top = 250,
            };
            rect.Right = rect.Left + (int)Program.width;
            rect.Bottom = rect.Bottom + (int)Program.height;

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
            }

            return Natives.DefWindowProc(hWnd, msg, wParam, lParam);
        }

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
