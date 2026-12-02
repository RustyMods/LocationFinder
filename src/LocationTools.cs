using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace LocationFinder;

public static class LocationTools
{
    public static LocationData Empty = new LocationData
    {
        prefabName = "",
        position = Vector3.zero,
    };
    private static readonly List<LocationData> locations = [];

    public static bool TryGetNearestLocation(Vector3 pos, string prefabName, out LocationData location)
    {
        if (prefabName == "Bed")
        {
            if (Game.instance.m_playerProfile.HaveCustomSpawnPoint() &&
                Game.instance.m_playerProfile.GetCustomSpawnPoint() is { } bed)
            {
                location = new LocationData
                {
                    prefabName = prefabName,
                    position = bed,
                    exteriorRadius = 5f
                };
                return true;
            }
            location = Empty;
            return false;
        }
        
        
        if (ZNet.m_isServer && locations.Count <= 0)
        {
            var instances =ZoneSystem.instance.m_locationInstances.Values.ToList();
            for (int i = 0; i < instances.Count; ++i)
            {
                var instance = instances[i];
                if (!Rings.IsLocationTargeted(instance.m_location.m_prefabName)) continue;
                locations.Add(new LocationData
                {
                    prefabName = instance.m_location.m_prefabName,
                    position = instance.m_position,
                    exteriorRadius = instance.m_location.m_exteriorRadius,
                });
            }
        }
        
        location = Empty;
        float nearest = float.MaxValue;
        for (int i = 0; i < locations.Count; ++i)
        {
            var info = locations[i];
            if (info.prefabName == prefabName)
            {
                if (Configs.RequiredPlacedIcon &&
                    !Minimap.instance.m_pins.Exists(p => Utils.DistanceXZ(pos, info.position) < 1.0)) continue;
                var distance = Utils.DistanceXZ(pos, info.position);
                if (distance < nearest)
                {
                    nearest = distance;
                    location = info;
                }
            }
        }
        return !string.IsNullOrEmpty(location.prefabName) && location.position != Vector3.zero;
    }

    [HarmonyPatch(typeof(ZoneSystem), nameof(ZoneSystem.Start))]
    private static class ZoneSystem_Start_Patch
    {
        private static void Postfix()
        {
            ZRoutedRpc.instance.Register<ZPackage>(nameof(RPC_LocationData), RPC_LocationData);
            LocationFinderPlugin.LogDebug("Registered RPC");
        }
    }

    [HarmonyPatch(typeof(ZoneSystem), nameof(ZoneSystem.SendLocationIcons))]
    private static class ZoneSystem_SendLocationIcons_Patch
    {
        private static void Postfix(ZoneSystem __instance, long peer)
        {
            var pkg = new ZPackage();
            var instances =__instance.m_locationInstances.Values
                .Where(i => Rings.IsLocationTargeted(i.m_location.m_prefabName))
                .ToList();
            pkg.Write(instances.Count);
            for (int i = 0; i < instances.Count; ++i)
            {
                var location = instances[i];
                pkg.Write(location.m_location.m_prefabName);
                pkg.Write(location.m_position);
                pkg.Write(location.m_location.m_exteriorRadius);
            }
            ZRoutedRpc.instance.InvokeRoutedRPC(peer, nameof(RPC_LocationData), pkg);
        }
    }

    public static void RPC_LocationData(long sender, ZPackage pkg)
    {
        locations.Clear();
        var count = pkg.ReadInt();
        for (int i = 0; i < count; ++i)
        {
            var prefabName = pkg.ReadString();
            var position = pkg.ReadVector3();
            var exteriorRadius = pkg.ReadSingle();
            var info = new LocationData
            {
                prefabName = prefabName,
                position = position,
                exteriorRadius = exteriorRadius,
            };
            locations.Add(info);
        }
        LocationFinderPlugin.LogDebug($"Received {locations.Count} location information from server");
    }
}