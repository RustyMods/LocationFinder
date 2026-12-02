using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace LocationFinder;
#nullable disable

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class LocationFinderPlugin : BaseUnityPlugin
{
    internal const string ModName = "LocationFinder";
    internal const string ModVersion = "1.0.2";
    internal const string Author = "RustyMods";
    public const string ModGUID = Author + "." + ModName;
    public readonly Harmony _harmony = new(ModGUID);
    public static Harmony harmony => instance._harmony;

    public static LocationFinderPlugin instance;
    private static GameObject _root;
    public static Transform root => _root.transform;

    public void Awake()
    {
        instance = this;
        
        _root = new GameObject("root");
        DontDestroyOnLoad(_root);
        _root.SetActive(false);
        
        VersionHandshake.Init();
        Configs.Init();
        Rings.Setup();

        var assembly = Assembly.GetExecutingAssembly();
        _harmony.PatchAll(assembly);
    }

    private void OnDestroy()
    {
        Config.Save();
    }

    public static void LogDebug(string msg)
    {
        instance.Logger.LogDebug(msg);
    }

    public static void LogWarning(string msg)
    {
        instance.Logger.LogWarning(msg);
    }

    public static void LogError(string msg)
    {
        instance.Logger.LogError(msg);
    }

    public static void LogInfo(string msg)
    {
        instance.Logger.LogInfo(msg);
    }
}