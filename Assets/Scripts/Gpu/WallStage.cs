using UnityEngine;
using Core;

namespace Gpu
{
    public class WallStage
    {
        readonly ComputeShader shader;
        readonly int kernel;
        static readonly int IdBodies = Shader.PropertyToID("_Bodies");
        static readonly int IdCount = Shader.PropertyToID("_Count");
        static readonly int IdBoxMin = Shader.PropertyToID("_BoxMin");
        static readonly int IdBoxMax = Shader.PropertyToID("_BoxMax");
        static readonly int IdRestitution = Shader.PropertyToID("_Restitution");
        static readonly int IdWallFriction = Shader.PropertyToID("_WallFriction");

        public WallStage(ComputeShader shader)
        {
            this.shader = shader;
            kernel = shader.FindKernel("WallsCS");
        }

        public void Dispatch(GpuComputeBufferManager buffers, int count, PhysicsSettings settings)
        {
            shader.SetBuffer(kernel, IdBodies, buffers.Current);
            shader.SetInt(IdCount, count);
            shader.SetVector(IdBoxMin, settings.BoxMin);
            shader.SetVector(IdBoxMax, settings.BoxMax);
            shader.SetFloat(IdRestitution, settings.Restitution);
            shader.SetFloat(IdWallFriction, settings.WallFriction);

            int groups = Mathf.CeilToInt(count / 64f);
            if (groups > 0) shader.Dispatch(kernel, groups, 1, 1);
        }
    }
}
