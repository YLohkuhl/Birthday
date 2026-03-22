global using SRML;
global using UnityEngine;
global using ShortcutLib.SR;
global using static Birthday.EntryPoint;

using System.Collections.Generic;
using System.Linq;
using Birthday.Assets;
using Birthday.Mod;
using Birthday.Mod.Behaviours;
using Birthday.Mod.Resources;
using Birthday.Mod.Slimes;
using Birthday.Utils;
using ShortcutLib.Utils.Extensions;
using SRML.Console;
using SRML.SR;
using SRML.SR.Utils;

namespace Birthday
{
    // lowkey this mod was developed closer to mid 2025, but wasn't put out for a while.
    // some of these practices already feel outdated to me loll. excuse a few things that may just be "eh"
    
    internal class EntryPoint : ModEntryPoint
    {
        public static Console.ConsoleInstance BirthdayConsole { get; } = new("Birthday");

        public static GameObject GlobalBirthdayHandler { get; private set; }

        private static Dictionary<string, string> Translations { get; } = new()
        {
            {"l.birthday_slime", "Birthday Slime"},
            {"l.sliced_birthday_cake", "Slice of Birthday Cake"},
            {"t.sliced_birthday_cake", "Slice of Birthday Cake"}
        };
        
        private static Identifiable.Id[] VanillaIgnored { get; } =
        [
            Identifiable.Id.GOLD_SLIME,
            Identifiable.Id.LUCKY_SLIME,
            Identifiable.Id.TARR_SLIME,
            Identifiable.Id.QUICKSILVER_SLIME,
            Identifiable.Id.GLITCH_SLIME
        ];
        
        public override void PreLoad()
        {
            HarmonyInstance.PatchAll();
            ModAssets.LoadAssets();
            
            Translations.ForEach(x =>
            {
                if (x.Key.StartsWith("l."))
                    TranslationPatcher.AddActorTranslation(x.Key, x.Value);
                if (x.Key.StartsWith("t."))
                    TranslationPatcher.AddPediaTranslation(x.Key, x.Value);
                if (x.Key.StartsWith("m."))
                    TranslationPatcher.AddUITranslation(x.Key, x.Value);
            });
            
            BirthdayCake.PreLoad();
            BirthdaySlime.PreLoad();
            
            Birthday.FoodGroup.SPECIAL.AddPatchedTranslation("m.foodgroup.birthday.special", "Special");
            FoodGroupRegistry.RegisterFoodGroupRule(Birthday.IsSpecial, Birthday.FoodGroup.SPECIAL);
            
            SRCallbacks.PreSaveGameLoad += delegate
            {
                if (!GameObject.Find("GlobalBirthdayHandler"))
                    GlobalBirthdayHandler = new GameObject("GlobalBirthdayHandler", typeof(GlobalBirthdaySpawner));
            };
            
            // SAVE
            SRCallbacks.OnSaveGameLoaded += delegate
            {
                GlobalBirthdayDatabase.ValidateData();

                foreach (var obj in Object.FindObjectsOfType<Identifiable>())
                {
                    if (obj.model == null || !Identifiable.IsSlime(obj.id)) continue;

                    GlobalBirthdayDatabase.AddData(new GlobalBirthdayDatabase.BirthdayData(
                        obj.GetActorId(), GlobalBirthdayDatabase.CreateCooldown()), obj);
                }
            };
            BirthdayDataSaveUtil.RegisterDataSaveAndLoad();
        }
        

        public override void Load()
        {
            BirthdayCake.CreateAndLoad();
            BirthdaySlime.CreateAndLoad();
        }

        public override void PostLoad()
        {
            foreach (var id in Identifiable.SLIME_CLASS)
            {
                if (id == Birthday.Id.BIRTHDAY_SLIME || VanillaIgnored.Contains(id)) return;
            
                var definition = id.GetSlimeDefinition();

                foreach (var produces in definition.Diet.Produces)
                {
                    definition.AddEatMapEntry(new SlimeDiet.EatMapEntry()
                    {
                        driver = SlimeEmotions.Emotion.HUNGER,
                        eats = Birthday.Id.SLICED_BIRTHDAY_CAKE,
                        producesId = produces,
                        favoriteProductionCount = definition.Diet.FavoriteProductionCount,
                        isFavorite = true
                    });
                    definition.Diet.RefreshEatMap(SRSingleton<GameContext>.Instance.SlimeDefinitions, definition);
                }
            }
        }
    }
}