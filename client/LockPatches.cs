using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using HarmonyLib;

namespace AlibabaTreasure.Client;

/// <summary>Decides which locks and requirements a treasure stands in for.</summary>
internal static class TreasureLocks
{
    private static readonly HashSet<string> MarkedKeys = new(TreasureIds.VanillaMarkedKeys);

    /// <summary>Adds the marked keys the server found (modded keys named "marked" included).</summary>
    public static void AddMarkedKeys(IEnumerable<string> ids)
    {
        foreach (var id in ids)
        {
            MarkedKeys.Add(id);
        }
    }

    /// <summary>
    /// Which treasure stands in for the key with template <paramref name="keyTemplateId"/>:
    /// keycards → the keycard, marked keys → the marked-room key, any other mechanical key → the key.
    /// Null when the template is not a key at all (an exfil asking for a red rebel, say), or when it
    /// cannot be looked up and <paramref name="unknownIsKey"/> is false.
    /// </summary>
    public static string? TreasureFor(string? keyTemplateId, bool unknownIsKey)
    {
        if (string.IsNullOrEmpty(keyTemplateId) || TreasureIds.IsTreasure(keyTemplateId))
        {
            return null;
        }

        if (MarkedKeys.Contains(keyTemplateId!))
        {
            return TreasureIds.MarkedKeyId;
        }

        try
        {
            if (Singleton<ItemFactory>.Instantiated
                && Singleton<ItemFactory>.Instance.ItemTemplates.TryGetValue(keyTemplateId, out var template))
            {
                return Il2.Is<KeycardTemplate>(template) ? TreasureIds.KeycardId
                    : Il2.Is<KeyTemplate>(template) ? TreasureIds.KeyId
                    : null;
            }
        }
        catch (Exception)
        {
            // fall through to the unknown case
        }

        return unknownIsKey ? TreasureIds.KeyId : null;
    }

    /// <summary>
    /// Card readers (<see cref="KeycardDoor"/>) take the keycard. Any other lock takes whichever
    /// treasure stands in for its key; a lock whose key template is unknown is treated as an
    /// ordinary mechanical lock.
    /// </summary>
    public static bool Opens(string treasureId, WorldInteractiveObject? lockObject)
    {
        if (lockObject == null || string.IsNullOrEmpty(lockObject.KeyId))
        {
            return false;
        }

        var wanted = Il2.Is<KeycardDoor>(lockObject)
            ? TreasureIds.KeycardId
            : TreasureFor(lockObject.KeyId, unknownIsKey: true);
        return treasureId == wanted;
    }
}

/// <summary>
/// The "Unlock" entry on a locked door, trunk, crate or switch only appears when
/// <c>PlayerOwner.GetKey</c> (finds the matching key in your gear) returns one. When it finds no
/// real key, this hands back a treasure that opens the lock instead - a real key is always
/// preferred, so the treasure's uses are only spent when nothing else would work.
/// </summary>
// SPT 5.0: patches go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
internal class GetKeyPatch : ModulePatch
{
    protected override System.Reflection.MethodBase GetTargetMethod() => AccessTools.Method(typeof(PlayerOwner), nameof(PlayerOwner.GetKey));

    [PatchPostfix]
    private static void Postfix(PlayerOwner __instance, WorldInteractiveObject worldInteractiveObject, ref KeyComponent __result)
    {
        if (__result != null || worldInteractiveObject == null || string.IsNullOrEmpty(worldInteractiveObject.KeyId))
        {
            return;
        }

        try
        {
            var equipment = __instance.Player?.InventoryController?.Inventory?.Equipment;
            if (equipment is null)
            {
                return;
            }

            __result = equipment.GetItemComponentsInChildren<KeyComponent>(onlyMerged: false).ToManagedList()
                .FirstOrDefault(key => key.Template != null
                    && TreasureIds.IsTreasure(key.Template.KeyId)
                    && TreasureLocks.Opens(key.Template.KeyId, worldInteractiveObject));

            if (Dbg.On)
            {
                var wanted = Il2.Is<KeycardDoor>(worldInteractiveObject)
                    ? TreasureIds.KeycardId
                    : TreasureLocks.TreasureFor(worldInteractiveObject.KeyId, unknownIsKey: true);
                Dbg.Once("lock", $"Lock '{worldInteractiveObject.Id}' wants {Dbg.Name(worldInteractiveObject.KeyId)}, no real key on you. "
                    + $"Stand-in: {Dbg.Name(wanted)} -> "
                    + (__result != null ? "carried, Unlock offered" : "not carried, stays locked"));
            }
        }
        catch (Exception ex)
        {
            TreasurePlugin.Log?.LogWarning($"GetKey lookup failed: {ex.Message}");
        }
    }
}

/// <summary>
/// Makes the lock accept a treasure. <c>UnlockOperation</c> (checks the key, counts a use and
/// discards a spent key) compares <c>key.Template.KeyId</c> with the lock's <c>KeyId</c>; for a
/// treasure that opens this lock, the lock's <c>KeyId</c> is pointed at the treasure for the length
/// of the call and put back in the finalizer, which runs even if the call throws. The game's own
/// code therefore still does the use counting and the discard at the last use - nothing of it is
/// reimplemented here. Nothing else in the game reads a lock's <c>KeyId</c> (checked against the
/// client assembly), so the swap is invisible outside the call.
/// </summary>
internal static class UnlockSwap
{
    public static void Prefix(WorldInteractiveObject __instance, KeyComponent key, ref string? __state)
    {
        __state = null;
        var treasureId = key?.Template?.KeyId;
        if (!TreasureIds.IsTreasure(treasureId) || __instance.KeyId == treasureId)
        {
            return;
        }

        if (TreasureLocks.Opens(treasureId!, __instance))
        {
            __state = __instance.KeyId;
            __instance.KeyId = treasureId;
            Dbg.Log($"Unlock '{__instance.Id}' (wants {Dbg.Name(__state)}) with {Dbg.Name(treasureId)}: accepted, "
                + $"before use {Dbg.Uses(key!.NumberOfUsages, key.Template.MaximumNumberOfUsage)}");
        }
        else
        {
            Dbg.Log($"Unlock '{__instance.Id}' (wants {Dbg.Name(__instance.KeyId)}) with {Dbg.Name(treasureId)}: "
                + "rejected - this treasure does not open this lock");
        }
    }

    public static void Finalizer(WorldInteractiveObject __instance, KeyComponent key, string? __state, Exception? __exception)
    {
        if (__state == null)
        {
            return;
        }

        __instance.KeyId = __state;

        if (Dbg.On && key?.Template != null)
        {
            var maximum = key.Template.MaximumNumberOfUsage;
            var spent = maximum > 0 && key.NumberOfUsages >= maximum;
            Dbg.Log($"  -> after use {Dbg.Uses(key.NumberOfUsages, maximum)}"
                + (spent ? ", used up (the game removes it)" : "")
                + (__exception != null ? $", game threw: {__exception.Message}" : ""));
        }
    }
}

/// <summary>Plain locks: doors, trunks, lootable containers, switches.</summary>
// SPT 5.0: patches go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
internal class WorldInteractiveObjectUnlockPatch : ModulePatch
{
    protected override System.Reflection.MethodBase GetTargetMethod() => AccessTools.Method(typeof(WorldInteractiveObject), nameof(WorldInteractiveObject.UnlockOperation));

    [PatchPrefix]
    private static void Prefix(WorldInteractiveObject __instance, KeyComponent key, ref string? __state) =>
        UnlockSwap.Prefix(__instance, key, ref __state);

    [PatchFinalizer]
    private static void Finalizer(WorldInteractiveObject __instance, KeyComponent key, string? __state, Exception? __exception) =>
        UnlockSwap.Finalizer(__instance, key, __state, __exception);
}

/// <summary>
/// Card readers. <c>KeycardDoor</c> overrides <c>UnlockOperation</c> without calling the base, so
/// it needs its own patch. The reader's "Try keycard" menu already lists every keycard you carry,
/// the treasure keycard included.
/// </summary>
// SPT 5.0: patches go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
internal class KeycardDoorUnlockPatch : ModulePatch
{
    protected override System.Reflection.MethodBase GetTargetMethod() => AccessTools.Method(typeof(KeycardDoor), nameof(KeycardDoor.UnlockOperation));

    [PatchPrefix]
    private static void Prefix(WorldInteractiveObject __instance, KeyComponent key, ref string? __state) =>
        UnlockSwap.Prefix(__instance, key, ref __state);

    [PatchFinalizer]
    private static void Finalizer(WorldInteractiveObject __instance, KeyComponent key, string? __state, Exception? __exception) =>
        UnlockSwap.Finalizer(__instance, key, __state, __exception);
}

/// <summary>
/// Extracts that need a key or keycard on you. <c>HasItemRequirement.Met</c> (is the required
/// item anywhere in your inventory) also passes when you carry the treasure that stands in for
/// it. Nothing is spent - the vanilla requirement does not spend the real key either.
/// </summary>
// SPT 5.0: patches go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
internal class ExfilHasItemPatch : ModulePatch
{
    protected override System.Reflection.MethodBase GetTargetMethod() => AccessTools.Method(typeof(HasItemRequirement), nameof(HasItemRequirement.Met));

    [PatchPostfix]
    private static void Postfix(HasItemRequirement __instance, Player player, ExfiltrationPoint point, ref bool __result)
    {
        if (__result || player == null || player.Profile?.Inventory is null)
        {
            return;
        }

        try
        {
            var treasure = TreasureLocks.TreasureFor(__instance.Id, unknownIsKey: false);
            if (treasure == null)
            {
                return;
            }

            if (player.Profile.Inventory.GetAllItemByTemplate(treasure).ToManagedList().Count > 0)
            {
                __result = true;
            }

            Dbg.Once("exfil:" + __instance.Id, $"Extract '{point?.Settings?.Name}' wants {Dbg.Name(__instance.Id)}, not carried. "
                + $"Stand-in {Dbg.Name(treasure)}: {(__result ? "carried, requirement met" : "not carried, requirement not met")}");
        }
        catch (Exception ex)
        {
            TreasurePlugin.Log?.LogWarning($"Exfil requirement check failed: {ex.Message}");
        }
    }
}

/// <summary>
/// While you stand in an extract zone, the game re-checks its item requirement only when an item
/// that "affects" it is added or removed. Treat the stand-in treasure as affecting it too, so
/// picking one up (or dropping it) inside the zone updates the extract like the real key would.
/// The game's own checks (<c>Add/RemoveOperationAffectRequirement</c>) are compiled into these two
/// event handlers, so the handlers are what has to be patched.
/// </summary>
internal static class ExfilItemEvent
{
    public static void Check(InventoryRequirements.__c__DisplayClass3_0 zone, Item? item)
    {
        try
        {
            var template = item?.StringTemplateId;
            var wanted = zone.__4__this?.Id;
            if (TreasureIds.IsTreasure(template) && template != wanted
                && TreasureLocks.TreasureFor(wanted, unknownIsKey: false) == template)
            {
                zone.point.Proceed(zone.player);
            }
        }
        catch (Exception ex)
        {
            TreasurePlugin.Log?.LogWarning($"Exfil item check failed: {ex.Message}");
        }
    }
}

// SPT 5.0: patches go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
internal class ExfilItemAddedPatch : ModulePatch
{
    protected override System.Reflection.MethodBase GetTargetMethod() => AccessTools.Method(typeof(InventoryRequirements.__c__DisplayClass3_0), nameof(InventoryRequirements.__c__DisplayClass3_0._Enter_b__0));

    [PatchPostfix]
    private static void Postfix(InventoryRequirements.__c__DisplayClass3_0 __instance, AddItemEventArgs args)
    {
        if (args?.Status == CommandStatus.Succeed)
        {
            ExfilItemEvent.Check(__instance, args.Item);
        }
    }
}

// SPT 5.0: patches go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
internal class ExfilItemRemovedPatch : ModulePatch
{
    protected override System.Reflection.MethodBase GetTargetMethod() => AccessTools.Method(typeof(InventoryRequirements.__c__DisplayClass3_0), nameof(InventoryRequirements.__c__DisplayClass3_0._Enter_b__1));

    [PatchPostfix]
    private static void Postfix(InventoryRequirements.__c__DisplayClass3_0 __instance, RemoveItemEventArgs args)
    {
        if (args?.Status == CommandStatus.Succeed)
        {
            ExfilItemEvent.Check(__instance, args.Item);
        }
    }
}
