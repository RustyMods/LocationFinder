using System.Collections.Generic;
using BepInEx.Bootstrap;
using HarmonyLib;
using ItemManager;
using UnityEngine;

namespace LocationFinder;

public static class Rings
{
    private static readonly List<string> locationNames = [];
    public static void Setup()
    {
        SetupTempleRing();
        SetupTraderRing();
        SetupHildirRing();
        SetupWitchRing();
        SetupElderRing();
        SetupBonemassRing();
        SetupDragonRing();
        SetupGoblinRing();
        SetupQueenRing();
        SetupFaderRing();
        SetupFimbulRing();
        SetupPotentialRing();
        SetupMemorialRing();
        SetupBrennaRing();
        SetupCultistRing();
        SetupTowerRing();
        ItemManager.PrefabManager.RegisterPrefab(SE_LocationFinder.OrbPrefab);

        var noTarget = new LocalizeKey("$se_no_target");
        noTarget.English("No Target");

        for (int i = 0; i < Item.registeredItems.Count; ++i)
        {
            var item = Item.registeredItems[i].Prefab.GetComponent<ItemDrop>();
            if (item.m_itemData.m_shared.m_equipStatusEffect is SE_LocationFinder se)
            {
                locationNames.Add(se.m_targetLocationName);
            }
        }
        
        SetupBedRing();

    }

    public static bool IsLocationTargeted(string locationName) => locationNames.Contains(locationName);

    public static void RegisterLocationName(string locationName)
    {
        if (!locationNames.Contains(locationName)) locationNames.Add(locationName);
    }

    private static void SetupTempleRing()
    {
        var item = new Item("location_finder_bundle", "TempleRing_RS");
        item.Name.English("Forsaken Ring");
        item.Description.English("A forgotten blessing from the dawn of your journey.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Coins", 50);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Temple";
        status.m_targetLocationName = "StartTemple";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Temple");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja's blessing reveals the way to the Forsaken Altar.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_start";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupMemorialRing()
    {
        var item = new Item("location_finder_bundle", "MemorialRing_RS");
        item.Name.English("Memorial Ring");
        item.Description.English("A tribute to warriors lost to time.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("AncientCoin", 20);
        item.RequiredItems.Add("Ruby", 5);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Memorial";
        status.m_targetLocationName = "NorthMemorialPlace";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Memorial");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja guides you to the forgotten warriors' resting place.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_memorialplace";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupBrennaRing()
    {
        var item = new Item("location_finder_bundle", "BrennaRing_RS");
        item.Name.English("Brenna's Ring");
        item.Description.English("An ember that refuses to perish.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Bronze", 2);
        item.RequiredItems.Add("Ruby", 5);
        item.Trade.Trader = ItemManager.Trader.Hildir;
        item.Trade.Price = 1500;
        item.Trade.RequiredGlobalKey = "HildirMap";
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Brenna";
        status.m_targetLocationName = "Hildir_crypt";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Brenna");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja's blessing reveals the way to Brenna's crypt.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_hildir1";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupCultistRing()
    {
        var item = new Item("location_finder_bundle", "CultistRing_RS");
        item.Name.English("Crystal Ring");
        item.Description.English("A chilling relic touched by forbidden magic.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Silver", 2);
        item.RequiredItems.Add("Crystal", 5);
        item.Trade.Trader = ItemManager.Trader.Hildir;
        item.Trade.Price = 1500;
        item.Trade.RequiredGlobalKey = "HildirMap";
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_FrostCultist";
        status.m_targetLocationName = "Hildir_cave";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Geirrhafa");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja's blessing reveals the way to Geirrhafa's lair.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_hildir1";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupTowerRing()
    {
        var item = new Item("location_finder_bundle", "TowerRing_RS");
        item.Name.English("Tower's Ring");
        item.Description.English("A crude trophy of the fuling warlords.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("BlackMetal", 2);
        item.RequiredItems.Add("Ruby", 5);
        item.Trade.Trader = ItemManager.Trader.Hildir;
        item.Trade.Price = 1500;
        item.Trade.RequiredGlobalKey = "HildirMap";
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_GoblinTower";
        status.m_targetLocationName = "Hildir_plainsfortress";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Tower");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja's blessing reveals the way to the goblin fortress.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_hildir1";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupGoblinRing()
    {
        var item = new Item("location_finder_bundle", "GoblinRing_RS");
        item.Name.English("King's Ring");
        item.Description.English("A crownless king still calls from beyond.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("BlackMetal", 2);
        item.RequiredItems.Add("Ruby", 5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_GoblinKing";
        status.m_targetLocationName = "GoblinKing";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Yagluth");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to Yagluth's altar.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupBedRing()
    {
        var item = new Item("location_finder_bundle", "BedRing_RS");
        item.Name.English("Homely Ring");
        item.Description.English("A melancholic warmth emits from this.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_Bed";
        status.m_targetLocationName = "Bed";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Home");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja guides you home.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_bed";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupFimbulRing()
    {
        var item = new Item("location_finder_bundle", "FimbulRing_RS");
        item.Name.English("Frostbound Ring");
        item.Description.English("An icy omen from the frozen north.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Gold", 2);
        item.RequiredItems.Add("AncientCoin", 5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_FrozenKing";
        status.m_targetLocationName = "DN_Bossroom";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Kall");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to Kall's lair.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupPotentialRing()
    {
        var item = new Item("location_finder_bundle", "PotentialRing_RS");
        item.Name.English("Smith's Ring");
        item.Description.English("An echo of forgotten craftsmanship.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Bronze", 2);
        item.RequiredItems.Add("Coins", 100);
        
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Potential";
        status.m_targetLocationName = "AncientUpgradeStation";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Forge");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja guides you to the nearest Ancient Forge.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_upgradestation";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupFaderRing()
    {
        var item = new Item("location_finder_bundle", "FaderRing_RS");
        item.Name.English("Ashen Ring");
        item.Description.English("A fading ember from a forgotten age.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("FlametalNew", 2);
        item.RequiredItems.Add("Ruby", 5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Fader";
        status.m_targetLocationName = "FaderLocation";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Fader");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to Fader's lair.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupBonemassRing()
    {
        var item = new Item("location_finder_bundle", "BonemassRing_RS");
        item.Name.English("Sunken Ring");
        item.Description.English("Forged in the foul depths of the swamp.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Iron", 2);
        item.RequiredItems.Add("WitheredBone", 5);
        item.RequiredItems.Add("Ooze", 5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Bonemass";
        status.m_targetLocationName = "Bonemass";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Bonemass");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to Bonemass's altar.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupQueenRing()
    {
        var item = new Item("location_finder_bundle", "QueenRing_RS");
        item.Name.English("Dverger Ring");
        item.Description.English("Crafted by hands that mastered the mysteries of the mist.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("BlackMarble", 5);
        item.RequiredItems.Add("Eitr", 2);
        item.RequiredItems.Add("Copper", 5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Queen";
        status.m_targetLocationName = "Mistlands_DvergrBossEntrance1";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("The Queen");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to the Queen's lair.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupDragonRing()
    {
        var item = new Item("location_finder_bundle", "DragonRing_RS");
        item.Name.English("Dragon Ring");
        item.Description.English("A chilling whisper carried on mountain winds.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Silver", 2);
        item.RequiredItems.Add("Obsidian", 5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Moder";
        status.m_targetLocationName = "Dragonqueen";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Moder");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to Moder's altar.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }
    private static void SetupTraderRing()
    {
        var item = new Item("location_finder_bundle", "TraderRing_RS");
        item.Name.English("Trader Ring");
        item.Description.English("A glimmer of gold guides the way to fortune.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Copper", 2);
        item.RequiredItems.Add("Ruby",1);
        item.RequiredItems.Add("Coins", 50);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Haldor";
        status.m_targetLocationName = "Vendor_BlackForest";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Trader");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja guides you to the nearest wandering merchant.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_trader";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupHildirRing()
    {
        var item = new Item("location_finder_bundle", "HildirRing_RS");
        item.Name.English("Tailor's Ring");
        item.Description.English("Woven with threads of distant lands.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Bronze", 2);
        item.RequiredItems.Add("FreezeGland",3);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Hildir";
        status.m_targetLocationName = "Hildir_camp";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Tailor");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja guides you to the nearest tailor's camp.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_hildir";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupWitchRing()
    {
        var item = new Item("location_finder_bundle", "WitchRing_RS");
        item.Name.English("Witch's Ring");
        item.Description.English("An ancient charm steeped in forbidden knowledge.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Iron", 2);
        item.RequiredItems.Add("Amber",5);
        item.RequiredItems.Add("Coins", 100);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_BogWitch";
        status.m_targetLocationName = "BogWitch_Camp";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Witch");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja guides you to the nearest Bog Witch.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_bogwitch_camp";
        shared.m_equipStatusEffect = status;
    }

    private static void SetupElderRing()
    {
        var item = new Item("location_finder_bundle", "ElderRing_RS");
        item.Name.English("Ancient Ring");
        item.Description.English("A whisper from the roots of the ancient forest.");
        item.Crafting.Add(CraftingTable.Forge, 1);
        item.RequiredItems.Add("Tin", 2);
        item.RequiredItems.Add("Ectoplasm",1);
        item.RequiredItems.Add("BoneFragments", 5);
        var shared = item.Prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        var status = ScriptableObject.CreateInstance<SE_LocationFinder>();
        status.name = "SE_LocationFinder_Elder";
        status.m_targetLocationName = "GDKing";
        status.m_spawnEffects = new EffectListRef("sfx_demister_start");
        var name = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_name");
        name.English("Elder");
        status.m_name = "$" + name.Key;
        var tooltip = new LocalizeKey($"$se_{item.Prefab.name.ToLower()}_tooltip");
        tooltip.English("Freyja reveals the way to the Elder's altar.");
        status.m_tooltip = "$" + tooltip.Key;
        status.m_spriteId = "mapicon_boss";
        shared.m_equipStatusEffect = status;
    }

    [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.CopyOtherDB))]
    private static class ObjectDB_Awake
    {
        private static void Postfix(ObjectDB __instance)
        {
            foreach (var item in Item.registeredItems)
            {
                item.Snapshot(itemRotation: Quaternion.Euler(-100, 0, 180));
            }
        }
    }
}