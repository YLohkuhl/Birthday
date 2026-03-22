// using System.Collections;
// using Birthday.Mod;
// using HarmonyLib;
//
// namespace Birthday.Patching;
//
// [HarmonyPatch(typeof(WeaponVacuum), nameof(WeaponVacuum.Expel), [typeof(GameObject), typeof(bool)])]
// internal static class PatchWeaponVacuumExpel
// {
//     public static void Postfix(WeaponVacuum __instance, GameObject toExpel)
//     {
//         Identifiable identifiable = toExpel.GetComponent<Identifiable>();
//         if (!identifiable || !Identifiable.IsSlime(identifiable.id)) return;
//         __instance.StartCoroutine(RestoreBirthdayData(identifiable));
//     }
//
//     private static IEnumerator RestoreBirthdayData(Identifiable identifiable)
//     {
//         yield return new WaitUntil(() => identifiable.model != null);
//         
//         BirthdayConsole.Log("Okay we actually got here");
//         long actorId = identifiable.GetActorId();
//         
//         GlobalBirthdayDatabase.AddData(new GlobalBirthdayDatabase.BirthdayData(
//                 actorId,
//                 GlobalBirthdayDatabase.CreateCooldown()),
//                 identifiable
//         );
//     }
// }