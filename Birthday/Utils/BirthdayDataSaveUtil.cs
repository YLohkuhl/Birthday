using System.Linq;
using Birthday.Mod;
using SRML.SR.SaveSystem;
using SRML.SR.SaveSystem.Data;

namespace Birthday.Utils;

public static class BirthdayDataSaveUtil
{
    private const string DATA_KEY = "birthday-data";

    public static void RegisterDataSaveAndLoad()
    {
        SaveRegistry.RegisterWorldDataPreLoadDelegate(delegate(CompoundDataPiece data)
        {
            GlobalBirthdayDatabase.LoadData(data.GetCompoundPiece(DATA_KEY).DataList.Select(LoadDataPiece));
            // BirthdayConsole.Log("Loaded birthday data.");
        });
        SaveRegistry.RegisterWorldDataSaveDelegate(delegate(CompoundDataPiece data)
        {
            GlobalBirthdayDatabase.ValidateData(true);
            data.SetPiece(DATA_KEY, GlobalBirthdayDatabase.Database.Select(x => CreateDataPiece(x.Value)).ToHashSet());
            // BirthdayConsole.Log("Saved birthday data.");
        });
    }

    private static DataPiece CreateDataPiece(GlobalBirthdayDatabase.BirthdayData data)
    {
        CompoundDataPiece compound = new CompoundDataPiece(data.ActorId.ToString());
        compound.SetPiece("actorId", data.ActorId);
        compound.SetPiece("cooldown", data.Cooldown);
        compound.SetPiece("pending", data.Pending);
        compound.SetPiece("linked", data.Linked);
        // BirthdayConsole.Log($"Created data piece. ({data.ActorId})");
        return compound;
    }

    private static GlobalBirthdayDatabase.BirthdayData LoadDataPiece(DataPiece data)
    {
        CompoundDataPiece compound = data as CompoundDataPiece;
        // BirthdayConsole.Log($"Loaded data piece. ({compound.GetValue<long>("actorId")})");
        return compound.IsNull()
            ? null
            : new GlobalBirthdayDatabase.BirthdayData(
                compound.GetValue<long>("actorId"),
                compound.GetValue<double>("cooldown"),
                compound.GetValue<bool>("pending"),
                compound.GetValue<bool>("linked"));
    }
}