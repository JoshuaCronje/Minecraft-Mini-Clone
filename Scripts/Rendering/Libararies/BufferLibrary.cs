using System.Runtime.InteropServices;

using Vortice.Direct3D11;

using MineCrap.Components;

namespace MineCrap.Rendering.Libararies
{
    internal class BufferLibrary
    {
        internal static void CreateConstantBuffer<T>(ID3D11Device device, out ID3D11Buffer constantBuffer)
        {
            var description = new BufferDescription()
            {
                Usage = ResourceUsage.Default,
                ByteWidth = (uint)(ByteSizer.SizeTo16((uint)Marshal.SizeOf<T>())),
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = 0
            };

            constantBuffer = device.CreateBuffer(in description);
        }

        internal static void CreateVertexBuffer(ID3D11Device device, TopologyInfo topologyInfo, out ID3D11Buffer vertexBuffer)
        {
            GCHandle gcHandle = GCHandle.Alloc(topologyInfo.vertices.ToArray(), GCHandleType.Pinned);

            try
            {
                int count = topologyInfo.vertices.Count > 0 ? topologyInfo.vertices.Count : 1;

                var description = new BufferDescription()
                {
                    Usage = ResourceUsage.Immutable,
                    ByteWidth = (uint)(Marshal.SizeOf<Topology.Vertex>() * count),
                    BindFlags = BindFlags.VertexBuffer,
                    CPUAccessFlags = CpuAccessFlags.None,
                    MiscFlags = 0
                };

                SubresourceData subresourceData = new()
                {
                    DataPointer = gcHandle.AddrOfPinnedObject(),
                    RowPitch = 0,
                    SlicePitch = 0
                };

                vertexBuffer = device.CreateBuffer(in description, subresourceData);
            }
            finally
            {
                gcHandle.Free();
            }
        }

        internal static void CreateIndexBuffer(ID3D11Device device, TopologyInfo topologyInfo, out ID3D11Buffer? indexBuffer)
        {
            GCHandle gcHandle = GCHandle.Alloc(topologyInfo.indices, GCHandleType.Pinned);

            try
            {
                int count = topologyInfo.indices.Length;
                if (count == 0)
                {
                    indexBuffer = null;
                    return;
                }

                var description = new BufferDescription()
                {
                    Usage = ResourceUsage.Immutable,
                    ByteWidth = (uint)(Marshal.SizeOf<uint>() * count),
                    BindFlags = BindFlags.IndexBuffer,
                    CPUAccessFlags = CpuAccessFlags.None,
                    MiscFlags = 0
                };

                SubresourceData subresourceData = new()
                {
                    DataPointer = gcHandle.AddrOfPinnedObject(),
                    RowPitch = 0,
                    SlicePitch = 0
                };

                indexBuffer = device.CreateBuffer(in description, subresourceData);
            }
            finally
            {
                gcHandle.Free();
            }
        }
    }
}
