using SharpGen.Runtime;

using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

using MineCrap.Enums;
using MineCrap.Rendering.Libararies;

namespace MineCrap.Rendering
{
    internal class Pipeline : IDisposable
    {
        private static List<RenderClass> classes = new();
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

            CallRenderClassInit();
        }

        internal static void Draw()
        {
            CallRenderClassDraw();

            swapChain.Present(Program.vsync ? 1u : 0u);
        }

        internal static void Resize(uint newWidth, uint newHeight)
        {
            if (swapChain == null) return;

            Program.width = newWidth;
            Program.height = newHeight;

            CallRenderClassResize();

            swapChain.ResizeBuffers(0, newWidth, newHeight);

            CallRenderClassPostResize();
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
                classes[c] = null!;
            }
            classes.Clear();
        }

        private static void CallRenderClassInit()
        {
            foreach (var renderClass in classes) renderClass.Initialize();
        }
        private static void CallRenderClassResize()
        {
            foreach (var renderClass in classes) renderClass.Resize();
        }
        private static void CallRenderClassPostResize()
        {
            foreach (var renderClass in classes) renderClass.UpdatePostResize();
        }
        private static void CallRenderClassDraw()
        {
            for (int stage = 0; stage < maxStages; stage++)
            {
                foreach (var renderClass in classes)
                {
                    bool correct3DStage = stage == 0 && renderClass.GetRenderRole() == RenderRoles.ThreeDimensional;
                    bool correct2DStage = stage == 1 && renderClass.GetRenderRole() == RenderRoles.TwoDimensional;

                    if (correct3DStage && !correct2DStage) renderClass.Draw();
                    else if (correct2DStage && !correct3DStage) renderClass.Draw();
                }
            }
        }

        internal abstract class RenderClass
        {
            protected RenderClass(RenderRoles _role)
            {
                role = _role;
            }

            private RenderRoles role = RenderRoles.Undefined;

            protected Viewport viewport = GetDefaultViewport();

            protected ID3D11VertexShader vertexShader;
            protected ID3D11PixelShader pixelShader;

            protected ID3D11Buffer constantBuffer;
            protected ID3D11Buffer vertexBuffer;
            protected ID3D11Buffer? indexBuffer;

            protected ID3D11RenderTargetView renderTargetView;

            protected ID3D11InputLayout inputLayout;

            protected ID3D11RasterizerState rasterizerState;

            internal abstract void Initialize();
            internal abstract void Draw();

            internal virtual void Resize()
            {
                context.OMSetRenderTargets((ID3D11RenderTargetView?)null!);
                renderTargetView.Dispose();
            }
            internal virtual void UpdatePostResize()
            {
                ResourceViewLibrary.CreateRenderTargetView(Pipeline.swapChain, out renderTargetView);

                viewport = new Viewport(0, 0, Program.width, Program.height);
                context.RSSetViewport(viewport);
            }

            internal protected RenderRoles GetRenderRole() => role;
        }
    }
}
