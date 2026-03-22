// using HarmonyLib;
//
// namespace Birthday.Patching;
//
// [HarmonyPatch(typeof(DontGoThroughThings), nameof(DontGoThroughThings.FixedUpdate))]
// internal static class PatchDontGoThroughThings
// {
//     public static bool Prefix(DontGoThroughThings __instance)
//     {
//         if (!Birthday.IsCake(Identifiable.GetId(__instance.gameObject))) return true;
//         if (__instance.myRigidbody != null) return true;
//         Object.Destroy(__instance);
//         return false;
//     }
// }