using System.Collections.Generic;
using Birthday.Assets;
using Birthday.Assets.Bundles;
using ShortcutLib.Utils;
using ShortcutLib.Utils.Extensions;
using SRML.SR;
using SRML.SR.Translation;

namespace Birthday.Mod.Resources;

public static class BirthdayCake
{
    private static readonly int primaryTex = Shader.PropertyToID("_PrimaryTex");
    
    // i kinda wish this cake wasn't made like this, but hey, before my modeling skills started getting better,
    // and my practices evolved once again
    
    private static Dictionary<string, Mesh> Meshes { get; } = new()
    {
        {
            "Plate", BirthdayBundle.Models.LoadAsset<Mesh>("plate")
        },
        {
            "Base", BirthdayBundle.Models.LoadAsset<Mesh>("sliced_cake_base")
        },
        {
            "Frosting", BirthdayBundle.Models.LoadAsset<Mesh>("sliced_cake_frosting")
        },
        {
            "Sprinkles", BirthdayBundle.Models.LoadAsset<Mesh>("sliced_cake_sprinkles")
        }
    };

    public static GameObject Prefab { get; private set; }

    public static void PreLoad()
    {
        Birthday.Pedia.SLICED_BIRTHDAY_CAKE.CreateEntry(ModAssets.IconBirthdayCakeSlice);
        PediaRegistry.RegisterIdentifiableMapping(PediaDirector.Id.RESOURCES, Birthday.Id.SLICED_BIRTHDAY_CAKE);
        Birthday.Pedia.SLICED_BIRTHDAY_CAKE.LinkEntry(Birthday.Id.SLICED_BIRTHDAY_CAKE);
        
        PediaRegistry.SetPediaCategory(Birthday.Pedia.SLICED_BIRTHDAY_CAKE, PediaRegistry.PediaCategory.RESOURCES);

        // srml needs to have `.SetDescription` or whatever it was for the pedia translation fixed cause there's a typo
        // that makes descriptions not work
        
        TranslationPatcher.AddPediaTranslation("m.intro.sliced_birthday_cake",
            "A delectable treat, commonly found in the event of a slime birthday celebration!");
        TranslationPatcher.AddPediaTranslation("m.desc.sliced_birthday_cake", 
            "A slice of birthday cake can make any day! How could you not like cake? However, " +
            "Cake is not something you'd naturally find out in the Far, Far Range. Due to some strange phenomenon, " +
            "it appears out thin air in the event of a birthday celebration. " +
            "Unfortunately, this only applies to slimes. Get to cooking, rancher!");
        
        TranslationPatcher.AddPediaTranslation("m.resource_type.sliced_birthday_cake", "Special");
        TranslationPatcher.AddPediaTranslation("m.favored_by.sliced_birthday_cake", "(all except birthday)");
        TranslationPatcher.AddPediaTranslation("m.how_to_use.sliced_birthday_cake",
            "Birthday cake can't be planted in a garden, only fed to slimes.");
    }
    
    public static void CreateAndLoad()
    {
        // PLATE
        Prefab = MeshCut.CreateObject(Meshes.Get("Plate"), "specialSlicedBirthdayCake", typeof(BoxCollider), "Actor");
        Prefab.AddIdentifiableBase(Birthday.Id.SLICED_BIRTHDAY_CAKE, Vacuumable.Size.NORMAL);
        Prefab.AddDelaunchTrigger();

        var plateBase = new Material(Shader.Find("SR/Paintlight/Basic"))
        {
            name = Prefab.name + "Plate",
        };
        plateBase.SetTexture(primaryTex, BirthdayBundle.Textures.LoadAsset<Texture2D>("plate_tex"));

        Prefab.GetComponent<MeshRenderer>().sharedMaterial = plateBase;

        // CAKE / BASE
        GameObject cake = MeshCut.CreateObject(Meshes.Get("Base"), "cake_base", typeof(BoxCollider));
        cake.transform.SetParent(Prefab.transform);

        var cakeBase = new Material(Shader.Find("SR/Paintlight/Basic"))
        {
            name = Prefab.name + "Base"
        };
        cakeBase.SetTexture(primaryTex, BirthdayBundle.Textures.LoadAsset<Texture2D>("sliced_cake_base_tex"));

        cake.GetComponent<MeshRenderer>().sharedMaterial = cakeBase;

        // FROSTING
        GameObject frosting = MeshCut.CreateObject(Meshes.Get("Frosting"), "cake_frosting");
        frosting.transform.SetParent(cake.transform);

        var cakeFrosting = new Material(Shader.Find("SR/Paintlight/Basic"))
        {
            name = Prefab.name + "Frosting"
        };
        cakeFrosting.SetTexture(primaryTex, BirthdayBundle.Textures.LoadAsset<Texture2D>("sliced_cake_frosting_tex"));

        frosting.GetComponent<MeshRenderer>().sharedMaterial = cakeFrosting;

        // SPRINKLES
        GameObject sprinkles = MeshCut.CreateObject(Meshes.Get("Sprinkles"), "cake_sprinkles");
        sprinkles.transform.SetParent(cake.transform);

        var cakeSprinkles = new Material(Shader.Find("SR/Paintlight/Basic"))
        {
            name = Prefab.name + "Sprinkles",
        };
        cakeSprinkles.SetTexture(primaryTex, BirthdayBundle.Textures.LoadAsset<Texture2D>("rainbow_tex"));

        sprinkles.GetComponent<MeshRenderer>().sharedMaterial = cakeSprinkles;

        //

        Birthday.SPECIAL_CLASS.Add(Birthday.Id.SLICED_BIRTHDAY_CAKE);
        Birthday.CAKE_CLASS.Add(Birthday.Id.SLICED_BIRTHDAY_CAKE);

        Birthday.Id.SLICED_BIRTHDAY_CAKE.RegisterToFoodGroup();

        Birthday.Id.SLICED_BIRTHDAY_CAKE.AddToAmmo();
        Birthday.Id.SLICED_BIRTHDAY_CAKE.RegisterVacDefinition(ModAssets.IconBirthdayCakeSlice,
            GenUtil.HexToColor("#F4E4F0"), "SlicedBirthdayCake");

        AmmoRegistry.RegisterAmmoPrefab(PlayerState.AmmoMode.DEFAULT, Prefab);
        LookupRegistry.RegisterIdentifiablePrefab(Prefab);
    }
}