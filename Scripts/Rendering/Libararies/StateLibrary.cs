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
    }
}
