using System.Numerics;

using Vortice.Mathematics;

namespace MineCrap.Rendering
{
    internal class Topology
    {
        internal struct Vertex()
        {
            internal Vector3 position;
            internal Color4 color;
        }

        internal static TopologyInfo GetTopologyInfo() => new TopologyInfo() { vertices = GetVertices(), indices = GetIndices() };

        private static List<Vertex> GetVertices()
        {
            return new List<Vertex>()
            {
                new Vertex() { position = new Vector3(0, 0, 0) },
                new Vertex() { position = new Vector3(1, 0, 0) },
                new Vertex() { position = new Vector3(0, 1, 0) },
                new Vertex() { position = new Vector3(1, 1, 0) },
            };
        }
        private static uint[] GetIndices()
        {
            return
            [
                2, 1, 0,
                1, 2, 3
            ];
        }
    }

    internal struct TopologyInfo()
    {
        internal List<Topology.Vertex> vertices = new();
        internal uint[] indices = { };
    }
}
