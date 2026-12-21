using UnityEngine;

namespace SnowGlobe
{
    /// <summary>
    /// Keeps interior snowfall looping, capped for WebGL, and inside the glass.
    /// Attach to the snow particle system inside the globe.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class SnowfallController : MonoBehaviour
    {
        [SerializeField] int maxParticles = 420;
        [SerializeField] float emissionRate = 55f;
        [SerializeField] float swirlStrength = 0.045f;
        [SerializeField] float swirlSpread = 0.02f;
        [SerializeField] float fallSpeedMin = -0.18f;
        [SerializeField] float fallSpeedMax = -0.08f;
        [SerializeField] float globeRadius = 2.0f;
        [SerializeField] float containRadius = 1.82f;
        [SerializeField] float spawnRadius = 0.72f;

        ParticleSystem _particles;
        ParticleSystem.Particle[] _buffer;
        Transform _globe;

        void Awake()
        {
            _particles = GetComponent<ParticleSystem>();
            _globe = transform.parent;
            _buffer = new ParticleSystem.Particle[Mathf.Max(16, maxParticles)];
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
            main.gravityModifier = 0.028f;

            var emission = _particles.emission;
            emission.rateOverTime = emissionRate;

            var shape = _particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = spawnRadius;

            var collision = _particles.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.dampen = 1f;
            collision.bounce = 0f;
            collision.lifetimeLoss = 1f;
            collision.collidesWith = ~0;
            collision.quality = ParticleSystemCollisionQuality.High;
            collision.radiusScale = 0.4f;

            var renderer = _particles.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
                renderer.maxParticleSize = 0.016f;

            ApplySwirl(0f);
        }

        void LateUpdate()
        {
            if (!_particles.isPlaying)
                _particles.Play();

            ApplySwirl(Time.time * 0.35f);
            ContainParticles();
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

        void ContainParticles()
        {
            if (_globe == null)
                _globe = transform.parent;
            if (_globe == null)
                return;

            int count = _particles.particleCount;
            if (count <= 0)
                return;
            if (_buffer == null || _buffer.Length < count)
                _buffer = new ParticleSystem.Particle[Mathf.NextPowerOfTwo(count)];

            int alive = _particles.GetParticles(_buffer);
            Vector3 center = _globe.position;
            float maxRadius = Mathf.Min(containRadius, globeRadius * 0.91f);
            bool changed = false;

            for (int i = 0; i < alive; i++)
            {
                Vector3 world = transform.TransformPoint(_buffer[i].position);
                Vector3 offset = world - center;
                float dist = offset.magnitude;
                if (dist <= maxRadius)
                    continue;

                Vector3 clamped = center + offset * (maxRadius / Mathf.Max(dist, 0.0001f));
                _buffer[i].position = transform.InverseTransformPoint(clamped);

                Vector3 vel = transform.TransformDirection(_buffer[i].velocity);
                Vector3 outward = offset.normalized;
                float outwardSpeed = Vector3.Dot(vel, outward);
                if (outwardSpeed > 0f)
                    vel -= outward * outwardSpeed;
                _buffer[i].velocity = transform.InverseTransformDirection(vel);
                changed = true;
            }

            if (changed)
                _particles.SetParticles(_buffer, alive);
        }
    }
}
