using System;
using System.Collections.Generic;
using System.Text;
using Vortice.Direct3D11;

namespace MineCrap.Rendering.Libararies
{
    internal class StateLibrary
    {
        internal static void CreateRasterizerState(ID3D11Device device, out ID3D11RasterizerState rasterizerState)
        {
            var description = new RasterizerDescription()
            {
                FillMode = FillMode.Solid,
                CullMode = CullMode.Back
            };

            rasterizerState = device.CreateRasterizerState(description);
        }

        internal static void CreateSamplerState(ID3D11Device device, out ID3D11SamplerState samplerState)
        {
            var description = new SamplerDescription()
            {
                Filter = Filter.MinMagMipPoint,
                AddressU = TextureAddressMode.Clamp,
                AddressV = TextureAddressMode.Clamp,
                AddressW = TextureAddressMode.Clamp,
                ComparisonFunc = ComparisonFunction.Never,
                MinLOD = 0f,
                MaxLOD = float.MaxValue,
                MipLODBias = 0,
                MaxAnisotropy = 1
            };

            samplerState = device.CreateSamplerState(description);
        }
    }
}
