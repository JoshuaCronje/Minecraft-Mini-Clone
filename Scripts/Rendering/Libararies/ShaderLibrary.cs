using MineCrap.Enums;

using Vortice.D3DCompiler;
using Vortice.Direct3D11;
using static MineCrap.Rendering.Libararies.ShaderLibrary;

namespace MineCrap.Rendering.Libararies
{
    internal class ShaderLibrary
    {
        internal struct ShaderReference()
        {
            internal string fileName = "";
            internal string entryPoint = "";
        }

        internal static void CreateVertexShader(ID3D11Device device, ShaderReference shaderReference, out ID3D11VertexShader vertexShader)
        {
            vertexShader = device.CreateVertexShader(GetByteCode(shaderReference, ShaderTypes.Vertex));
        }
        internal static void CreatePixelShader(ID3D11Device device, ShaderReference shaderReference, out ID3D11PixelShader pixelShader)
        {
            pixelShader = device.CreatePixelShader(GetByteCode(shaderReference, ShaderTypes.Pixel));
        }
        internal static void CreateGeometryShader(ID3D11Device device, ShaderReference shaderReference, out ID3D11GeometryShader geometryShader)
        {
            geometryShader = device.CreateGeometryShader(GetByteCode(shaderReference, ShaderTypes.Geometry));
        }

        internal static ReadOnlySpan<byte> GetByteCode(ShaderReference shaderReference, ShaderTypes shaderType)
        {
            string source = GetSource(shaderReference.fileName);
            string target = GetTarget(shaderType);

            return Compiler.CompileFromFile(source, shaderReference.entryPoint, target).Span;
        }

        internal static ShaderReference CreateShaderReference(string fileName, string entryPoint) => new ShaderReference() { fileName = fileName, entryPoint = entryPoint };

        private static string GetSource(string fileName) => $"Shaders\\{fileName}.hlsl";
        private static string GetTarget(ShaderTypes shaderType)
        {
            switch(shaderType)
            {
                case ShaderTypes.Vertex:
                    {
                        return "vs_5_0";
                    }
                case ShaderTypes.Pixel:
                    {
                        return "ps_5_0";
                    }
                case ShaderTypes.Geometry:
                    {
                        return "gs_5_0";
                    }
                default: return "";
            }
        }
    }
}
