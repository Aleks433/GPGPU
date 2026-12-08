using UnityEngine;
using Core;
namespace Gpu
{
    /// <summary>
    /// (all-pairs, Jacobi). Citeste din buffers.Current, scrie in buffers.Other,
    /// apoi interschimba (Swap) astfel incat buffers.Current sa contina mereu
    /// rezultatul la finalul pasului.
    /// </summary>
    public class CollideStage
    {
        readonly ComputeShader shader;
        readonly int kernel;
        static readonly int IdBodiesIn = Shader.PropertyToID("_BodiesIn");
        static readonly int IdBodiesOut = Shader.PropertyToID("_BodiesOut");
        static readonly int IdCount = Shader.PropertyToID("_Count");
        static readonly int IdRestitution = Shader.PropertyToID("_Restitution");
        static readonly int IdFriction = Shader.PropertyToID("_Friction");

        public CollideStage(ComputeShader shader)
        {
            this.shader = shader;
            kernel = shader.FindKernel("CollideCS");
        }

        public void Dispatch(GpuComputeBufferManager buffers, int count, PhysicsSettings settings)
        {
            shader.SetBuffer(kernel, IdBodiesIn, buffers.Current);
            shader.SetBuffer(kernel, IdBodiesOut, buffers.Other);
            shader.SetInt(IdCount, count);
            shader.SetFloat(IdRestitution, settings.Restitution);
            shader.SetFloat(IdFriction, settings.Friction);

            int groups = Mathf.CeilToInt(count / 64f);
            if (groups > 0) shader.Dispatch(kernel, groups, 1, 1);

            buffers.Swap(); // rezultatul proaspat ajunge mereu in buffers.Current
        }
    }
}
