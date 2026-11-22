using UnityEngine;

public class GuideOrb : MonoBehaviour
{
    public ZNetView m_nview;
    private Light? m_light;
    private ParticleSystem[] m_particles = [];
    private float[] m_baseRates = [];
    private float m_baseIntensity;

    private Character? m_owner;
    private Vector3 m_target;
    private float m_locationRadius;
    private float m_maxOwnerDistance;
    private float m_speed;
    private float m_hover;
    private float m_age;
    private bool m_finished;   // done flying, just waiting for particles to die

    // Orbiting
    private bool m_orbiting;
    private float m_orbitDir = 1f;   // +1 / -1, chosen when the orb starts circling

    // Steering / avoidance
    private Vector3 m_heading;
    private float m_avoidSide = 1f;   // remembered side (+1 = right, -1 = left) to avoid flip-flopping
    private int m_obstacleMask;

    private const float FadeInTime = 0.5f;
    private const float FadeOutDistance = 5f;     // taper off over the last few meters before the owner limit

    private const float MinOrbitRadius = 3f;
    private const float OrbitEnterMargin = 4f;    // start circling this far outside the radius
    private const float OrbitCorrectionRange = 5f; // how quickly the orb pulls back onto the circle

    private const float ProbeRadius = 0.4f;       // thickness of the "collider" in front
    private const float ProbeDistance = 4f;       // how far ahead to look
    private const float TurnSpeed = 4f;           // radians/sec the heading can rotate
    private const float AngleStep = 30f;
    private const int MaxAngleSteps = 5;          // tries up to 150 degrees each side
    private const float GroundLookAhead = 2.5f;
    private const float RiseSpeed = 8f;       // max upward speed (m/s), fast enough to clear slopes
    private const float DescendSpeed = 3f;    // max downward speed (m/s), a gentle glide down
    private const float HeightSmoothing = 5f; // easing near the target height
    public void Awake()
    {
        m_nview = GetComponent<ZNetView>();
        m_light = GetComponentInChildren<Light>();
        if (m_light != null) m_baseIntensity = m_light.intensity;

        m_particles = GetComponentsInChildren<ParticleSystem>();
        m_baseRates = new float[m_particles.Length];
        for (int i = 0; i < m_particles.Length; i++)
        {
            m_baseRates[i] = m_particles[i].emission.rateOverTimeMultiplier;
        }

        // Terrain is excluded on purpose: ground is handled by height-following below
        m_obstacleMask = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "vehicle");

        SetLevel(0f); // start invisible
    }

    public void Setup(Character owner, Vector3 target, float locationRadius, float maxOwnerDistance, float speed, float hover)
    {
        m_owner = owner;
        m_target = target;
        m_locationRadius = Mathf.Max(locationRadius, MinOrbitRadius);
        m_maxOwnerDistance = maxOwnerDistance;
        m_speed = speed;
        m_hover = hover;

        Vector3 dir = target - transform.position;
        dir.y = 0f;
        m_heading = dir.sqrMagnitude > 0.001f ? dir.normalized : transform.forward;
    }

    private void SetLevel(float level)
    {
        if (m_light != null) m_light.intensity = m_baseIntensity * level;

        for (int i = 0; i < m_particles.Length; i++)
        {
            var em = m_particles[i].emission;
            em.rateOverTimeMultiplier = m_baseRates[i] * level;
        }
    }

    private void StopParticles()
    {
        foreach (var ps in m_particles)
            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private bool ParticlesAlive()
    {
        foreach (var ps in m_particles)
            if (ps.IsAlive(true)) return true;
        return false;
    }

    private bool IsClear(Vector3 origin, Vector3 dir)
    {
        return !Physics.SphereCast(origin, ProbeRadius, dir, out _, ProbeDistance,
            m_obstacleMask, QueryTriggerInteraction.Ignore);
    }

    /// Returns the direction to steer in: straight at the desired direction if clear,
    /// otherwise the nearest clear direction, fanning out to either side.
    private Vector3 GetSteerDirection(Vector3 pos, Vector3 desired)
    {
        if (IsClear(pos, desired)) return desired;

        for (int i = 1; i <= MaxAngleSteps; i++)
        {
            float angle = i * AngleStep;

            // Try the remembered side first, then the other
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? m_avoidSide : -m_avoidSide;
                Vector3 candidate = Quaternion.Euler(0f, angle * side, 0f) * desired;

                if (IsClear(pos, candidate))
                {
                    m_avoidSide = side;
                    return candidate;
                }
            }
        }

        // Boxed in: give up and fly straight through (the orb is only a visual guide)
        return desired;
    }

    /// Flat outward direction from the target to the orb.
    private Vector3 GetRadial(Vector3 offset, float dist)
    {
        return dist > 0.01f ? offset / dist : -m_heading;
    }

    /// Direction that follows the circle around the target, with a radial
    /// correction that pulls the orb back onto the circle if it drifts.
    private Vector3 GetOrbitDirection(Vector3 offset, float dist)
    {
        Vector3 radial = GetRadial(offset, dist);
        Vector3 tangent = Vector3.Cross(Vector3.up, radial) * m_orbitDir;

        float radialError = Mathf.Clamp((dist - m_locationRadius) / OrbitCorrectionRange, -1f, 1f);
        return (tangent - radial * radialError).normalized;
    }

    private void StartOrbiting(Vector3 offset, float dist)
    {
        m_orbiting = true;

        // Keep circling the way the orb was already leaning when it arrived
        Vector3 radial = GetRadial(offset, dist);
        float side = Vector3.Dot(Vector3.Cross(Vector3.up, radial), m_heading);
        m_orbitDir = side >= 0f ? 1f : -1f;
    }

    private void Update()
    {
        if (m_owner == null || m_owner.IsDead())
        {
            m_nview.Destroy();
            return;
        }

        // Finished: wait for the trail to dissipate, then clean up
        if (m_finished)
        {
            if (!ParticlesAlive()) m_nview.Destroy();
            return;
        }

        float dt = Time.deltaTime;
        m_age += dt;
        Vector3 pos = transform.position;

        // Flat offset from the target location to the orb
        Vector3 offset = pos - m_target;
        offset.y = 0f;
        float distToTarget = offset.magnitude;

        if (!m_orbiting && distToTarget <= m_locationRadius + OrbitEnterMargin)
            StartOrbiting(offset, distToTarget);

        Vector3 desired;
        if (m_orbiting)
        {
            desired = GetOrbitDirection(offset, distToTarget);
        }
        else
        {
            desired = -offset;
            if (desired.sqrMagnitude < 0.0001f) desired = m_heading;
            desired.Normalize();
        }

        // Pick an obstacle-free direction, then smoothly turn toward it
        Vector3 steer = GetSteerDirection(pos, desired);
        m_heading = Vector3.RotateTowards(m_heading, steer, TurnSpeed * dt, 0f).normalized;

        pos += m_heading * (m_speed * dt);

        // // Follow terrain, also sampling ahead so the orb rises before slopes and cliffs
        // var zs = ZoneSystem.instance;
        // float groundHere = zs.GetGroundHeight(pos);
        // float groundAhead = zs.GetGroundHeight(pos + m_heading * GroundLookAhead);
        // float floor = Mathf.Max(Mathf.Max(groundHere, groundAhead), zs.m_waterLevel);
        // pos.y = Mathf.Lerp(pos.y, floor + m_hover, 5f * dt);
        //
        // transform.position = pos;
        
        // Follow terrain, also sampling ahead so the orb rises before slopes and cliffs
        var zs = ZoneSystem.instance;
        float groundHere = zs.GetGroundHeight(pos);
        float groundAhead = zs.GetGroundHeight(pos + m_heading * GroundLookAhead);
        float floor = Mathf.Max(Mathf.Max(groundHere, groundAhead), zs.m_waterLevel);
        float targetY = floor + m_hover;

// Ease toward the target height, but cap the vertical speed so a high spawn
// glides down instead of snapping. Rising is allowed to be faster than
// descending so the orb never clips into a hillside.
        float diff = targetY - pos.y;
        float step = Mathf.Clamp(diff * HeightSmoothing * dt, -DescendSpeed * dt, RiseSpeed * dt);
        pos.y += step;

        transform.position = pos;

        // Despawn only when the owner has fallen too far behind
        Vector3 toOwner = m_owner.transform.position - pos;
        toOwner.y = 0f;
        float ownerDist = toOwner.magnitude;

        if (ownerDist >= m_maxOwnerDistance)
        {
            Finish();
            return;
        }

        // Fade in at the start, taper off as the owner falls behind
        float fadeIn = Mathf.Clamp01(m_age / FadeInTime);
        float fadeOut = Mathf.Clamp01((m_maxOwnerDistance - ownerDist) / FadeOutDistance);
        SetLevel(Mathf.Min(fadeIn, fadeOut));
    }

    private void Finish()
    {
        m_finished = true;
        SetLevel(0f);
        StopParticles();
    }
}