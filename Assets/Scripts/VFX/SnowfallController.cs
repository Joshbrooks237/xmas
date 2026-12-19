using UnityEngine;

namespace SnowGlobe
{
    /// <summary>
    /// Keeps interior snowfall looping and capped for WebGL.
    /// Attach to the snow particle system inside the globe.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class SnowfallController : MonoBehaviour
    {
        [SerializeField] int maxParticles = 420;
        [SerializeField] float emissionRate = 55f;
        [SerializeField] float swirlStrength = 0.18f;
        [SerializeField] float swirlSpread = 0.05f;
        [SerializeField] float fallSpeedMin = -0.22f;
        [SerializeField] float fallSpeedMax = -0.10f;

        ParticleSystem _particles;

        void Awake()
        {
            _particles = GetComponent<ParticleSystem>();
            ApplyBudget();
        }

        void ApplyBudget()
        {
            var main = _particles.main;
            main.maxParticles = maxParticles;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = _particles.emission;
            emission.rateOverTime = emissionRate;

            ApplySwirl(0f);
        }

        void LateUpdate()
        {
            if (!_particles.isPlaying)
                _particles.Play();

            ApplySwirl(Time.time * 0.35f);
        }

        void ApplySwirl(float t)
        {
            // Always take the module from this ParticleSystem. A cached copy can
            // lose its native owner and throw on assignment.
            var velocity = _particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;

            // Velocity over Lifetime X/Y/Z must share one MinMaxCurve mode.
            // The scene authors Y as TwoConstants, so swirl stays TwoConstants too.
            float swirlX = Mathf.Sin(t) * swirlStrength;
            float swirlZ = Mathf.Cos(t * 0.85f) * swirlStrength;
            velocity.x = new ParticleSystem.MinMaxCurve(swirlX - swirlSpread, swirlX + swirlSpread);
            velocity.y = new ParticleSystem.MinMaxCurve(fallSpeedMin, fallSpeedMax);
            velocity.z = new ParticleSystem.MinMaxCurve(swirlZ - swirlSpread, swirlZ + swirlSpread);
        }
    }
}
