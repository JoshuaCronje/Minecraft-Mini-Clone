using System.Numerics;

using MineCrap.Enums;

namespace MineCrap.Components
{
    public class Camera
    {
        public Vector3 position = Vector3.Zero;

        public float pitch = 0f;
        public float yaw = 0f;

        public float speed = 5f;

        public float sensitivity = 0.03f;

        public float fov = Mathematics.DegreesToRadians(90f);

        internal float nearPlaneDistance = 0.1f;
        internal float farPlaneDistance = 1000f;

        internal uint clientWidth = 0;
        internal uint clientHeight = 0;

        internal Matrix4x4 viewMatrix;
        internal Matrix4x4 projectionMatrix;

        public Camera(uint width, uint height, Vector3 position)
        {
            clientWidth = width;
            clientHeight = height;

            this.position = position;

            UpdateViewMatrix();

            float aspectRatio = width / (float)height;
            projectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(fov, aspectRatio, nearPlaneDistance, farPlaneDistance);
        }

        internal void UpdateViewMatrix() => viewMatrix = Matrix4x4.CreateTranslation(-position) * Matrix4x4.Transpose(Matrix4x4.CreateFromYawPitchRoll(yaw, pitch, 0));

        internal void Rotate()
        {
            if (!InputProcessor.GetLeftClick()) return;

            Vector2 delta = Program.GetWindow().GetMouseDelta();

            yaw += delta.X * sensitivity;
            pitch += delta.Y * sensitivity;

            UpdateViewMatrix();
        }

        internal void Move()
        {
            Vector3 direction = InputProcessor.GetDirectionFromMovementKeyCodes(pitch, yaw);
            position += direction * speed * Time.deltaTime;

            UpdateViewMatrix();
        }
    }
}
