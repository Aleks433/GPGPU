using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Core;

namespace Gpu
{
    /// <summary>
    /// (Re)dimensioneaza si elibereaza cele doua ComputeBuffer (ping-pong) folosite de simularea
    /// GPU, si face conversia intre PhysicsBody si struct-ul blittable trimis pe GPU.
    /// </summary>
    public class GpuComputeBufferManager : System.IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        struct BodyGpuData
        {
            public Vector3 Pos; public float Pad0;
            public Vector3 Vel; public float Pad1;
            public Vector3 Half; public float Radius;
            public float InvMass; public int Type; public int Sleeping; public int SleepTimer;
        }

        public static readonly int Stride = Marshal.SizeOf(typeof(BodyGpuData));

        ComputeBuffer bufferA;
        ComputeBuffer bufferB;
        BodyGpuData[] staging = new BodyGpuData[0];
        int capacity;

        /// <summary>Buffer-ul care contine starea curenta (de citit/dispatch "in-place").</summary>
        public ComputeBuffer Current => bufferA;

        /// <summary>Buffer-ul secundar, folosit ca destinatie de scriere la pasul de coliziune.</summary>
        public ComputeBuffer Other => bufferB;

        /// <summary>Interschimba Current <-> Other (folosit dupa pasul de coliziune).</summary>
        public void Swap()
        {
            var tmp = bufferA;
            bufferA = bufferB;
            bufferB = tmp;
        }

        public void EnsureCapacity(int count)
        {
            if (count <= capacity && bufferA != null) return;

            ReleaseBuffers();
            capacity = Mathf.Max(count, 1);
            bufferA = new ComputeBuffer(capacity, Stride);
            bufferB = new ComputeBuffer(capacity, Stride);
            staging = new BodyGpuData[capacity];
        }

        /// <summary>Incarca starea curenta a corpurilor in bufferul Current (GPU).</summary>
        public void Upload(List<PhysicsBody> bodies)
        {
            int n = bodies.Count;
            for (int i = 0; i < n; i++)
            {
                PhysicsBody b = bodies[i];
                staging[i] = new BodyGpuData
                {
                    Pos = b.Pos,
                    Vel = b.Vel,
                    Half = b.Half,
                    Radius = b.Radius,
                    InvMass = b.InvMass,
                    Type = b.IsSphere ? 0 : 1,
                    Sleeping = b.Sleeping ? 1 : 0,
                    SleepTimer = b.SleepTimer
                };
            }
            bufferA.SetData(staging, 0, 0, n);
        }

        /// <summary>Citeste starea din bufferul Current (GPU) inapoi in corpurile PhysicsBody.</summary>
        public void Download(List<PhysicsBody> bodies)
        {
            int n = bodies.Count;
            bufferA.GetData(staging, 0, 0, n);
            for (int i = 0; i < n; i++)
            {
                PhysicsBody b = bodies[i];
                BodyGpuData d = staging[i];
                b.Pos = d.Pos;
                b.Vel = d.Vel;
                b.Sleeping = d.Sleeping != 0;
                b.SleepTimer = d.SleepTimer;
            }
        }

        void ReleaseBuffers()
        {
            bufferA?.Release();
            bufferB?.Release();
            bufferA = null;
            bufferB = null;
        }

        public void Dispose() => ReleaseBuffers();
    }
}
