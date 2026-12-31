namespace DOL.Patches;

using DOL.Classes;
using HarmonyLib;

// [HarmonyPatch(typeof(M_Level), nameof(M_Level.Awake))]
// public class M_LevelAwakePatch
// {
//     [HarmonyPrefix]
//     [HarmonyPatch(typeof(M_Level), nameof(M_Level.Awake))]
//     public static void Postfix(M_Level __instance)
//     {
//         if (NetworkManager.CurrentState == GameState.Offline) return;
//         __instance.canFlip = false;
//     }
// }

[HarmonyPatch(typeof(WorldLoader), nameof(WorldLoader.IncrementSeed))]
public class IncrementSeedPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(WorldLoader), nameof(WorldLoader.IncrementSeed))]
    public static bool Prefix()
    {
        if (NetworkManager.CurrentState == GameState.Offline) return true;
        return false;
    }
}

[HarmonyPatch(typeof(CL_ProgressionManager), nameof(CL_ProgressionManager.HasProgressionUnlock))]
public class HasProgressionUnlockPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(CL_ProgressionManager), nameof(CL_ProgressionManager.HasProgressionUnlock))]
    public static bool Prefix(ref bool __result)
    {
        if (NetworkManager.CurrentState != GameState.Offline)
        {
            __result = true;
            return false;
        }
        return true;
    }
}
