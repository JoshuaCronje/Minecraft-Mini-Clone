using Vortice.Direct3D11;
using Vortice.DXGI;

namespace MineCrap.Rendering.Libararies
{
    internal class ResourceViewLibrary
    {
        internal static void CreateRenderTargetView(IDXGISwapChain swapChain, out ID3D11RenderTargetView renderTargetView)
        {
            using var backBuffer = Pipeline.swapChain.GetBuffer<ID3D11Texture2D>(0);
            renderTargetView = Pipeline.device.CreateRenderTargetView(backBuffer);
        }
    }
}
