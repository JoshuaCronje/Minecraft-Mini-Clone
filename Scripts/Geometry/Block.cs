using MineCrap.Rendering.Data;
using System.Numerics;

namespace MineCrap.Geometry
{
    public class Block
    {
        internal static List<Block> blocks = new();

        public RenderStructs.Transform transform;
        internal Texture texture;

        public Block(Vector3 position, Vector3 rotation, Vector3 scale)
        {
            transform = new RenderStructs.Transform()
            {
                position = position,
                rotation = rotation,
                scale = scale
            };

            blocks.Add(this);
        }
    }
}
