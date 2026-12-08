using UnityEngine;
using Random = UnityEngine.Random;

namespace Core
{
    public class BodySpawner : IBodySpawner
    {
        readonly PhysicsSettings settings;
        readonly Material sphereMat, cubeMat, cylinderMat;

        public BodySpawner(PhysicsSettings settings, Material sphereMat, Material cubeMat, Material cylinderMat)
        {
            this.settings = settings;
            this.sphereMat = sphereMat;
            this.cubeMat = cubeMat;
            this.cylinderMat = cylinderMat;
        }

        public PhysicsBody Spawn(BodyType t, Transform parent)
        {
            PhysicsBody b = new PhysicsBody { Type = t };
            PrimitiveType prim;
            Vector3 scale;
            float volume;
            Material mat;

            float r = Random.Range(0.25f, 0.5f);
            switch (t)
            {
                case BodyType.Sphere:
                    b.Radius = r;
                    b.Half = new Vector3(r, r, r);
                    prim = PrimitiveType.Sphere;
                    scale = Vector3.one * (2f * r);
                    volume = 4f / 3f * Mathf.PI * r * r * r;
                    mat = sphereMat;
                    break;
                case BodyType.Cube:
                    b.Half = new Vector3(r, r, r);
                    prim = PrimitiveType.Cube;
                    scale = Vector3.one * (2f * r);
                    volume = 8f * r * r * r;
                    mat = cubeMat;
                    break;
                default: // Cylinder: aproximat cu AABB (bounding volume)
                    float hh = Random.Range(0.3f, 0.7f);
                    b.Half = new Vector3(r, hh, r);
                    prim = PrimitiveType.Cylinder;           // Unity: inaltime 2, raza 0.5
                    scale = new Vector3(2f * r, hh, 2f * r);
                    volume = Mathf.PI * r * r * 2f * hh;
                    mat = cylinderMat;
                    break;
            }
            b.InvMass = 1f / volume; // densitate = 1

            b.Pos = new Vector3(
                Random.Range(settings.BoxMin.x + b.Half.x, settings.BoxMax.x - b.Half.x),
                Random.Range(settings.BoxMin.y + b.Half.y, settings.BoxMax.y - b.Half.y),
                Random.Range(settings.BoxMin.z + b.Half.z, settings.BoxMax.z - b.Half.z));
            b.Vel = Random.onUnitSphere * Random.Range(1f, 6f);

            GameObject go = GameObject.CreatePrimitive(prim);
            Object.Destroy(go.GetComponent<Collider>());      // NU folosim fizica Unity
            go.transform.SetParent(parent, false);
            go.transform.localScale = scale;
            go.transform.position = b.Pos;
            Renderer rend = go.GetComponent<Renderer>();
            if (mat != null) rend.sharedMaterial = mat;
            else rend.material.color = Color.HSVToRGB(Random.value, 0.6f, 0.95f);
            b.Visual = go.transform;

            return b;
        }
    }

}
