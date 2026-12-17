using MineCrap.Enums;

using MineCrap.Rendering.Libararies;
using System.Runtime.InteropServices;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace MineCrap.Rendering
{
    internal class Renderer(RenderRoles _role) : Pipeline.RenderClass(_role), IDisposable
    {
        internal ID3D11RenderTargetView renderTargetView;

        internal ID3D11InputLayout inputLayout;

        internal override void Initialize()
        {
            topologyInfo = Topology.GetTopologyInfo();

            using var backBuffer = Pipeline.swapChain.GetBuffer<ID3D11Texture2D>(0);
            renderTargetView = Pipeline.device.CreateRenderTargetView(backBuffer);

            Pipeline.context.RSSetViewport(viewport);

            BufferLibrary.CreateVertexBuffer(Pipeline.device, topologyInfo, out vertexBuffer);
            BufferLibrary.CreateIndexBuffer(Pipeline.device, topologyInfo, out indexBuffer);

            StateLibrary.CreateRasterizerState(Pipeline.device, out rasterizerState);

            ShaderLibrary.CreateVertexShader(Pipeline.device, ShaderLibrary.CreateShaderReference("Block", "VSMain"), out vertexShader);
            ShaderLibrary.CreatePixelShader(Pipeline.device, ShaderLibrary.CreateShaderReference("Block", "PSMain"), out pixelShader);

            var elements = new InputElementDescription[]
            {
                new InputElementDescription("Position", 0, Format.R32G32B32_Float, 0),
                new InputElementDescription("Color", 0, Format.R32G32B32A32_Float, 0),
            };
            inputLayout = Pipeline.device.CreateInputLayout(elements, ShaderLibrary.GetByteCode(ShaderLibrary.CreateShaderReference("Block", "VSMain"), ShaderTypes.Vertex));
        }

        internal override void Draw()
        {
            Pipeline.context.OMSetRenderTargets(renderTargetView);
            Pipeline.context.ClearRenderTargetView(renderTargetView, new Color4(0f, 0.7f, 1f, 1f));

            uint stride = (uint)Marshal.SizeOf<Topology.Vertex>();
            Pipeline.context.IASetVertexBuffer(0, vertexBuffer, stride, 0u);
            Pipeline.context.IASetIndexBuffer(indexBuffer, Format.R32_UInt, 0u);

            Pipeline.context.IASetInputLayout(inputLayout);

            Pipeline.context.VSSetShader(vertexShader);
            Pipeline.context.PSSetShader(pixelShader);

            Pipeline.context.RSSetState(rasterizerState);

            Pipeline.context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            Pipeline.context.DrawIndexed((uint)topologyInfo.indices.Length, 0, 0);
        }

        public void Dispose()
        {
            renderTargetView.Dispose();
        }
    }
}
