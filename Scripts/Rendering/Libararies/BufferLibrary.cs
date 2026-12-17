using System.Runtime.InteropServices;
using Vortice.Direct3D11;

namespace MineCrap.Rendering.Libararies
{
    internal class BufferLibrary
    {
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
