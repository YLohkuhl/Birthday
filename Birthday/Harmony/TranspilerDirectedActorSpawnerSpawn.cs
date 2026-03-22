using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Birthday.Mod;
using HarmonyLib;

namespace Birthday.Harmony;

[HarmonyPatch]
internal static class TranspilerDirectedActorSpawnerSpawn
{
    public static MethodInfo TargetMethod() => AccessTools.Method(AccessTools.Inner(typeof(DirectedActorSpawner), "<Spawn>d__22"), "MoveNext");

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        // BirthdayConsole.Log("did i even run at all");
        
        var codeInstr = instructions.ToList();
        for (int i = 0; i <  codeInstr.Count; i++)
        {
            var instr = codeInstr[i];
            yield return instr;

            // ReSharper disable once InvertIf
            if (instr.operand is MethodInfo { Name: "InstantiateActor" })
            {
                i++;
                yield return codeInstr[i];
                object stloc = codeInstr[i].operand;
                
                yield return new CodeInstruction(OpCodes.Ldloc, stloc);
                yield return new CodeInstruction(OpCodes.Call,
                    typeof(TranspilerDirectedActorSpawnerSpawn).GetMethod(nameof(RegisterBirthdayData)));
            }
        }
    }

    public static void RegisterBirthdayData(GameObject gameObject)
    {
        Identifiable identifiable = gameObject.GetComponent<Identifiable>();
        
        if (!Identifiable.IsSlime(identifiable.id)) 
            return;
        
        GlobalBirthdayDatabase.AddData(new GlobalBirthdayDatabase.BirthdayData(
            identifiable.GetActorId(),
            GlobalBirthdayDatabase.CreateCooldown()),
            identifiable
        );
    }
}