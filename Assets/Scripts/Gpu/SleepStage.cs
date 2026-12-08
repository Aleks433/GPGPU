using UnityEngine;
using Core;

namespace Gpu
{
    /// <summary> Dispatch la actualizarea starii sleeping, in-place. /// </summary>
    public class SleepStage
    {
        readonly ComputeShader shader;
        readonly int kernel;
        static readonly int IdBodies = Shader.PropertyToID("_Bodies");
        static readonly int IdCount = Shader.PropertyToID("_Count");
        static readonly int IdSleepSpeed = Shader.PropertyToID("_SleepSpeed");
        static readonly int IdSleepFrames = Shader.PropertyToID("_SleepFrames");

        public SleepStage(ComputeShader shader)
        {
            this.shader = shader;
            kernel = shader.FindKernel("SleepCS");
        }

        public void Dispatch(GpuComputeBufferManager buffers, int count, PhysicsSettings settings)
        {
            shader.SetBuffer(kernel, IdBodies, buffers.Current);
            shader.SetInt(IdCount, count);
            shader.SetFloat(IdSleepSpeed, settings.SleepSpeed);
            shader.SetInt(IdSleepFrames, settings.SleepFrames);

            int groups = Mathf.CeilToInt(count / 64f);
            if (groups > 0) shader.Dispatch(kernel, groups, 1, 1);
        }
    }
}
