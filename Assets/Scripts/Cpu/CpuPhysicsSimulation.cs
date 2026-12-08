using UnityEngine;
using System.Collections.Generic;
using Core;

namespace Cpu
{
    /// <summary>
    /// Motor de fizica pe CPU (Prototip 1).
    /// integrare (gravitatie) -> grid spatial (broad phase) -> perechi candidate -> narrow phase +
    /// collision response -> pereti cutie -> sleeping.
    /// </summary>
    public class CpuPhysicsSimulation : IPhysicsSimulation
    {
        public string Name { get { return "CPU"; } }

        public List<PhysicsBody> Bodies { get; } = new List<PhysicsBody>();

        public int SleepingCount
        {
            get { int c = 0; for (int i = 0; i < Bodies.Count; i++) if (Bodies[i].Sleeping) c++; return c; }
        }

        readonly PhysicsSettings settings;
        readonly CpuBroadPhase grid = new CpuBroadPhase();
        readonly CpuCollisionResolver resolver;
        readonly CpuWallCollider walls;
        readonly CpuSleep sleep;

        public CpuPhysicsSimulation(PhysicsSettings settings)
        {
            this.settings = settings;
            resolver = new CpuCollisionResolver(settings);
            walls = new CpuWallCollider(settings);
            sleep = new CpuSleep(settings);
        }

        public void AddBody(PhysicsBody body) => Bodies.Add(body);

        public void Clear() => Bodies.Clear();

        public void Step(float dt)
        {
            // 1. Integrare Euler semi-implicit: v += g*dt ; p += v*dt
            for (int i = 0; i < Bodies.Count; i++)
            {
                PhysicsBody b = Bodies[i];
                if (b.Sleeping) continue;
                b.Vel += settings.Gravity * dt;
                b.Vel *= settings.Damping;
                b.Pos += b.Vel * dt;
            }

            // 2. Broad phase
            grid.Build(Bodies, settings.BoxMin, settings.BoxMax);

            // 3. Coliziuni + pereti (de mai multe ori pentru stabilitate)
            for (int it = 0; it < settings.Iterations; it++)
            {
                grid.ForEachPair(Bodies, (i, j) => resolver.ResolvePair(Bodies[i], Bodies[j]));
                for (int i = 0; i < Bodies.Count; i++)
                    if (!Bodies[i].Sleeping) walls.Apply(Bodies[i]);
            }

            // 4. Sleeping
            sleep.UpdateSleep(Bodies);
        }

        public void Kick(float speed) => sleep.Kick(Bodies, speed);

        public void Dispose() { /* CPU nu detine resurse native de eliberat */ }
    }
}
