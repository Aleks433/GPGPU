using UnityEngine;
using Core;
namespace Cpu
{
    /// <summary>
    /// Coliziune CPU cu peretii cutiei (AABB static, masa infinita).
    /// </summary>
    public class CpuWallCollider
    {
        readonly PhysicsSettings settings;

        public CpuWallCollider(PhysicsSettings settings)
        {
            this.settings = settings;
        }

        public void Apply(PhysicsBody b)
        {
            for (int ax = 0; ax < 3; ax++)
            {
                float lo = settings.BoxMin[ax] + b.Half[ax];
                float hi = settings.BoxMax[ax] - b.Half[ax];
                if (b.Pos[ax] < lo)      { b.Pos[ax] = lo; WallHit(b, ax, 1f); }
                else if (b.Pos[ax] > hi) { b.Pos[ax] = hi; WallHit(b, ax, -1f); }
            }
        }

        // s = +1/-1: sensul normalei peretelui (spre interiorul cutiei)
        void WallHit(PhysicsBody b, int ax, float s)
        {
            float vn = b.Vel[ax] * s;
            if (vn >= 0f) return;

            float e = (-vn < PhysicsSettings.RestitutionThreshold) ? 0f : settings.Restitution;
            float dvn = -(1f + e) * vn;       // variatia vitezei normale
            b.Vel[ax] = s * (-e * vn);

            // frecare cu peretele: reduce viteza tangentiala cu cel mult mu * dvn
            Vector3 vt = b.Vel; vt[ax] = 0f;
            float m = vt.magnitude;
            if (m > 1e-5f)
            {
                float dv = Mathf.Min(m, settings.WallFriction * dvn);
                b.Vel -= vt / m * dv;
            }
        }
    }
}
