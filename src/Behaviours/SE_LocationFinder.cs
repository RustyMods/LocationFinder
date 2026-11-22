using LocationFinder;
using UnityEngine;

public class SE_LocationFinder : StatusEffect
{
    public string m_targetLocationName = "";
    public string m_spriteId = "";

    [Header("Orb")]
    public float m_locationRadius = 20f;        // orb circles the location at this radius
    public float m_orbMaxOwnerDistance = 50f;   // orb despawns when the owner is farther than this
    public float m_orbSpeed = 4.5f;             // keep near walking/jogging speed
    public float m_orbHoverHeight = 1.5f;       // above ground
    public float m_respawnDelay = 1.5f;         // pause between orbs
    public float m_locationRefreshInterval = 2f;

    private static GameObject? _orbPrefab;
    public static GameObject OrbPrefab =>
        _orbPrefab ??= ItemManager.PrefabManager
            .RegisterAssetBundle("location_finder_bundle")
            .LoadAsset<GameObject>("LocationFairy");

    private GameObject? m_orbInstance;
    private bool m_hadOrb;
    private float m_respawnTimer;
    private float m_refreshTimer;
    private bool m_hasTarget;
    private Vector3 m_targetPos;

    public override void Setup(Character character)
    {
        base.Setup(character);
        // if (!string.IsNullOrEmpty(m_spriteId))
        // {
        //     if (SpriteManager.TryGetSprite(m_spriteId, out var icon))
        //     {
        //         m_icon = icon;
        //     }
        // }
    }

    public override void UpdateStatusEffect(float dt)
    {
        base.UpdateStatusEffect(dt);
        if (m_character == null || string.IsNullOrEmpty(m_targetLocationName)) return;

        RefreshTarget(dt);

        if (!m_hasTarget)
        {
            DespawnOrb();
            return;
        }

        // Orb destroyed itself (owner fell behind) -> start respawn cooldown
        if (m_orbInstance == null)
        {
            if (m_hadOrb)
            {
                m_hadOrb = false;
                m_respawnTimer = m_respawnDelay;
            }

            m_respawnTimer -= dt;
            if (m_respawnTimer <= 0f) SpawnOrb();
        }
    }

    private void RefreshTarget(float dt)
    {
        m_refreshTimer -= dt;
        if (m_refreshTimer > 0f) return;
        m_refreshTimer = m_locationRefreshInterval;

        if (LocationTools.TryGetNearestLocation(
                m_character.transform.position,
                m_targetLocationName,
                out LocationData info))
        {
            m_hasTarget = true;
            m_targetPos = info.position;
        }
        else
        {
            m_hasTarget = false;
        }
    }

    private void SpawnOrb()
    {
        GameObject? prefab = OrbPrefab;
        if (prefab == null) return;

        Vector3 dir = m_targetPos - m_character.transform.position;
        dir.y = 0f;
        dir = dir.sqrMagnitude > 0.001f ? dir.normalized : m_character.transform.forward;

        Vector3 spawnPos = m_character.GetCenterPoint() + dir * 0.75f;
        m_orbInstance = Instantiate(prefab, spawnPos, Quaternion.identity);

        var guide = m_orbInstance.GetComponent<GuideOrb>() ?? m_orbInstance.AddComponent<GuideOrb>();
        guide.Setup(m_character, m_targetPos, m_locationRadius, m_orbMaxOwnerDistance, m_orbSpeed, m_orbHoverHeight);

        m_hadOrb = true;
    }

    private void DespawnOrb()
    {
        if (m_orbInstance != null) m_orbInstance.GetComponent<ZNetView>().Destroy();
        m_orbInstance = null;
        m_hadOrb = false;
        m_respawnTimer = 0f;
    }

    public override string GetIconText()
    {
        if (!m_hasTarget) return "No Target";
        var distance = Utils.DistanceXZ(m_character.transform.position, m_targetPos);
        return $"{(int)distance}m";
    }

    public override void Stop()
    {
        base.Stop();
        DespawnOrb();
    }
}