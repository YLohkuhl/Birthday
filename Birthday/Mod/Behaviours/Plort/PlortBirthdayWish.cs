using System;
using System.Collections.Generic;
using DG.Tweening;
using MonomiPark.SlimeRancher.Regions;
using ShortcutLib.Utils;
using Random = UnityEngine.Random;

namespace Birthday.Mod.Behaviours.Plort;

public class PlortBirthdayWish : SRBehaviour
{
    public class WishActivator : UIActivator
     {
         public PlortBirthdayWish behaviour;

         private bool _wished;
         
         public override bool CanActivate() => !_wished;

         public override GameObject Activate()
         {
             _wished = true;
             behaviour.DoAnimation();
             return null;
         }
     }

    public static Dictionary<Identifiable.Id, float> WishProbabilityDrops { get; } = new()
    {
        { Identifiable.Id.GOLD_SLIME, 0.001f},
        { Identifiable.Id.GINGER_VEGGIE, 0.005f },
        { Identifiable.Id.LUCKY_SLIME, 0.01f },
        { Identifiable.Id.GOLD_PLORT, 0.03f },
        { Identifiable.Id.STRANGE_DIAMOND_CRAFT, 0.08f }
    };

    public const Identifiable.Id IF_DROP_IS_EMPTY = Identifiable.Id.STRANGE_DIAMOND_CRAFT;

    public const int MIN_FALLBACK_AMOUNT = 250;
    public const int MAX_FALLBACK_AMOUNT = 300;
    
    private WishActivator _activator;
    
    private GameObject _transformFX;
    private GameObject _sparklesFX;
    private GameObject _coinsFX;

    private Sequence _sequence;
    
    public void Awake()
    {
        _coinsFX = AssetUtil.GetResource<GameObject>("fxCoins");
        _sparklesFX = AssetUtil.GetResource<GameObject>("FX Sparkles");
        _transformFX = AssetUtil.GetPrefabAsset("FX Largo Transform");

        _activator = gameObject.AddComponent<WishActivator>();
        _activator.behaviour = this;
    }

    public void MakeAWish()
    {
        float rand = Randoms.SHARED.GetFloat(1);

        if (rand > 0.08f)
        {
            SceneContext.Instance.PlayerState.AddCurrency(
                Random.Range(MIN_FALLBACK_AMOUNT, MAX_FALLBACK_AMOUNT), Birthday.CoinsType.BIRTHDAY);
            
            SpawnAndPlayFX(_coinsFX, gameObject.transform.position, _coinsFX.transform.rotation);
            SpawnAndPlayFX(_sparklesFX, gameObject.transform.position, Quaternion.identity)
                .AddComponent<CFX_AutoDestructShuriken>();
            
            Destroyer.DestroyActor(gameObject, "PlortBirthdayWish.MakeAWish");
            return;
        }

        var pick = Randoms.SHARED.Pick(WishProbabilityDrops, IF_DROP_IS_EMPTY);
        InstantiateActor(pick.GetPrefab(), RegionRegistry.RegionSetId.UNSET, gameObject.transform.position,
            Quaternion.identity);
        
        SpawnAndPlayFX(_transformFX, gameObject.transform.position, Quaternion.identity);
        SpawnAndPlayFX(_sparklesFX, gameObject.transform.position, Quaternion.identity)
            .AddComponent<CFX_AutoDestructShuriken>();
        
        Destroyer.DestroyActor(gameObject, "PlortBirthdayWish.MakeAWish");
    }

    public void DoAnimation()
    {
        _sequence = DOTween.Sequence();
    
        float floatAmount = Random.Range(1f, 3f);
        
        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(startPos.x, startPos.y + floatAmount, startPos.z);
        
        _sequence.Append(transform.DOLocalRotateQuaternion(Quaternion.identity, 0.5f));
        _sequence.Join(transform.DOLocalMove(endPos, 0.5f));
        _sequence.Append(transform.DOLocalRotate(new Vector3(0f, 360f, 0f), 1, RotateMode.FastBeyond360));
        _sequence.OnComplete(MakeAWish);
        
        _sequence.Play();
    }
}