using System.Collections.Generic;
using UnityEngine;
using Core;
using Random = UnityEngine.Random;

namespace Gpu
{
    /// <summary>
    /// Motor de fizica pe GPU (Prototip 2), orchestrator SOLID simetric cu
    /// CpuPhysicsSimulation: integrare -> coliziuni (all-pairs, paralel) -> pereti
    /// cutie -> sleeping, toate executate ca Compute Shader kernels pe GPU.
    /// Fiecare etapa e o clasa separata (IntegrateStage / CollideStage / WallStage /
    /// SleepStage), aceasta clasa doar le coordoneaza + gestioneaza upload/download
    /// al datelor prin GpuComputeBufferManager (SRP). Cele 4 ComputeShader sunt
    /// primite din exterior (referinte serializate in Inspector pe PhysicsDemo),
    /// nu incarcate prin Resources.Load.
    /// </summary>
    public class GpuPhysicsSimulation : IPhysicsSimulation
    {
        public string Name { get { return "GPU (Compute Shader)"; } }

        public List<PhysicsBody> Bodies { get; } = new List<PhysicsBody>();

        public int SleepingCount
        {
            get { int c = 0; for (int i = 0; i < Bodies.Count; i++) if (Bodies[i].Sleeping) c++; return c; }
        }

        readonly PhysicsSettings settings;
        readonly GpuComputeBufferManager buffers = new GpuComputeBufferManager();
        readonly IntegrateStage integrate;
        readonly CollideStage collide;
        readonly WallStage walls;
        readonly SleepStage sleep;

        public GpuPhysicsSimulation(PhysicsSettings settings, ComputeShader integrateShader,
            ComputeShader collideShader, ComputeShader wallsShader, ComputeShader sleepShader)
        {
            this.settings = settings;
            integrate = new IntegrateStage(integrateShader);
            collide = new CollideStage(collideShader);
            walls = new WallStage(wallsShader);
            sleep = new SleepStage(sleepShader);
        }

        public void AddBody(PhysicsBody body) => Bodies.Add(body);

        public void Clear() => Bodies.Clear();

        public void Step(float dt)
        {
            int n = Bodies.Count;
            if (n == 0) return;

            buffers.EnsureCapacity(n);
            buffers.Upload(Bodies);

            // 1. Integrare (gravitatie + damping + pozitie)
            integrate.Dispatch(buffers, n, dt, settings);

            // 2. Coliziuni + pereti
            for (int it = 0; it < settings.Iterations; it++)
            {
                collide.Dispatch(buffers, n, settings); // citeste Current, scrie Other, apoi Swap
                walls.Dispatch(buffers, n, settings);   // in-place pe noul Current
            }

            // 3. Sleeping
            sleep.Dispatch(buffers, n, settings);

            buffers.Download(Bodies);
        }

        public void Kick(float speed)
        {
            // La urmatorul Step() starea e reincarcata pe GPU.
            for (int i = 0; i < Bodies.Count; i++)
            {
                PhysicsBody b = Bodies[i];
                b.Sleeping = false;
                b.SleepTimer = 0;
                b.Vel += Random.onUnitSphere * speed + Vector3.up * speed * 0.5f;
            }
        }

        public void Dispose() => buffers.Dispose();
    }
}
