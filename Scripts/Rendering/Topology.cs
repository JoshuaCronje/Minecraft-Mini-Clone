using System.Numerics;

using Vortice.Mathematics;

namespace MineCrap.Rendering
{
    internal class Topology
    {
        internal struct Vertex()
        {
            internal Vector2 uv;
            internal Vector3 position;
            internal Vector4 color;
        }

        internal static TopologyInfo GetTopologyInfo() => new TopologyInfo() { vertices = GetVertices(), indices = GetIndices() };

        private static List<Vertex> GetVertices()
        {
            return new List<Vertex>()
            {
                new Vertex() { uv = new Vector2(0, 0), position = new Vector3(0, 0, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 0), position = new Vector3(1, 0, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(0, 1), position = new Vector3(0, 1, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 1), position = new Vector3(1, 1, 0), color = Vector4.One },

                new Vertex() { uv = new Vector2(0, 0), position = new Vector3(0, 0, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 0), position = new Vector3(0, 0, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(0, 1), position = new Vector3(0, 1, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 1), position = new Vector3(0, 1, 0), color = Vector4.One },

                new Vertex() { uv = new Vector2(0, 0), position = new Vector3(1, 0, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 0), position = new Vector3(1, 0, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(0, 1), position = new Vector3(1, 1, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 1), position = new Vector3(1, 1, 0), color = Vector4.One },

                new Vertex() { uv = new Vector2(0, 0), position = new Vector3(0, 0, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(0, 1), position = new Vector3(1, 0, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 0), position = new Vector3(0, 1, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 1), position = new Vector3(1, 1, 1), color = Vector4.One },

                new Vertex() { uv = new Vector2(0, 0), position = new Vector3(0, 1, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(0, 1), position = new Vector3(1, 1, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 0), position = new Vector3(0, 1, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 1), position = new Vector3(1, 1, 1), color = Vector4.One },

                new Vertex() { uv = new Vector2(0, 0), position = new Vector3(0, 0, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(0, 1), position = new Vector3(1, 0, 0), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 0), position = new Vector3(0, 0, 1), color = Vector4.One },
                new Vertex() { uv = new Vector2(1, 1), position = new Vector3(1, 0, 1), color = Vector4.One },
            };
        }
        private static uint[] GetIndices()
        {
            return
            [
                1, 2, 0,
                1, 3, 2,

                5, 6, 4,
                5, 7, 6,

                9, 8, 10,
                10, 11, 9,

                13, 12, 14,
                14, 15, 13,

                16, 17, 18,
                17, 19, 18,

                22, 21, 20,
                22, 23, 21
            ];
        }
    }

    internal struct TopologyInfo()
    {
        internal List<Topology.Vertex> vertices = new();
        internal uint[] indices = { };
    }
}
