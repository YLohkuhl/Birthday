using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Birthday.Mod.Slimes;
using Birthday.Mod.Resources;
using Birthday.Mod.Behaviours.Slime;
using MonomiPark.SlimeRancher.Regions;
using ShortcutLib.Utils;
using SRML.SR.SaveSystem;
using SRML.SR.SaveSystem.Data;
using Random = UnityEngine.Random;
// ReSharper disable MemberCanBePrivate.Global

namespace Birthday.Mod.Behaviours;

public class GlobalBirthdaySpawner : SRBehaviour, ExtendedData.Participant
{
    // public const float PAUSE_TIME = 2;

    public const float BIRTHDAY_SPAWN_WEIGHT = 0.01f;
    
    public const float MIN_SPAWN_COOLDOWN = 2;
    public const float MAX_SPAWN_COOLDOWN = 3;

    // Approximately 
    
    public const int MIN_SPAWN_COUNT = 2;
    public const int MAX_SPAWN_COUNT = 3;
    
    public TimeDirector timeDir;

    public GameObject spawnFX;
    public GameObject cakeSpawnFX;
    public GameObject celebrateFX;

    public SECTR_AudioCue celebrationCue;

    private readonly Vector3[] _spawnOffsets = [Vector3.left, Vector3.right, Vector3.back];
    private double _nextSpawnTime;

    public void Awake()
    {
        timeDir = SceneContext.Instance.TimeDirector;

        spawnFX = AssetUtil.GetPrefabAsset("FX Slime Spawn");
        cakeSpawnFX = AssetUtil.GetPrefabAsset("FX Stars");
        celebrateFX = AssetUtil.GetPrefabAsset("FX Celebrate");

        celebrationCue = AssetUtil.GetResource<SECTR_AudioCue>("Achievement");

        _nextSpawnTime = timeDir.HoursFromNowOrStart(Random.Range(MIN_SPAWN_COOLDOWN, MAX_SPAWN_COOLDOWN));
    }

    public void Update()
    {
        if (!timeDir.HasReached(_nextSpawnTime) || _nextSpawnTime == 0) return;
        Spawn();
        _nextSpawnTime = timeDir.HoursFromNowOrStart(Random.Range(MIN_SPAWN_COOLDOWN, MAX_SPAWN_COOLDOWN));
    }

    public void ReadData(CompoundDataPiece piece) => _nextSpawnTime = piece.GetValue<double>("nextSpawnTime");

    public void WriteData(CompoundDataPiece piece) => piece.SetPiece("nextSpawnTime", _nextSpawnTime);

    // ReSharper disable Unity.PerformanceAnalysis
    public void Spawn()
    {
        Identifiable identifiable = Locate();
        if (identifiable.IsNull()) return;

        GameObject gameObj = identifiable.gameObject;

        var spawned = SpawnParty(gameObj);

        long actorId = identifiable.GetActorId();
        var data = GlobalBirthdayDatabase.GetData(actorId);
        
        if (!gameObj.activeSelf)
        {
            data.Pending = true;
            spawned.ForEach(x => x.SetActive(false));
            gameObj.AddComponent<SlimePendingBirthday>().Setup(data, spawned);
            return;
        }
        
        data.Cooldown = GlobalBirthdayDatabase.CreateCooldown();
        // If any FX spawns inactive
        spawned.ForEach(x =>
        {
            if (!x.activeSelf)
                x.SetActive(true);
        });
        CreateBirthdayActions().ForEach(x => x.Invoke(gameObj));
    }

    public List<Action<GameObject>> CreateBirthdayActions()
    {
        return
        [
            // ((GameObject x) => StartCoroutine(PauseThySlime(x))),
            ((GameObject x) =>
            {
                var emotions = x.GetComponent<SlimeEmotions>();
                emotions.Adjust(SlimeEmotions.Emotion.HUNGER, -0.5f);
                emotions.Adjust(SlimeEmotions.Emotion.AGITATION, -0.5f);
            }),
            ((GameObject x) => StartCoroutine(PlayCelebrationCue(x.transform.position)))
        ];
    }

    public List<GameObject> SpawnParty(GameObject gameObj)
    {
        var prefab = Identifiable.GetId(gameObj).GetPrefab();
        
        List<GameObject> spawned =
        [
            SpawnAndPlayFX(celebrateFX, gameObj.transform.position, celebrateFX.transform.rotation)
            // Celebration FX (Located Slime)
        ];

        var weights = CreateWeights();
        // Birthday Slimes + Spawn FX
        for (int i = 0; i < Random.Range(MIN_SPAWN_COUNT, MAX_SPAWN_COUNT); i++)
        {
            Vector3 offset = _spawnOffsets[i];
            var instance = SpawnActor(Randoms.SHARED.Pick(weights, prefab), offset);
            var fx = SpawnAndPlayFX(spawnFX, instance.transform.position, spawnFX.transform.rotation);
            spawned.AddRange([instance, fx]);
        }

        // Birthday Cake + Spawn FX
        var cake = SpawnActor(BirthdayCake.Prefab, gameObj.transform.forward);
        var cakeFx = SpawnAndPlayFX(cakeSpawnFX, cake.transform.position, cakeSpawnFX.transform.rotation);
        spawned.AddRange([cake, cakeFx]);

        // BirthdayConsole.Log($"({gameObj.name}) Birthday initiated! ({gameObj.transform.position})");
        return spawned;

        // Spawn actors with set offset
        GameObject SpawnActor(GameObject original, Vector3 offset)
        {
            var spawnPos = gameObj.transform.position + Vector3.up + offset * 2;
            var spawnRot = Quaternion.LookRotation(gameObj.transform.position - spawnPos);
            return InstantiateActor(original, RegionRegistry.RegionSetId.UNSET, spawnPos, spawnRot);
        }

        Dictionary<GameObject, float> CreateWeights()
        {
            return new Dictionary<GameObject, float>()
            {
                { prefab, 0.9f },
                { BirthdaySlime.Slime.Prefab, BIRTHDAY_SPAWN_WEIGHT }
            };
        }
    }

    // private static IEnumerator PauseThySlime(GameObject gameObj)
    // {
    //     gameObj.TryGetComponent(out SlimeRandomMove randomMove);
    //     randomMove.enabled = false;
    //     yield return new WaitForSeconds(PAUSE_TIME);
    //     randomMove.enabled = true;
    // }
    
    // ReSharper disable Unity.PerformanceAnalysis
    private IEnumerator PlayCelebrationCue(Vector3 position)
    {
        var source = new GameObject("byl_TempSource").AddComponent<SECTR_PointSource>();
        source.transform.position = position;
        source.Cue = celebrationCue;
        source.Loop = false;
        source.Play();
        
        yield return new WaitUntil(() => !source.IsPlaying);
        
        Destroy(source.gameObject);
    }

    private Identifiable Locate()
    {
        var where = GlobalBirthdayDatabase.Database.Values
            .Where(x =>
            {
                if (x.Identifiable == null) return false;
                if (!timeDir.HasReached(x.Cooldown)) return false;
                
                var member = x.Identifiable.GetComponent<RegionMember>();
                return !CellDirector.IsOnRanch(member) && !x.Linked;
            }).ToList();

        if (where.Count < 1)
            return null;

        int rand = Random.Range(0, where.Count);
        return where[rand]?.Identifiable?.id == Birthday.Id.BIRTHDAY_SLIME ? null : where[rand].Identifiable;
    }
}