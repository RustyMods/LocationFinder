using System;
using LocationFinder;
using UnityEngine;
using UnityEngine.Events;

public class GuideOrb : MonoBehaviour
{
    public ZNetView m_nview;
    public GameObject m_bird;

    public UnityAction? m_onDestroyed;

    private Character? m_owner;
    private Vector3 m_target;
    private float m_locationRadius;
    private float m_maxOwnerDistance;
    private float m_speed;
    private float m_hover;

    private bool m_orbiting;
    private float m_orbitDir = 1f;

    private Vector3 m_heading;
    private float m_avoidSide = 1f;
    private int m_obstacleMask;
    
    private float m_minOrbitRadius = 3f;
    private float m_orbitEnterMargin = 4f;   
    private float m_orbitCorrectionRange = 5f; 
    private float m_probeRadius = 0.4f;      
    private float m_probeDistance = 4f;       
    private float m_turnSpeed = 4f;          
    private float m_angleStep = 30f;
    private int m_maxAngleSteps = 5;         
    private float m_groundLookAhead = 2.5f;
    private float m_riseSpeed = 8f;      
    private float m_descendSpeed = 3f;    
    private float m_heightSmoothing = 5f;
    
    private float m_maxTilt = 35f;        
    private float m_tiltPerTurnRate = 2f; 
    private float m_tiltSmoothing = 2f;  

    private float m_roll;
    public void Awake()
    {
        m_nview = GetComponent<ZNetView>();
        m_obstacleMask = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "vehicle");
        m_bird = transform.Find("Orb Parent/Crow").gameObject;
        m_bird.SetActive(Configs.DisplayBird);
    }

    public void OnDestroy()
    {
        m_onDestroyed?.Invoke();
    }

    public void Setup(Character owner, LocationData location, float maxOwnerDistance, float speed, float hover)
    {
        m_owner = owner;
        m_target = location.position;
        m_locationRadius = Mathf.Max(location.exteriorRadius, m_minOrbitRadius);
        m_maxOwnerDistance = maxOwnerDistance;
        m_speed = speed;
        m_hover = hover;

        Vector3 dir = location.position - transform.position;
        dir.y = 0f;
        m_heading = dir.sqrMagnitude > 0.001f ? dir.normalized : transform.forward;
    }

    private bool IsClear(Vector3 origin, Vector3 dir)
    {
        return !Physics.SphereCast(
            origin, 
            m_probeRadius, 
            dir, 
            out _, 
            m_probeDistance,
            m_obstacleMask, 
            QueryTriggerInteraction.Ignore);
    }
    
    private Vector3 GetSteerDirection(Vector3 pos, Vector3 desired)
    {
        if (IsClear(pos, desired)) return desired;

        for (int i = 1; i <= m_maxAngleSteps; i++)
        {
            float angle = i * m_angleStep;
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
        return desired;
    }

    private Vector3 GetRadial(Vector3 offset, float dist)
    {
        return dist > 0.01f ? offset / dist : -m_heading;
    }
    
    private Vector3 GetOrbitDirection(Vector3 offset, float dist)
    {
        Vector3 radial = GetRadial(offset, dist);
        Vector3 tangent = Vector3.Cross(Vector3.up, radial) * m_orbitDir;
        float radialError = Mathf.Clamp((dist - m_locationRadius) / m_orbitCorrectionRange, -1f, 1f);
        return (tangent - radial * radialError).normalized;
    }

    private void StartOrbiting(Vector3 offset, float dist)
    {
        m_orbiting = true;
        Vector3 radial = GetRadial(offset, dist);
        float side = Vector3.Dot(Vector3.Cross(Vector3.up, radial), m_heading);
        m_orbitDir = side >= 0f ? 1f : -1f;
    }

    private void Update()
    {
        if (!m_nview.IsOwner()) return;
        
        if (m_owner == null || m_owner.IsDead())
        {
            m_onDestroyed?.Invoke();
            m_nview.Destroy();
            return;
        }

        float dt = Time.deltaTime;
        Vector3 pos = transform.position;

        Vector3 offset = pos - m_target;
        offset.y = 0f;
        float distToTarget = Vector3.Distance(pos, m_target);

        if (!m_orbiting && distToTarget <= m_locationRadius + m_orbitEnterMargin)
        {
            StartOrbiting(offset, distToTarget);
        }

        Vector3 targetPos;
        if (m_orbiting)
        {
            targetPos = GetOrbitDirection(offset, distToTarget);
        }
        else
        {
            targetPos = -offset;
            if (targetPos.sqrMagnitude < 0.0001f)
            {
                targetPos = m_heading;
            }
            targetPos.Normalize();
        }

        Vector3 dir = GetSteerDirection(pos, targetPos);
        Vector3 prevHeading = m_heading;
        m_heading = Vector3.RotateTowards(m_heading, dir, m_turnSpeed * dt, 0f).normalized;
        pos += m_heading * (m_speed * dt);
        float groundHere = ZoneSystem.instance.GetGroundHeight(pos);
        float groundAhead = ZoneSystem.instance.GetGroundHeight(pos + m_heading * m_groundLookAhead);
        float floor = Mathf.Max(Mathf.Max(groundHere, groundAhead), ZoneSystem.instance.m_waterLevel);
        float targetY = floor + m_hover;
        float diff = targetY - pos.y;
        float step = Mathf.Clamp(diff * m_heightSmoothing * dt, -m_descendSpeed * dt, m_riseSpeed * dt);
        pos.y += step;

        transform.position = pos;
        
        float turnRate = dt > 0f ? Vector3.SignedAngle(prevHeading, m_heading, Vector3.up) / dt : 0f;
        float targetRoll = Mathf.Clamp(-turnRate * m_tiltPerTurnRate, -m_maxTilt, m_maxTilt);
        m_roll = Mathf.Lerp(m_roll, targetRoll, m_tiltSmoothing * dt);
        
        Quaternion targetRot = Quaternion.LookRotation(m_heading, Vector3.up) * Quaternion.Euler(0f, 0f, m_roll);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, m_turnSpeed * dt);
        
        var distanceFromOwner = Vector3.Distance(m_owner.transform.position, pos);
        if (distanceFromOwner >= m_maxOwnerDistance)
        {
            m_onDestroyed?.Invoke();
            m_nview.Destroy();
        }
    }
}