// using Birthday.Assets.Bundles;
// using Birthday.Mod.Behaviours;
// using ShortcutLib.Utils.Extensions;
// using SRML.SR;
//
// namespace Birthday.Mod.Resources;
//
// public static class Plate
// {
//     private static readonly int primaryTex = Shader.PropertyToID("_PrimaryTex");
//     
//     public static GameObject Prefab { get; private set; }
//     
//     public static void CreateAndLoad()
//     {
//         Mesh plate = BirthdayBundle.models.LoadAsset<Mesh>("plate");
//         
//         // PLATE
//         Prefab = MeshCut.CreateObject(plate, "itemPlate", typeof(BoxCollider), "Actor");
//         Prefab.AddIdentifiableBase(Birthday.Id.PLATE, Vacuumable.Size.NORMAL);
//         Prefab.AddDelaunchTrigger();
//
//         // Prefab.AddComponent<BirthdayPlateLink>();
//         
//         var plateBase = new Material(Shader.Find("SR/Paintlight/Basic"))
//         {
//             name = Prefab.name + "Base",
//         };
//         plateBase.SetTexture(primaryTex, BirthdayBundle.textures.LoadAsset<Texture2D>("plate_tex"));
//
//         Prefab.GetComponent<MeshRenderer>().sharedMaterial = plateBase;
//         
//         Birthday.Id.PLATE.AddToAmmo();
//         Birthday.Id.PLATE.RegisterVac(null, Color.black, "Plate");
//         
//         AmmoRegistry.RegisterAmmoPrefab(PlayerState.AmmoMode.DEFAULT, Prefab);
//         LookupRegistry.RegisterIdentifiablePrefab(Prefab);
//     }
// }