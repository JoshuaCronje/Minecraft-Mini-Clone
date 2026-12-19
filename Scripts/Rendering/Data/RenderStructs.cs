using System.Numerics;

namespace MineCrap.Rendering.Data
{
    public class RenderStructs
    {
        internal struct ConstantBuffer()
        {
            public Matrix4x4 worldMatrix;
            public Matrix4x4 viewMatrix;
            public Matrix4x4 projectionMatrix;
        }

        public struct Transform()
        {
            public Vector3 position;
            public Vector3 scale;
            public Vector3 rotation;
        }

        internal static Matrix4x4 GetWorldMatrixFromTransform(Transform transform)
        {
            return Matrix4x4.CreateScale(transform.scale) *
                Matrix4x4.CreateRotationX(transform.rotation.X) *
                Matrix4x4.CreateRotationY(transform.rotation.Y) *
                Matrix4x4.CreateRotationZ(transform.rotation.Z) *
                Matrix4x4.CreateTranslation(transform.position);
        }
    }
}
