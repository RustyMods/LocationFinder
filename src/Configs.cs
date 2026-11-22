using BepInEx.Configuration;

namespace LocationFinder;

public static class Configs
{
    private static ConfigEntry<Toggle> displayDistance;
    public static bool DisplayDistance => displayDistance.Value is Toggle.On;
    private static ConfigEntry<Toggle> displayLocationIcon;
    public static bool DisplayLocationIcon => displayLocationIcon.Value is Toggle.On;

    public static void Init()
    {
        displayDistance = ConfigManager.config("Settings", "Display Distance", Toggle.On,
            "If on, Status Effect will show distance to location");
        displayLocationIcon = ConfigManager.config("Settings", "Display Location Icon", Toggle.Off,
            "If on, Status Effect icon will use location icon instead of item icon");
    }
}