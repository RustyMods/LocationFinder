using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace LocationFinder;

public static class LocationTools
{
    private static LocationData Empty = new LocationData
    {
        prefabName = "",
        position = Vector3.zero,
        placed = false
    };
    private static readonly List<LocationData> locations = [];

    public static bool TryGetNearestLocation(Vector3 pos, string prefabName, out LocationData location)
    {
        location = Empty;
        float nearest = float.MaxValue;
        for (int i = 0; i < locations.Count; ++i)
        {
            var info = locations[i];
            if (info.prefabName == prefabName)
            {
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

    [HarmonyPatch(typeof(ZNet), nameof(ZNet.OnNewConnection))]
    private static class ZNet_OnNewConnection_Patch
    {
        private static void Prefix(ZNet __instance, ZNetPeer peer)
        {
            peer.m_rpc.Register(nameof(RPC_RequestLocations), RPC_RequestLocations);
            peer.m_rpc.Register<ZPackage>(nameof(RPC_ReceiveLocations), RPC_ReceiveLocations);
            LocationFinderPlugin.LogDebug("Registering RPC Request Locations");
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
    private static class Player_OnSpawned_Patch
    {
        private static void Postfix(Player __instance)
        {
            if (!ZoneSystem.instance || !ZNet.instance) return;
            
            locations.Clear();
            if (ZNet.instance.IsServer())
            {
                var instances = ZoneSystem.instance.m_locationInstances.Values.ToList();
                for (int i = 0; i < instances.Count; ++i)
                {
                    var location = instances[i];
                    if (!Rings.IsLocationTargeted(location.m_location.m_prefabName)) continue;
                    var info = new LocationData
                    {
                        prefabName = location.m_location.m_prefabName,
                        position = location.m_position,
                        placed = location.m_placed,
                        exteriorRadius = location.m_location.m_exteriorRadius
                    };
                    locations.Add(info);
                }
                LocationFinderPlugin.LogDebug($"Registered {locations.Count} location information");
            }
            else
            {
                ZNet.instance.GetServerPeer().m_rpc.Invoke(nameof(RPC_RequestLocations));
            }
        }
    }

    public static void RPC_RequestLocations(ZRpc rpc)
    {
        if (!ZNet.m_isServer) return;
        var pkg = new ZPackage();
        var instances = ZoneSystem.instance.m_locationInstances.Values.ToList();
        pkg.Write(instances.Count);
        for (int i = 0; i < instances.Count; ++i)
        {
            var location = instances[i];
            if (!Rings.IsLocationTargeted(location.m_location.m_prefabName)) continue;
            pkg.Write(location.m_location.m_prefabName);
            pkg.Write(location.m_position);
            pkg.Write(location.m_placed);
            pkg.Write(location.m_location.m_exteriorRadius);
        }
        rpc.Invoke(nameof(RPC_ReceiveLocations), pkg);
    }

    public static void RPC_ReceiveLocations(ZRpc rpc, ZPackage pkg)
    {
        locations.Clear();
        var count = pkg.ReadInt();
        for (int i = 0; i < count; ++i)
        {
            var prefabName = pkg.ReadString();
            var position = pkg.ReadVector3();
            var placed = pkg.ReadBool();
            var exteriorRadius = pkg.ReadSingle();
            var info = new LocationData
            {
                prefabName = prefabName,
                position = position,
                placed = placed,
                exteriorRadius = exteriorRadius
            };
            locations.Add(info);
        }
        LocationFinderPlugin.LogDebug($"Received {locations.Count} location information from server");
    }
}