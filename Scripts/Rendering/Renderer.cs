using System.Runtime.InteropServices;
using System.Numerics;

using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

using MineCrap.Enums;
using MineCrap.Geometry;
using MineCrap.Rendering.Libararies;
using MineCrap.Rendering.Data;

namespace MineCrap.Rendering
{
    internal class Renderer(RenderRoles _role) : Pipeline.RenderClass(_role), IDisposable
    {
        private TopologyInfo topologyInfo = Topology.GetTopologyInfo();

        internal ID3D11SamplerState samplerState;
        internal ID3D11ShaderResourceView shaderResourceView;

        internal override void Initialize()
        {
            ResourceViewLibrary.CreateRenderTargetView(Pipeline.swapChain, out renderTargetView);

            Pipeline.context.RSSetViewport(viewport);

            BufferLibrary.CreateConstantBuffer<RenderStructs.ConstantBuffer>(Pipeline.device, out constantBuffer);

            BufferLibrary.CreateVertexBuffer(Pipeline.device, topologyInfo, out vertexBuffer);
            BufferLibrary.CreateIndexBuffer(Pipeline.device, topologyInfo, out indexBuffer);

            StateLibrary.CreateRasterizerState(Pipeline.device, out rasterizerState);
            StateLibrary.CreateSamplerState(Pipeline.device, out samplerState);

            ShaderLibrary.CreateVertexShader(Pipeline.device, ShaderLibrary.CreateShaderReference("Block", "VSMain"), out vertexShader);
            ShaderLibrary.CreatePixelShader(Pipeline.device, ShaderLibrary.CreateShaderReference("Block", "PSMain"), out pixelShader);

            var elements = new InputElementDescription[]
            {
                new InputElementDescription("Texcoord", 0, Format.R32G32_Float, 0),
                new InputElementDescription("Position", 0, Format.R32G32B32_Float, 0),
                new InputElementDescription("Color", 0, Format.R32G32B32A32_Float, 0),
            };
            inputLayout = Pipeline.device.CreateInputLayout(elements, ShaderLibrary.GetByteCode(ShaderLibrary.CreateShaderReference("Block", "VSMain"), ShaderTypes.Vertex));

            var block = new Block(new Vector3(0, 0, -5), Vector3.Zero, Vector3.One);
            block.texture = new Texture.AllSides();

            var texture = block.texture as Texture.AllSides;
            if (texture == null) return;
            texture.ChangeTexture("dirt.png");

            block.texture = texture;

            if (block.texture is Texture.AllSides allTexture)
            {
                shaderResourceView = ImageLoader.LoadImageToShaderResourceView(Pipeline.device, allTexture.texture);
            }
        }

        internal override void Draw()
        {
            Pipeline.context.OMSetRenderTargets(renderTargetView);
            Pipeline.context.ClearRenderTargetView(renderTargetView, new Color4(0f, 0.7f, 1f, 1f));

            foreach (var block in Block.blocks.ToList())
            {
                uint stride = (uint)Marshal.SizeOf<Topology.Vertex>();
                Pipeline.context.IASetVertexBuffer(0, vertexBuffer, stride, 0u);
                Pipeline.context.IASetIndexBuffer(indexBuffer, Format.R32_UInt, 0u);

                var constantBufferStruct = new RenderStructs.ConstantBuffer()
                {
                    worldMatrix = RenderStructs.GetWorldMatrixFromTransform(block.transform),
                    viewMatrix = Program.GetCamera().viewMatrix,
                    projectionMatrix = Program.GetCamera().projectionMatrix,
                };
                Pipeline.context.UpdateSubresource(in constantBufferStruct, constantBuffer);

                Pipeline.context.VSSetConstantBuffer(0, constantBuffer);

                Pipeline.context.IASetInputLayout(inputLayout);

                Pipeline.context.VSSetShader(vertexShader);
                Pipeline.context.PSSetShader(pixelShader);

                Pipeline.context.RSSetState(rasterizerState);

                Pipeline.context.PSSetShaderResource(0, shaderResourceView);
                Pipeline.context.PSSetSampler(0, samplerState);

                Pipeline.context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

                Pipeline.context.DrawIndexed((uint)topologyInfo.indices.Length, 0, 0);
            }
        }

        public void Dispose()
        {
            renderTargetView.Dispose();
        }
    }
}
