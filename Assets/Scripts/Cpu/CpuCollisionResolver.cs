using UnityEngine;
using Core;

namespace Cpu
{
    /// <summary>
    /// Collision response CPU: impuls normal + frecare Coulomb pentru o pereche de
    /// corpuri in contact. Responsabilitate unica: raspunsul fizic la o coliziune
    /// deja detectata de CpuNarrowPhase; nu stie nimic despre grid sau pereti.
    /// </summary>
    public class CpuCollisionResolver
    {
        readonly PhysicsSettings settings;

        public CpuCollisionResolver(PhysicsSettings settings)
        {
            this.settings = settings;
        }

        public void ResolvePair(PhysicsBody a, PhysicsBody b)
        {
            if (a.Sleeping && b.Sleeping) return;

            if (!CpuNarrowPhase.Contact(a, b, out Vector3 n, out float pen)) return;

            Resolve(a, b, n, pen);
        }

        void Resolve(PhysicsBody a, PhysicsBody b, Vector3 n, float pen)
        {
            // trezire daca impactul e puternic
            Vector3 rv = b.Vel - a.Vel;
            float vn = Vector3.Dot(rv, n);
            if (-vn > PhysicsSettings.WakeSpeed) { CpuSleep.Wake(a); CpuSleep.Wake(b); }

            // un corp adormit se comporta ca obiect cu masa infinita
            float ima = a.Sleeping ? 0f : a.InvMass;
            float imb = b.Sleeping ? 0f : b.InvMass;
            float sum = ima + imb;
            if (sum <= 0f) return;

            // corectie de pozitie (elimina penetrarea)
            float corr = Mathf.Min(Mathf.Max(pen - PhysicsSettings.Slop, 0f) / sum * PhysicsSettings.CorrectionPercent, PhysicsSettings.MaxCorrection);
            a.Pos -= n * (corr * ima);
            b.Pos += n * (corr * imb);

            if (vn > 0f) return; // se departeaza deja

            // impuls normal: j = -(1+e) * vn / (1/m1 + 1/m2)
            float e = (-vn < PhysicsSettings.RestitutionThreshold) ? 0f : settings.Restitution;
            float j = -(1f + e) * vn / sum;
            Vector3 impulse = j * n;
            a.Vel -= impulse * ima;
            b.Vel += impulse * imb;

            // frecare Coulomb: |jt| <= mu * j
            rv = b.Vel - a.Vel;
            Vector3 vt = rv - Vector3.Dot(rv, n) * n;
            float vtm = vt.magnitude;
            if (vtm > 1e-5f)
            {
                Vector3 t = vt / vtm;
                float jt = -vtm / sum;
                float maxF = settings.Friction * j;
                jt = Mathf.Clamp(jt, -maxF, maxF);
                a.Vel -= t * (jt * ima);
                b.Vel += t * (jt * imb);
            }
        }
    }
}
