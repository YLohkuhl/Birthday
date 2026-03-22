using System.Collections.Generic;
using Birthday.Assets;
using Birthday.Assets.Bundles;
using Birthday.Mod.Behaviours;
using Birthday.Mod.Behaviours.Plort;
using Birthday.Mod.Behaviours.Slime;
using HarmonyLib;
using ShortcutLib.Utils;
using ShortcutLib.Utils.Classes;
using ShortcutLib.Utils.Extensions;
using SRML.SR;
using SRML.SR.Translation;

namespace Birthday.Mod.Slimes;

public static class BirthdaySlime
{
    // private static readonly int stripeTexture = Shader.PropertyToID("_StripeTexture");
    private static readonly int primaryTex = Shader.PropertyToID("_PrimaryTex");

    private static Dictionary<string, ColorPalette> ColorPalettes { get; } = new()
    {
        {
            "SLIME", new ColorPalette(
                GenUtil.HexToColor("#F8D882"),
                GenUtil.HexToColor("#F882FF"),
                GenUtil.HexToColor("#8289FF"),
                GenUtil.HexToColor("#F8D882"))
        },
        {
            "PLORT", new ColorPalette(
                GenUtil.HexToColor("#8289FF"),
                GenUtil.HexToColor("#F882FF"),
                GenUtil.HexToColor("#F8D882"),
                GenUtil.HexToColor("#8289FF"))
        }
    };

    private static GameObject VisibleLink { get; set; }
    private static GameObject RadialTrigger { get; set; }

    public static GradientColorKey[][] VisualLinkColors { get; } =
    [
        [new GradientColorKey(Color.green, 0.0f)],
        [new GradientColorKey(Color.yellow, 0.0f)],
        [new GradientColorKey(Color.red, 0.0f)]
    ];

    public static GradientAlphaKey[] VisualLinkAlphas { get; } =
    [
        new(0.5f, 0.0f),
    ];

    public static BasePlort Plort { get; private set; }
    public static BaseSlime Slime { get; private set; }

    public static void PreLoad()
    {
        Birthday.Pedia.BIRTHDAY_SLIME.CreateEntry(ModAssets.IconSlimeBirthday);
        PediaRegistry.RegisterIdentifiableMapping(PediaDirector.Id.SLIMES, Birthday.Id.BIRTHDAY_SLIME);
        Birthday.Pedia.BIRTHDAY_SLIME.LinkEntry(Birthday.Id.BIRTHDAY_SLIME);
        
        PediaRegistry.SetPediaCategory(Birthday.Pedia.BIRTHDAY_SLIME, PediaRegistry.PediaCategory.SLIMES);
        new SlimePediaEntryTranslation(Birthday.Pedia.BIRTHDAY_SLIME)
            // .SetTitleTranslation("Birthday Slime")
            .SetIntroTranslation("The embodiment of staying in the moment of the celebration, keeping up that happy mood! Even on a bad Monday.")
            .SetDietTranslation("Fruit")
            .SetFavoriteTranslation("Cuberry")
            
            .SetSlimeologyTranslation("With time, and patience, you may just be able to encounter the exceptionally rare slime that'll keep you feeling cheery! " +
                                      "Birthday slimes have the habit of occasionally dropping in on the party, only ever sighted in the event of a birthday celebration of a slime. " +
                                      "As it is questionable to why slimes have their birthday naturally celebrated, " +
                                      "it is theorized that these slimes are in someway connected to the occurrences of these events.")
            
            .SetRisksTranslation("Birthday slimes do not pose any risk to a rancher, but rather benefits! As from monitoring in the ranch, these slimes normally do not eat" +
                                 "because of their self-emotional-stabilization. When they do eat, they can produce a plort that may just be worth the wait. " +
                                 "Birthday slimes also love to support their fellow peers, simulating their own happiness! " +
                                 "It's strange to say, but this is a slime you'd like to keep around others, regardless of the type!")
            
            .SetPlortonomicsTranslation("The plort that this slime produces is the strangest thing about it, strange enough. " +
                                        "They've also been titled differently from their slime counterpart, as to feeling more fitting. " +
                                        "Wishful plorts are not like any other plort, as they do not share few most notable traits. " +
                                        "As of writing this, the plort market will not accept their deposit. So scientists have had to go to the Far, Far Range to experiment with them. " +
                                        "It is theorized that a wishful plort would grant the wish of it's producer. " +
                                        "If a rancher could learn how to activate the true power of these plorts, they could find great fortune.");
    }
    
    public static void CreateAndLoad()
    {
        VisibleLink = new GameObject("VisualBirthdayLink", typeof(LineRenderer));
        VisibleLink.Prefabitize();

        LineRenderer line = VisibleLink.GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.3f;
        line.endWidth = 0.3f;

        line.material = new Material(Shader.Find("Sprites/Default"));
        line.colorGradient = new Gradient();

        RadialTrigger = new GameObject("LinkRadialTrigger", typeof(SphereCollider), typeof(SlimeBirthdayLink.LinkRadialTrigger));
        RadialTrigger.Prefabitize();
        RadialTrigger.transform.localScale *= 0.5f;

        SphereCollider collider = RadialTrigger.GetComponent<SphereCollider>();
        collider.radius = 10;
        collider.isTrigger = true;

        Plort_CreateAndLoad();
        Slime_CreateAndLoad();
    }

    private static void Plort_CreateAndLoad()
    {
        SlimeCut.CreateBasePlort(Identifiable.Id.PINK_PLORT, Birthday.Id.WISHFUL_PLORT, "Wishful Plort",
            ModAssets.IconPlortWishful, 0, 0, ColorPalettes["PLORT"], out BasePlort basePlort,
            [typeof(PlortBirthdayWish)]);

        Object.Instantiate(AssetUtil.GetResource<GameObject>("plortGold").transform.Find("Shine").gameObject,
            basePlort.Prefab.transform).transform.localScale = new Vector3(3, 3, 3);
        
        MeshRenderer renderer = basePlort.Prefab.GetComponent<MeshRenderer>();
        
        Material plortBase = renderer.material.Instantiate();
        plortBase.name = basePlort.Prefab.name + "Base";
        plortBase.SetColors(ColorPalettes["PLORT"]);
        renderer.material = plortBase;
        
        //
        
        Plort = basePlort;
    }

    private static void Slime_CreateAndLoad()
    {
        // >>> Definition / Prefab <<<
        
        BaseSlime.Diet diet = new BaseSlime.Diet(
            [SlimeEat.FoodGroup.FRUIT],
            [],
            [Identifiable.Id.CUBERRY_FRUIT],
            [Birthday.Id.WISHFUL_PLORT]);

        SlimeCut.CreateBaseSlime(Identifiable.Id.PINK_SLIME, Birthday.Id.BIRTHDAY_SLIME, "Birthday Slime",
            ModAssets.IconSlimeBirthday, diet, ColorPalettes["SLIME"], out BaseSlime baseSlime, 
            [typeof(SlimeBirthdayLink), typeof(SlimeEmotionalRegulation)]);
        
        Object.Instantiate(VisibleLink, baseSlime.Prefab.transform);
        Object.Instantiate(RadialTrigger, baseSlime.Prefab.transform);
        
        // >>> Appearance <<<
        
        Material material = AssetUtil.GetResource<SlimeAppearance>("PinkNormal").Structures[0].DefaultMaterials[0].Instantiate();
        material.name = baseSlime.Prefab.name + "Base";
        // material.SetTexture(stripeTexture, BirthdayBundle.Textures.LoadAsset<Texture2D>("birthday_stripes"));
        material.SetColors(ColorPalettes["SLIME"]);

        baseSlime.Appearance.Structures[0].DefaultMaterials[0] = material;

        SlimeFace face = baseSlime.Appearance.Face;
        for (int i = 0; i < face.ExpressionFaces.Length; i++)
        {
            Material eyes = face.ExpressionFaces[i].Eyes;
            Material mouth = face.ExpressionFaces[i].Mouth;
            
            if (eyes)
            {
                eyes.SetColor("_EyeRed", ColorPalettes["SLIME"].Bottom);
                eyes.SetColor("_EyeGreen", Color.black);
                eyes.SetColor("_EyeBlue", Color.black);
            }
            
            if (mouth)
            {
                mouth.SetColor("_MouthTop", ColorPalettes["SLIME"].Top);
                mouth.SetColor("_MouthMid", ColorPalettes["SLIME"].Middle);
                mouth.SetColor("_MouthBot", ColorPalettes["SLIME"].Bottom);
            }

            face.ExpressionFaces[i].Eyes = eyes;
            face.ExpressionFaces[i].Mouth = mouth;
        }
        face.OnEnable();
        
        var outline = new Material(Shader.Find("SR/Paintlight/Basic"))
        {
            name = baseSlime.Prefab.name + "Outline"
        };
        outline.SetTexture(primaryTex, BirthdayBundle.Textures.LoadAsset<Texture2D>("birthday_gradient"));
        
        GameObject birthdayBody = Object.Instantiate(baseSlime.Appearance.Structures[0].Element.Prefabs[0].gameObject);
        birthdayBody.name = "slime_birthday";
        birthdayBody.Prefabitize();

        var skinned = birthdayBody.GetComponent<SkinnedMeshRenderer>();
        skinned.sharedMesh = Object.Instantiate(skinned.sharedMesh);
        skinned.sharedMesh.name = "slime_birthday";
        
        birthdayBody.AddComponent<InvertedHullOutline>().Setup(outline, 0.018f);

        var bodyElement = Object.Instantiate(AssetUtil.GetResource<SlimeAppearanceElement>("DefaultBody"));
        bodyElement.name = "BirthdayBody";
        bodyElement.Name = "Birthday Slime Body";

        bodyElement.Prefabs[0] = birthdayBody.GetComponent<SlimeAppearanceObject>(); 
        baseSlime.Appearance.Structures[0].Element = bodyElement;
        
        // >>> Structures <<<
        
        Material partyHat = new Material(Shader.Find("SR/Paintlight/Basic"))
        {
            name = baseSlime.Prefab.name + "PartyHat"
        };
        partyHat.SetTexture(primaryTex, BirthdayBundle.Textures.LoadAsset<Texture2D>("party_hat_tex"));
        
        BaseStructure.Bones bones = new BaseStructure.Bones(
            SlimeAppearance.SlimeBone.JiggleTop,
            SlimeAppearance.SlimeBone.None,
            [
                SlimeAppearance.SlimeBone.JiggleBack,
                SlimeAppearance.SlimeBone.JiggleBottom,
                SlimeAppearance.SlimeBone.JiggleFront,
                SlimeAppearance.SlimeBone.JiggleLeft,
                SlimeAppearance.SlimeBone.JiggleRight,
                SlimeAppearance.SlimeBone.JiggleTop,
            ]);
        
        SlimeCut.CreateBaseStructure(BirthdayBundle.Models.LoadAsset<Mesh>("birthday_party_hat"), "birthday_party_hat",
            RubberBoneEffect.RubberType.Slime, bones, true, true, out BaseStructure partyHatStructure);
        
        // partyHatStructure.Prefab.GetComponent<InvertedHullOutline>().Setup(partyHat, 0.008f);
        // partyHatStructure.Prefab.GetComponent<InvertedHullOutline>().outlineWidth = 0.01f;
        
        var hatElement = ScriptableObject.CreateInstance<SlimeAppearanceElement>();
        hatElement.name = "BirthdayPartyHat";
        hatElement.Name = "Birthday Party Hat";
        hatElement.Prefabs = [partyHatStructure.AppearanceObject];
        
        baseSlime.Appearance.Structures = baseSlime.Appearance.Structures.AddToArray(
            new SlimeAppearanceStructure(baseSlime.Appearance.Structures[0])
            {
                Element = hatElement,
                DefaultMaterials = [partyHat],
                SupportsFaces = false
            });

        var applicator = baseSlime.Prefab.GetComponent<SlimeAppearanceApplicator>();
        AssetsLib.MeshUtils.GenerateBoneData(applicator, baseSlime.Appearance.Structures[0].Element.Prefabs[0], 
            0.5f, 1, partyHatStructure.AppearanceObject);
        
        //

        Slime = baseSlime;
    }
}