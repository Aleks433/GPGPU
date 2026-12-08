using UnityEngine;
using Core;

namespace Cpu
{
    // Normala n pointeaza de la a catre b.
    public static class CpuNarrowPhase
    {
        public static bool Contact(PhysicsBody a, PhysicsBody b, out Vector3 n, out float pen)
        {
            n = Vector3.up; pen = 0f;
            if (a.IsSphere && b.IsSphere) return SphereSphere(a, b, out n, out pen);
            if (a.IsSphere) return SphereBox(a, b, out n, out pen);
            if (b.IsSphere)
            {
                bool hit = SphereBox(b, a, out n, out pen);
                n = -n;
                return hit;
            }
            return BoxBox(a, b, out n, out pen);
        }

        // |c1-c2| < r1+r2
        static bool SphereSphere(PhysicsBody a, PhysicsBody b, out Vector3 n, out float pen)
        {
            Vector3 d = b.Pos - a.Pos;
            float r = a.Radius + b.Radius;
            float d2 = d.sqrMagnitude;
            n = Vector3.up; pen = 0f;
            if (d2 >= r * r) return false;
            float dist = Mathf.Sqrt(d2);
            n = dist > 1e-6f ? d / dist : Vector3.up;
            pen = r - dist;
            return true;
        }

        // Sfera vs AABB: cel mai apropiat punct al cutiei de centrul sferei (clamp). n: sfera -> cutie.
        static bool SphereBox(PhysicsBody s, PhysicsBody box, out Vector3 n, out float pen)
        {
            Vector3 local = s.Pos - box.Pos;
            Vector3 h = box.Half;
            Vector3 closest = new Vector3(
                Mathf.Clamp(local.x, -h.x, h.x),
                Mathf.Clamp(local.y, -h.y, h.y),
                Mathf.Clamp(local.z, -h.z, h.z));
            Vector3 diff = local - closest;
            float d2 = diff.sqrMagnitude;
            n = Vector3.up; pen = 0f;
            if (d2 > s.Radius * s.Radius) return false;

            if (d2 > 1e-8f)
            {
                float dist = Mathf.Sqrt(d2);
                n = -diff / dist;               // de la sfera spre cutie
                pen = s.Radius - dist;
            }
            else
            {   // centrul sferei e in interiorul cutiei: iesire pe axa cu penetrare minima
                float dx = h.x - Mathf.Abs(local.x);
                float dy = h.y - Mathf.Abs(local.y);
                float dz = h.z - Mathf.Abs(local.z);
                Vector3 outDir;
                float m;
                if (dx <= dy && dx <= dz) { m = dx; outDir = new Vector3(Mathf.Sign(local.x), 0, 0); }
                else if (dy <= dz)        { m = dy; outDir = new Vector3(0, Mathf.Sign(local.y), 0); }
                else                      { m = dz; outDir = new Vector3(0, 0, Mathf.Sign(local.z)); }
                n = -outDir;
                pen = s.Radius + m;
            }
            return true;
        }

        // AABB vs AABB: suprapunere pe toate 3 axele, normala = axa cu penetrarea minima.
        static bool BoxBox(PhysicsBody a, PhysicsBody b, out Vector3 n, out float pen)
        {
            Vector3 d = b.Pos - a.Pos;
            float ox = a.Half.x + b.Half.x - Mathf.Abs(d.x);
            float oy = a.Half.y + b.Half.y - Mathf.Abs(d.y);
            float oz = a.Half.z + b.Half.z - Mathf.Abs(d.z);
            n = Vector3.up; pen = 0f;
            if (ox <= 0f || oy <= 0f || oz <= 0f) return false;

            if (ox <= oy && ox <= oz) { pen = ox; n = new Vector3(d.x >= 0 ? 1 : -1, 0, 0); }
            else if (oy <= oz)        { pen = oy; n = new Vector3(0, d.y >= 0 ? 1 : -1, 0); }
            else                      { pen = oz; n = new Vector3(0, 0, d.z >= 0 ? 1 : -1); }
            return true;
        }
    }
}
