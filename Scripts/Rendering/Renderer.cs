using System.Drawing;

using MineCrap.Enums;

using Vortice.Direct3D11;
using Vortice.Mathematics;

namespace MineCrap.Rendering
{
    internal class Renderer : Pipeline.RenderClass, IDisposable
    {
        internal ID3D11RenderTargetView renderTargetView;

        internal Viewport viewport;

        internal override void Initialize()
        {
            SetRenderRole(RenderRoles.ThreeDimensional);

            using var backBuffer = Pipeline.swapChain.GetBuffer<ID3D11Texture2D>(0);
            renderTargetView = Pipeline.device.CreateRenderTargetView(backBuffer);

            viewport = 
        }

        internal override void Draw()
        {

        }

        public void Dispose()
        {
            renderTargetView.Dispose();
        }
    }
}
