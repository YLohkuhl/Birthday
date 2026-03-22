using System.Collections.Generic;
using System.Linq;
using Birthday.Mod.Behaviours.Slime;
using MonomiPark.SlimeRancher.DataModel;
// ReSharper disable MemberCanBePrivate.Global

namespace Birthday.Mod;

public static class GlobalBirthdayDatabase
{
    public class BirthdayData(
        long actorId,
        double cooldown,
        bool pending = false,
        bool linked = false)
    {
        public long ActorId { get; } = actorId;
        public double Cooldown { get; set; } = cooldown;
        public Identifiable Identifiable { get; set; }
        public bool Pending { get; set; } = pending;
        public bool Linked { get; set; } = linked;
    }

    public const float MIN_BIRTHDAY_COOLDOWN = 24;
    public const float MAX_BIRTHDAY_COOLDOWN = 24 * 3;
    
    public static Dictionary<long, BirthdayData> Database { get; } = new();
    
    public static double CreateCooldown() =>
        SceneContext.Instance.TimeDirector.HoursFromNowOrStart(Random.Range(MIN_BIRTHDAY_COOLDOWN,
            MAX_BIRTHDAY_COOLDOWN));

    public static bool GetLinked(long actorId)
    {
        Database.TryGetValue(actorId, out BirthdayData data);
        return data is { Linked: true };
    }

    public static void SetLinked(long actorId, bool value) => Database[actorId].Linked = value;

    // public static bool GetPending(long actorId)
    // {
    //     Database.TryGetValue(actorId, out BirthdayData data);
    //     return data is { Pending: true };
    // }
    //
    // public static void SetPending(long actorId, bool value) => Database[actorId].Pending = value;
    
    public static BirthdayData GetData(long actorId) => Database.Get(actorId);

    public static void AddData(BirthdayData data, Identifiable ident = null)
    {
        if (!ident || ident.id == Birthday.Id.BIRTHDAY_SLIME) return;
        data.Identifiable = ident;
        Database.AddIfDoesNotContain(data.ActorId, data);
    }
    
    public static void LoadData(IEnumerable<BirthdayData> data)
    {
        foreach (var d in data)
            AddData(d);
    }
    
    public static void ValidateData(bool onlyRemove = false)
    {
        GameModel gameModel = SceneContext.Instance.GameModel;
        
        foreach (var id in Database.Keys.ToList().Where(id => gameModel.actors.Get(id).IsNull()))
        {
            BirthdayConsole.LogWarning($"[{id}] is no longer available. Data removed.");
            Database.Remove(id);
        }

        if (onlyRemove) return;
        
        foreach (long id in Database.Keys.ToList())
        {
            var identifiable = gameModel.actors.Get(id).transform?.GetComponent<Identifiable>();
            
            if (!identifiable)
            {
                Database.Remove(id);
                continue;
            }

            Database[id].Identifiable = identifiable;
            
            if (!Database[id].Pending) 
                continue;
            
            identifiable.gameObject.AddComponent<SlimePendingBirthday>().Setup(Database[id]);
        }
    }
}