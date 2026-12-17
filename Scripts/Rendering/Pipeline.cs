using MineCrap.Enums;
using SharpGen.Runtime;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace MineCrap.Rendering
{
    internal class Pipeline : IDisposable
    {
        private static List<RenderClass> classes;
        private const int maxStages = 2;

        internal static ID3D11Device device;
        internal static ID3D11DeviceContext context;

        internal static IDXGISwapChain swapChain;

        internal static FeatureLevel? featureLevel;

        internal static void Initialize()
        {
            var swapChainDescription = new SwapChainDescription()
            {
                BufferCount = 2,
                BufferUsage = Usage.RenderTargetOutput,
                OutputWindow = Program.GetWindow().hWnd,
                Windowed = true,
                SwapEffect = SwapEffect.FlipDiscard
            };
            swapChainDescription.BufferDescription.Width = Program.width;
            swapChainDescription.BufferDescription.Height = Program.height;
            swapChainDescription.BufferDescription.Format = Format.R8G8B8A8_UNorm;
            swapChainDescription.SampleDescription.Count = 1;
            swapChainDescription.SampleDescription.Quality = 0;

            FeatureLevel[] featureLevels = { FeatureLevel.Level_11_0 };

            Result result = D3D11.D3D11CreateDeviceAndSwapChain
            (
                null, 
                DriverType.Hardware, 
                DeviceCreationFlags.Debug, 
                featureLevels, 
                swapChainDescription, 
                out swapChain, 
                out device, 
                out featureLevel, 
                out context
            );
            if (result.Failure) throw new Exception($"Error while creating DirectX variables; Result_Code: {result.Code}");

            foreach (var renderClass in classes) CallRenderClassFunction(renderClass.Initialize, renderClass);
        }

        internal static void Draw()
        {
            foreach (var renderClass in classes) CallRenderClassFunction(renderClass.Draw, renderClass);
        }

        internal static void AddRenderClass(RenderClass renderClass) => classes.Add(renderClass);

        internal static Viewport GetDefaultViewport() => new Viewport(0, 0, Program.width, Program.height);

        public void Dispose()
        {
            swapChain.Dispose();
            device.Dispose();
            context.Dispose();

            for (int c = 0; c < classes.Count; c++)
            {
                classes[c] = null;
            }
            classes.Clear();
        }

        private static void CallRenderClassFunction(Action function, RenderClass renderClass)
        {
            for (int stage = 0; stage < maxStages; stage++)
            {
                if (renderClass.hasBeenInitialized) continue;
                if (renderClass.GetRenderRole() == RenderRoles.Undefined) continue;

                bool correct3DStage = stage == 0 && renderClass.GetRenderRole() == RenderRoles.ThreeDimensional;
                bool correct2DStage = stage == 1 && renderClass.GetRenderRole() == RenderRoles.TwoDimensional;

                if (correct3DStage && !correct2DStage) function();
                else if (correct2DStage && !correct3DStage) function();
            }
        }

        internal abstract class RenderClass
        {
            private RenderRoles role = RenderRoles.Undefined;
            internal bool hasBeenInitialized = false;

            protected Viewport viewport = GetDefaultViewport();

            internal abstract void Initialize();
            internal abstract void Draw();

            internal protected void SetRenderRole(RenderRoles _role) => role = _role;
            internal protected RenderRoles GetRenderRole() => role;
        }
    }
}
