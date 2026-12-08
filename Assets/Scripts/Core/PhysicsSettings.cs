using UnityEngine;

namespace Core
{
    /// <summary>
    /// Parametri de simulare partajati de ambele implementari (CPU si GPU), astfel
    /// incat comportamentul observabil sa fie identic indiferent de backend-ul activ.
    /// Constantele (WakeSpeed, RestitutionThreshold, etc.) nu sunt configurabile din
    /// Inspector dar sunt centralizate aici ca sa nu existe doua copii divergente
    /// (una pe CPU, una pe GPU).
    /// </summary>
    public class PhysicsSettings
    {
        public Vector3 Gravity = new Vector3(0f, -9.81f, 0f);
        public float Restitution = 0.3f;     // elasticitatea ciocnirilor
        public float Friction = 0.4f;        // coeficient frecare Coulomb intre obiecte
        public float WallFriction = 0.5f;    // frecare cu peretii
        public float Damping = 0.9995f;      // amortizare usoara a vitezei
        public int Iterations = 2;           // iteratii de rezolvare pe pas
        public float SleepSpeed = 0.12f;     // sub aceasta viteza obiectul poate "adormi"
        public int SleepFrames = 45;         // dupa cate cadre linistite adoarme

        public const float WakeSpeed = 1.0f;             // viteza de impact care trezeste un obiect adormit
        public const float RestitutionThreshold = 0.5f;  // sub aceasta viteza de impact: fara "bounce"
        public const float Slop = 0.005f;                // toleranta de penetrare
        public const float CorrectionPercent = 0.8f;
        public const float MaxCorrection = 0.2f;         // limita corectie pozitie / iteratie

        // Cutia (toti cei 6 pereti sunt logici; vizual lipseste fata dinspre camera)
        public Vector3 BoxMin, BoxMax;
    }
}
