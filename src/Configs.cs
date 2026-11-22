using BepInEx.Configuration;

#nullable disable
namespace LocationFinder;

public static class Configs
{
    private static ConfigEntry<Toggle> displayDistance;
    public static bool DisplayDistance => displayDistance.Value is Toggle.On;
    private static ConfigEntry<Toggle> displayLocationIcon;
    public static bool DisplayLocationIcon => displayLocationIcon.Value is Toggle.On;
    private static ConfigEntry<Toggle> displayBird;
    public static bool DisplayBird => displayBird.Value is Toggle.On;

    private static ConfigEntry<Toggle> requiredPlacedIcon;
    public static bool  RequiredPlacedIcon => requiredPlacedIcon.Value is Toggle.On;

    private static ConfigEntry<float> orbSpeed;
    public static float OrbSpeed => orbSpeed.Value;

    private static ConfigEntry<Toggle> spawnSfx;
    public static bool UseSpawnSfx => spawnSfx.Value is Toggle.On;

    public static void Init()
    {
        displayDistance = ConfigManager.config("2 - Settings", "Display Distance", Toggle.On,
            "If on, Status Effect will show distance to location");
        displayLocationIcon = ConfigManager.config("2 - Settings", "Use Location Icon", Toggle.Off,
            "If on, Status Effect icon will use location icon instead of item icon");
        displayBird = ConfigManager.config("2 - Settings", "Show Bird", Toggle.Off,
            "If on, bird is visible, else only trails appear");
        requiredPlacedIcon = ConfigManager.config("2 - Settings", "Required Known", Toggle.Off,
            "If on, location icon must be known");
        spawnSfx = ConfigManager.config("2 - Settings", "Spawn Sfx", Toggle.Off,
            "If on, sound effect plays when guide spawns");
        orbSpeed = ConfigManager.config("2 - Settings", "Speed", 4.5f,
            new ConfigDescription("Speed of guide trails", new AcceptableValueRange<float>(1f, 10f)));
    }
}