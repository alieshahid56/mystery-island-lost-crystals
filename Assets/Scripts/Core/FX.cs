using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Small particle-effect helpers (no external particle assets needed).</summary>
    public static class FX
    {
        static Gradient fadeGradient;

        static Gradient FadeGradient
        {
            get
            {
                if (fadeGradient == null)
                {
                    fadeGradient = new Gradient();
                    fadeGradient.SetKeys(
                        new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                        new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
                }
                return fadeGradient;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { fadeGradient = null; }

        public static ParticleSystem Emitter(Transform parent, Vector3 localPos, Color color, float size, float life, float speed,
            float rate, float radius, float gravity = 0f, int max = 300)
        {
            GameObject go = new GameObject("FX");
            go.SetActive(false);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = true; main.playOnAwake = true;
            main.startLifetime = life; main.startSpeed = speed;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = color; main.gravityModifier = gravity; main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule em = ps.emission; em.rateOverTime = rate;
            ParticleSystem.ShapeModule sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = radius;
            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime; col.enabled = true; col.color = FadeGradient;
            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Mats.Particle(ProcTex.SoftCircle());
            go.SetActive(true);
            return ps;
        }

        public static void Burst(Vector3 pos, Color color, int count = 24, float speed = 4f, float size = 0.3f, float life = 0.9f, float gravity = 0.6f)
        {
            GameObject go = new GameObject("Burst");
            go.SetActive(false);
            go.transform.position = pos;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = false; main.playOnAwake = true; main.duration = 0.5f;
            main.startLifetime = life; main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = color; main.gravityModifier = gravity; main.maxParticles = count + 10;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule em = ps.emission; em.rateOverTime = 0f;
            em.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)count) });
            ParticleSystem.ShapeModule sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.2f;
            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime; col.enabled = true; col.color = FadeGradient;
            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Mats.Particle(ProcTex.SoftCircle());
            go.SetActive(true);
            Object.Destroy(go, life + 1.5f);
        }

        public static ParticleSystem Sparkles(Transform parent, Vector3 localPos, Color c, float radius = 0.6f)
        {
            return Emitter(parent, localPos, c, 0.12f, 1.4f, 0.25f, 7f, radius, -0.05f, 40);
        }

        public static ParticleSystem Flame(Transform parent, Vector3 localPos, float scale = 1f)
        {
            return Emitter(parent, localPos, new Color(1f, 0.55f, 0.15f, 0.9f), 0.38f * scale, 0.75f, 0.7f, 22f, 0.08f * scale, -0.35f, 60);
        }

        public static ParticleSystem Dust(Transform parent, Vector3 localPos, Color c, float radius, float rate = 6f)
        {
            return Emitter(parent, localPos, c, 0.1f, 6f, 0.15f, rate, radius, 0f, 120);
        }
    }
}
