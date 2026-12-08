using UnityEngine;
using Core;

namespace Gpu
{
    /// <summary>
    /// Dispatch la pasul de integrare (gravitatie +
    /// damping + pozitie), pe bufferul curent.
    /// </summary>
    public class IntegrateStage
    {
        readonly ComputeShader shader;
        readonly int kernel;
        static readonly int IdBodies = Shader.PropertyToID("_Bodies");
        static readonly int IdDt = Shader.PropertyToID("_Dt");
        static readonly int IdGravity = Shader.PropertyToID("_Gravity");
        static readonly int IdDamping = Shader.PropertyToID("_Damping");
        static readonly int IdCount = Shader.PropertyToID("_Count");

        public IntegrateStage(ComputeShader shader)
        {
            this.shader = shader;
            kernel = shader.FindKernel("IntegrateCS");
        }

        public void Dispatch(GpuComputeBufferManager buffers, int count, float dt, PhysicsSettings settings)
        {
            shader.SetBuffer(kernel, IdBodies, buffers.Current);
            shader.SetFloat(IdDt, dt);
            shader.SetVector(IdGravity, settings.Gravity);
            shader.SetFloat(IdDamping, settings.Damping);
            shader.SetInt(IdCount, count);

            int groups = Mathf.CeilToInt(count / 64f);
            if (groups > 0) shader.Dispatch(kernel, groups, 1, 1);
        }
    }
}
