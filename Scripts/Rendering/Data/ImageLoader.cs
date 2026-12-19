using StbImageSharp;

using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Direct3D;
using System.Runtime.InteropServices;

namespace MineCrap.Rendering.Data
{
    internal class ImageLoader
    {
        internal static ID3D11ShaderResourceView LoadImageToShaderResourceView(ID3D11Device device, string filePath)
        {
            byte[] buffer = File.ReadAllBytes(filePath);
            ImageResult image = ImageResult.FromMemory(buffer, ColorComponents.RedGreenBlueAlpha);

            var textureDescription = new Texture2DDescription()
            {
                Width = (uint)image.Width,
                Height = (uint)image.Height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.R8G8B8A8_UNorm,
                Usage = ResourceUsage.Immutable,
                BindFlags = BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };
            textureDescription.SampleDescription.Count = 1;
            textureDescription.SampleDescription.Quality = 0;

            GCHandle handle = GCHandle.Alloc(image.Data, GCHandleType.Pinned);

            try
            {
                var subresourceData = new SubresourceData()
                {
                    DataPointer = handle.AddrOfPinnedObject(),
                    RowPitch = (uint)image.Width * 4,
                    SlicePitch = 0
                };

                ID3D11Texture2D texture = device.CreateTexture2D(in textureDescription, subresourceData);
                Texture2DShaderResourceView textureSRV = new()
                {
                    MipLevels = 1,
                    MostDetailedMip = 0
                };

                var srvDescription = new ShaderResourceViewDescription()
                {
                    Format = Format.R8G8B8A8_UNorm,
                    ViewDimension = ShaderResourceViewDimension.Texture2D,
                    Texture2D = textureSRV
                };

                return device.CreateShaderResourceView(texture, srvDescription);
            }
            finally
            {
                handle.Free();
            }
        }
    }
}
