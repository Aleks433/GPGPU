using System.Diagnostics;
using Cpu;
using Gpu;
using Core;
using UnityEngine;

/// <summary>
/// Creeaza cutia, spawneaza obiecte si ruleaza fizica fie pe CPU (Prototip 1),
/// fie pe GPU printr-un Compute Shader (Prototip 2), afisand FPS + timp fizica.
/// Taste: Alpha1 = sfera, Alpha2 = cub, Alpha3 = cilindru (cate 10), R = impuls
/// aleator, C = sterge tot, F1 = ruleaza pe CPU, F2 = ruleaza pe GPU.
/// </summary>
public class PhysicsDemo : MonoBehaviour
{
    [Header("Cutia")]
    public Vector3 boxSize = new Vector3(14f, 10f, 14f);

    [Header("Parametri fizica")]
    public float restitution = 0.3f;
    public float friction = 0.4f;
    public float wallFriction = 0.5f;
    public float kickSpeed = 5f;

    [Header("Materiale (optional)")]
    public Material sphereMat, cubeMat, cylinderMat, wallMat;

    [Header("GPU - Compute Shaders")]
    public ComputeShader integrateShader;
    public ComputeShader collideShader;
    public ComputeShader wallsShader;
    public ComputeShader sleepShader;

    readonly PhysicsSettings settings = new PhysicsSettings();
    IBodySpawner spawner;
    IPhysicsSimulation cpuSim;
    IPhysicsSimulation gpuSim;
    IPhysicsSimulation active;
    const float FixedDt = 1f / 60f; // un pas fix pe cadru (ca sa se vada costul fizicii)

    Stopwatch sw = new Stopwatch();
    float physicsMs;       // medie mobila
    float fps;             // medie mobila

    void Start()
    {
        settings.BoxMin = new Vector3(-boxSize.x / 2f, 0f, -boxSize.z / 2f);
        settings.BoxMax = new Vector3(boxSize.x / 2f, boxSize.y, boxSize.z / 2f);
        settings.Restitution = restitution;
        settings.Friction = friction;
        settings.WallFriction = wallFriction;

        spawner = new BodySpawner(settings, sphereMat, cubeMat, cylinderMat);
        cpuSim = new CpuPhysicsSimulation(settings);
        gpuSim = new GpuPhysicsSimulation(settings, integrateShader, collideShader, wallsShader, sleepShader);
        active = cpuSim;

        BuildBoxVisuals();

        Camera cam = Camera.main;
        if (cam != null)
        {
            // camera priveste dinspre -Z (fata fara mesh e cea de la z = min)
            cam.transform.position = new Vector3(0f, boxSize.y * 0.55f, -boxSize.z * 1.3f);
            cam.transform.LookAt(new Vector3(0f, boxSize.y * 0.4f, 0f));
        }
    }

    void Update()
    {
        // setari live
        settings.Restitution = restitution;
        settings.Friction = friction;
        settings.WallFriction = wallFriction;

        HandleKeys();

        // --- fizica, cronometrata ---
        sw.Restart();
        active.Step(FixedDt);
        sw.Stop();
        float ms = (float)sw.Elapsed.TotalMilliseconds;
        physicsMs = Mathf.Lerp(physicsMs, ms, 0.05f);

        // --- sincronizare vizuala ---
        var bodies = active.Bodies;
        for (int i = 0; i < bodies.Count; i++)
        {
            PhysicsBody b = bodies[i];
            if (!b.Sleeping) b.Visual.position = b.Pos;
        }

        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 1e-5f), 0.05f);
    }

    void OnDestroy()
    {
        cpuSim?.Dispose();
        gpuSim?.Dispose();
    }

    // ------------------------------------------------------------------
    void HandleKeys()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SpawnMany(BodyType.Sphere, 10);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SpawnMany(BodyType.Cube, 10);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SpawnMany(BodyType.Cylinder, 10);
        if (Input.GetKeyDown(KeyCode.R)) active.Kick(kickSpeed);
        if (Input.GetKeyDown(KeyCode.C)) ClearAll();
        if (Input.GetKeyDown(KeyCode.F1)) SwitchTo(cpuSim);
        if (Input.GetKeyDown(KeyCode.F2)) SwitchTo(gpuSim);
    }

    void SwitchTo(IPhysicsSimulation sim)
    {
        if (active == sim) return;
        ClearAll();
        active = sim;
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 340, 560), GUI.skin.box);
        GUILayout.Label("Mod activ: " + active.Name);
        GUILayout.Label("FPS: " + fps.ToString("F1") + "   |   Fizica: " + physicsMs.ToString("F2") + " ms");
        GUILayout.Label("Obiecte: " + active.Bodies.Count + "  (adormite: " + active.SleepingCount + ")");

        GUILayout.Space(6);
        GUILayout.Label("Procesare fizica");
        if (GUILayout.Button("CPU [F1]")) SwitchTo(cpuSim);
        if (GUILayout.Button("GPU - Compute Shader [F2]")) SwitchTo(gpuSim);

        GUILayout.Space(6);
        GUILayout.Label("Mod 1 - generare manuala");
        if (GUILayout.Button("+10 Sfere   [1]")) SpawnMany(BodyType.Sphere, 10);
        if (GUILayout.Button("+10 Cuburi  [2]")) SpawnMany(BodyType.Cube, 10);
        if (GUILayout.Button("+10 Cilindri [3]")) SpawnMany(BodyType.Cylinder, 10);
        if (GUILayout.Button("Impuls aleator (trezeste scena) [R]")) active.Kick(kickSpeed);
        if (GUILayout.Button("Sterge tot [C]")) ClearAll();

        GUILayout.Space(6);
        GUILayout.Label("Mod 2 - predefinit (sfere / cuburi / cilindri)");
        if (GUILayout.Button("100 / 250 / 500"))   Preset(100, 250, 500);
        if (GUILayout.Button("250 / 500 / 1000"))  Preset(250, 500, 1000);
        if (GUILayout.Button("500 / 1000 / 2500")) Preset(500, 1000, 2500);
        GUILayout.EndArea();
    }

    // ------------------------------------------------------------------
    void Preset(int spheres, int cubes, int cylinders)
    {
        ClearAll();
        SpawnMany(BodyType.Sphere, spheres);
        SpawnMany(BodyType.Cube, cubes);
        SpawnMany(BodyType.Cylinder, cylinders);
    }

    void ClearAll()
    {
        foreach (var b in active.Bodies) if (b.Visual != null) Destroy(b.Visual.gameObject);
        cpuSim.Clear();
        gpuSim.Clear();
    }

    void SpawnMany(BodyType t, int count)
    {
        for (int i = 0; i < count; i++) active.AddBody(spawner.Spawn(t, transform));
    }

    // ------------------------------------------------------------------
    // Pereti vizuali: podea, spate, stanga, dreapta. Plafonul si fata din fata
    // (z = min) exista DOAR logic in fizica, nu au mesh.
    void BuildBoxVisuals()
    {
        float t = 0.2f;
        Vector3 s = boxSize;
        MakeWall(new Vector3(0, -t / 2f, 0), new Vector3(s.x + 2 * t, t, s.z + 2 * t));          // podea
        MakeWall(new Vector3(0, s.y / 2f, s.z / 2f + t / 2f), new Vector3(s.x + 2 * t, s.y, t)); // spate
        MakeWall(new Vector3(-s.x / 2f - t / 2f, s.y / 2f, 0), new Vector3(t, s.y, s.z));        // stanga
        MakeWall(new Vector3(s.x / 2f + t / 2f, s.y / 2f, 0), new Vector3(t, s.y, s.z));         // dreapta
    }

    void MakeWall(Vector3 pos, Vector3 scale)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(w.GetComponent<Collider>());
        w.transform.SetParent(transform, false);
        w.transform.position = pos;
        w.transform.localScale = scale;
        Renderer r = w.GetComponent<Renderer>();
        if (wallMat != null) r.sharedMaterial = wallMat;
        else r.material.color = new Color(0.75f, 0.75f, 0.8f);
    }
}
