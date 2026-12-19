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

        ParticleSystem _particles;
        ParticleSystem.VelocityOverLifetimeModule _velocity;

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

            _velocity = _particles.velocityOverLifetime;
            _velocity.enabled = true;
            _velocity.space = ParticleSystemSimulationSpace.Local;
        }

        void LateUpdate()
        {
            if (!_particles.isPlaying)
                _particles.Play();

            float t = Time.time * 0.35f;
            _velocity.x = new ParticleSystem.MinMaxCurve(Mathf.Sin(t) * swirlStrength);
            _velocity.z = new ParticleSystem.MinMaxCurve(Mathf.Cos(t * 0.85f) * swirlStrength);
        }
    }
}
