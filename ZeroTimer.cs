using HarmonyLib;
using SPTarkov.Server.Core.Generators.Bot;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace Suantou.ScavFreedom;

internal static class ZeroTimer
{
    internal static void Install()
    {
        var harmony = new Harmony("com.suantou.scavfreedom");
        harmony.Patch(AccessTools.Method(typeof(ProfileHelper), "GetCompleteProfile"),
            postfix: new HarmonyMethod(typeof(ZeroTimer), nameof(OnProfile)));
        harmony.Patch(AccessTools.Method(typeof(PlayerScavGenerator), "SetScavCooldownTimer", [typeof(PmcData), typeof(PmcData)]),
            postfix: new HarmonyMethod(typeof(ZeroTimer), nameof(OnGenerated)));
    }

    // SPT returns a sanitized clone containing PMC first and player Scav second.
    private static void OnProfile(List<PmcData>? __result)
    {
        if (__result is { Count: 2 } && __result[1]?.Info is { } info &&
            string.Equals(info.Side, "Savage", StringComparison.OrdinalIgnoreCase))
            info.SavageLockTime = 0;
    }

    // SPT Developer applies a fixed timer even if the base setting is zero.
    private static void OnGenerated(PmcData? __0)
    {
        if (__0?.Info is { } info) info.SavageLockTime = 0;
    }
}
