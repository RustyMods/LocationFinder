using System;
using System.Reflection;
using ItemManager;
using UnityEngine;

namespace LocationFinder;

public static class LocationFinder_API
{
    private const string Namespace = "LocationFinder";
    private const string ClassName = "API";
    private const string Assembly = " LocationFinder";
    
    private static readonly bool isLoaded = false;
    public static bool IsLoaded() => isLoaded;
    
    private static readonly MethodInfo? API_Create;

    static LocationFinder_API()
    {
        if (Type.GetType($"{Namespace}.{ClassName}, {Assembly}") is not { } api) return;
        isLoaded = true;
        
        API_Create = api.GetMethod("Create", BindingFlags.Static | BindingFlags.Public);
    }
    
    public static void Create(
        string prefabId, 
        string name, 
        string description, 
        string tooltip, 
        string locationId,
        string resources,
        Action<GameObject>? callback = null)
    {
        API_Create?.Invoke(null, [prefabId, name, description, tooltip, locationId, resources, callback]);
    }
}

public static class API
{
    private static GameObject source;

    static API()
    {
        source = ItemManager.PrefabManager.RegisterAssetBundle("location_finder_bundle").LoadAsset<GameObject>("CustomRing_RS");
    }
    public static void Create(
        string prefabId, 
        string name, 
        string description, 
        string tooltip, 
        string locationId,
        string resources,
        Action<GameObject>? callback = null)
    {
        var prefab = UnityEngine.Object.Instantiate(source, LocationFinderPlugin.root);
        prefab.name = prefabId;
        var item = new Item(prefab);
        item.Name.English(name);
        item.Description.English(description);
        var strArray = resources.Split(';');
        for (int i = 0; i < strArray.Length; ++i)
        {
            var map = strArray[i];
            var parts = map.Split(',');
            var id = parts[0];
            var amount = int.Parse(parts[1]);
            item.RequiredItems.Add(id, amount);
        }
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = $"SE_LocationFinder_{prefabId}";
        status.m_targetLocationName = locationId;
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        status.m_name = "$" + new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name").English(name).Key;
        status.m_tooltip = "$" + new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip").English(tooltip).Key;
        status.m_spriteId = "mapicon_upgradestation";
        shared.m_equipStatusEffect = status;
        
        Rings.RegisterLocationName(locationId);

        callback?.Invoke(prefab);
    }
}