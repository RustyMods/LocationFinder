using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LocationFinder;

public static class SpriteManager
{
    private static Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    public static bool TryGetSprite(string spriteId, out Sprite sprite)
    {
        if (sprites.TryGetValue(spriteId, out sprite)) return true;
        sprite = Resources.FindObjectsOfTypeAll<Sprite>().FirstOrDefault(s => s.name == spriteId);;
        if (sprite == null) return false;
        sprites[spriteId] = sprite;
        return true;

    }
}