using UnityEngine;
using System.Collections.Generic;
using Core;
using Random = UnityEngine.Random;

namespace Cpu
{
    /// <summary>
    /// Objects that settle down (their speed falls below a threshold) sleep (stop moving entirely)
    /// Sleeping objects are woken either by:
    /// - an external impulse (Kick)
    /// - a powerful impact (called from CpuCollisionResolver)
    /// </summary>
    public class CpuSleep
    {
        readonly PhysicsSettings settings;

        public CpuSleep(PhysicsSettings settings)
        {
            this.settings = settings;
        }

        public static void Wake(PhysicsBody b)
        {
            b.Sleeping = false;
            b.SleepTimer = 0;
        }

        public void UpdateSleep(List<PhysicsBody> bodies)
        {
            float thr = settings.SleepSpeed * settings.SleepSpeed;
            for (int i = 0; i < bodies.Count; i++)
            {
                PhysicsBody b = bodies[i];
                if (b.Sleeping) continue;
                if (b.Vel.sqrMagnitude < thr)
                {
                    if (++b.SleepTimer > settings.SleepFrames) { b.Sleeping = true; b.Vel = Vector3.zero; }
                }
                else b.SleepTimer = 0;
            }
        }

        public void Kick(List<PhysicsBody> bodies, float speed)
        {
            for (int i = 0; i < bodies.Count; i++)
            {
                PhysicsBody b = bodies[i];
                b.Sleeping = false;
                b.SleepTimer = 0;
                b.Vel += Random.onUnitSphere * speed + Vector3.up * speed * 0.5f;
            }
        }
    }
}
