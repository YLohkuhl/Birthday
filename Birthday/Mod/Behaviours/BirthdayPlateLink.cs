// using System;
// using Birthday.Mod.Resources;
// using MonomiPark.SlimeRancher.Regions;
// using ShortcutLib.Utils;
// using SRML.SR.SaveSystem;
// using SRML.SR.SaveSystem.Data;
//
// namespace Birthday.Mod.Behaviours;
//
// public class BirthdayPlateLink : SRBehaviour, ExtendedData.Participant
// {
//     public class BoundedActivator : UIActivator
//     {
//         public BirthdayPlateLink link;
//         public GameObject bounded;
//
//         public override bool CanActivate() => bounded != null;
//
//         public override GameObject Activate()
//         {
//             var temp = bounded;
//             link.UnboundFromThyPlate(bounded);
//             SpawnAndPlayFX(link.boundFX, temp.transform.position, link.boundFX.transform.rotation).SetActive(true);
//             return null;
//         }
//     }
//
//     public GameObject boundFX;
//
//     private BoundedActivator _activator;
//     private bool _isBounded;
//
//     public void Awake()
//     {
//         boundFX = AssetUtil.GetPrefab("FX Stars");
//         
//         _activator = gameObject.AddComponent<BoundedActivator>();
//         _activator.link = this;
//         
//         Debug.Log(_isBounded);
//         if (!_isBounded) return;
//         InstantiateActor(BirthdayCake.Prefab, RegionRegistry.RegionSetId.UNSET, transform.position, Quaternion.identity);
//     }
//
//     public void Update()
//     {
//         if (!_activator.bounded) return;
//         
//         if (_activator.bounded.transform.localScale != Vector3.one)
//             _activator.bounded.transform.localScale = Vector3.one;
//         
//         if (_activator.bounded.transform.localPosition != Vector3.zero)
//             _activator.bounded.transform.localPosition = Vector3.zero;
//     }
//
//     public void ReadData(CompoundDataPiece piece) => _isBounded = piece.GetValue<bool>("isBounded");
//
//     public void WriteData(CompoundDataPiece piece) => piece.SetPiece("isBounded", _activator.bounded != null);
//
//     public void OnCollisionEnter(Collision other)
//     {
//         GameObject obj = other.gameObject;
//
//         if (_activator.bounded != null) return;
//         if (!Birthday.IsCake(Identifiable.GetId(obj))) return;
//         if (obj.transform.parent != null && obj.transform.parent.GetComponent<BirthdayPlateLink>()) return;
//
//         BoundToThyPlate(obj);
//         SpawnAndPlayFX(boundFX, obj.transform.position, boundFX.transform.rotation).SetActive(true);
//     }
//
//     public void DisableEnableNecessaryComponents(GameObject gameObj, bool val)
//     {
//         DestroyAddComponent<Rigidbody>(gameObj, val);
//         gameObj.GetComponent<Identifiable>().enabled = val;
//         
//         var vacuumable = gameObj.GetComponent<Vacuumable>();
//         vacuumable.enabled = val;
//         vacuumable.body = gameObj.GetComponent<Rigidbody>();
//         return;
//
//         T DestroyAddComponent<T>(GameObject g, bool v) where T : Component
//         {
//             if (v)
//                 return g.AddComponent<T>();
//             Destroy(g.GetComponent<T>());
//             return null;
//         }
//     }
//
//     public void BoundToThyPlate(GameObject gameObj)
//     {
//         gameObj.transform.SetParent(transform);
//         gameObj.transform.localPosition = Vector3.zero;
//         gameObj.transform.localRotation = Quaternion.identity;
//         DisableEnableNecessaryComponents(gameObj, false);
//         
//         _activator.bounded = gameObj;
//         _isBounded = true;
//     }
//
//     public void UnboundFromThyPlate(GameObject gameObj)
//     {
//         gameObj.transform.SetParent(null);
//         gameObj.transform.position = transform.position + Vector3.right * 1.5f;
//         DisableEnableNecessaryComponents(gameObj, true);
//         
//         _activator.bounded = null;
//         _isBounded = false;
//     }
// }