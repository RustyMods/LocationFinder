using HarmonyLib;
using LocationFinder;
using UnityEngine;

public class SE_LocationFinder : StatusEffect
{
    private static GameObject? _orbPrefab;
    public static GameObject OrbPrefab =>
        _orbPrefab ??= ItemManager.PrefabManager
            .RegisterAssetBundle("location_finder_bundle")
            .LoadAsset<GameObject>("LocationFairy");

    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    private static class ZNetScene_Awake
    {
        private static void Postfix(ZNetScene __instance)
        {
            Setup(__instance);
        }
    }

    public static void Setup(ZNetScene scene)
    {
        var crow = scene.GetPrefab("Crow");
        var skin = crow.GetComponentInChildren<SkinnedMeshRenderer>();
        var orbSkin = OrbPrefab.GetComponentInChildren<SkinnedMeshRenderer>();
        orbSkin.sharedMesh = skin.sharedMesh;

        var anim = crow.GetComponentInChildren<Animator>();
        var orbAnim = OrbPrefab.GetComponentInChildren<Animator>();
        orbAnim.runtimeAnimatorController = anim.runtimeAnimatorController;
        orbAnim.avatar = anim.avatar;
    }

    public Sprite m_defaultSprite;
    
    public string m_targetLocationName = "";
    public string m_spriteId = "";

    public EffectList m_spawnEffects = new EffectList();
    
    public float m_orbMaxOwnerDistance = 50f;   
    public float m_orbSpeed = 4.5f;           
    public float m_orbHoverHeight = 1.5f;      
    public float m_respawnDelay = 1.5f;        
    public float m_locationRefreshInterval = 2f;
    
    private GameObject? m_orbInstance;
    private bool m_hadOrb;
    private float m_respawnTimer;
    private float m_refreshTimer;
    
    private bool m_hasTarget;
    private LocationData m_location = LocationTools.Empty;

    public override void Setup(Character character)
    {
        base.Setup(character);
        m_defaultSprite = m_icon;
    }

    public override void UpdateStatusEffect(float dt)
    {
        base.UpdateStatusEffect(dt);
        
        if (Configs.DisplayLocationIcon && !string.IsNullOrEmpty(m_spriteId))
        {
            if (SpriteManager.TryGetSprite(m_spriteId, out var icon))
            {
                m_icon = icon;
            }
        }
        else
        {
            m_icon = m_defaultSprite;
        }
        
        if (m_character == null || string.IsNullOrEmpty(m_targetLocationName)) return;

        FindLocation(dt);

        if (!m_hasTarget)
        {
            DespawnOrb();
            return;
        }

        if (m_orbInstance == null)
        {
            if (m_hadOrb)
            {
                m_hadOrb = false;
                m_respawnTimer = m_respawnDelay;
            }

            m_respawnTimer -= dt;
            if (m_respawnTimer <= 0f)
            {
                Vector3 dir = m_location.position - m_character.transform.position;
                dir.y = 0f;
                dir = dir.sqrMagnitude > 0.001f ? dir.normalized : m_character.transform.forward;
                Vector3 spawnPos = m_character.GetCenterPoint() + dir * 0.2f;
                Quaternion spawnRot = Quaternion.LookRotation(dir, Vector3.up);
                SpawnOrb(spawnPos, spawnRot);
            }
        }
    }

    private void FindLocation(float dt)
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
            m_location = info;
        }
        else
        {
            m_hasTarget = false;
        }
    }

    private void SpawnOrb(Vector3 pos, Quaternion rot)
    {
        if (OrbPrefab == null) return;

        
        m_orbInstance = Instantiate(OrbPrefab, pos, rot);

        var guide = m_orbInstance.GetComponent<GuideOrb>() ?? m_orbInstance.AddComponent<GuideOrb>();
        guide.Setup(
            m_character, 
            m_location, 
            m_orbMaxOwnerDistance,
            Configs.OrbSpeed,
            m_orbHoverHeight);
        guide.m_onDestroyed += () =>
        {
            m_orbInstance = null;
            m_hadOrb = false;
            m_respawnTimer = 0f;
        };
        if (Configs.UseSpawnSfx)
        {
            m_spawnEffects.Create(m_orbInstance.transform.position, Quaternion.identity);
        }
        m_hadOrb = true;
    }

    private void DespawnOrb()
    {
        if (m_orbInstance != null)
        {
            var znv = m_orbInstance.GetComponent<ZNetView>();
            znv.ClaimOwnership();
            znv.Destroy();
        }
        m_orbInstance = null;
        m_hadOrb = false;
        m_respawnTimer = 0f;
    }

    public override string GetIconText()
    {
        if (!Configs.DisplayDistance) return base.GetIconText();
        if (!m_hasTarget) return Localization.instance.Localize("$se_no_target");
        var distance = Utils.DistanceXZ(m_character.transform.position, m_location.position);
        return $"{(int)distance}m";
    }

    public override void Stop()
    {
        base.Stop();
        DespawnOrb();
    }
}