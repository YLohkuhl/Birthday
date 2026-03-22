using System.Collections.Generic;
using SRML.Utils.Enum;
// ReSharper disable InconsistentNaming
// ReSharper disable UnassignedReadonlyField

#pragma warning disable 0649

namespace Birthday;

public static class Birthday
{
    public static readonly HashSet<Identifiable.Id> SPECIAL_CLASS = [];

    public static readonly HashSet<Identifiable.Id> CAKE_CLASS = [];
    
    [EnumHolder]
    public static class FoodGroup
    {
        public static readonly SlimeEat.FoodGroup SPECIAL;
    }
    
    [EnumHolder]
    public static class Id
    {
        public static readonly Identifiable.Id BIRTHDAY_SLIME;
        public static readonly Identifiable.Id WISHFUL_PLORT;

        // public static readonly Identifiable.Id PLATE;
        public static readonly Identifiable.Id SLICED_BIRTHDAY_CAKE;
    }

    // [EnumHolder]
    // public static class Largo
    // {
    //     public static readonly Identifiable.Id PINK_BIRTHDAY_LARGO;
    // }
    

    [EnumHolder]
    public static class Pedia
    {
        public static readonly PediaDirector.Id BIRTHDAY_SLIME;
        // public static readonly PediaDirector.Id WISHFUL_PLORT;

        // public static readonly PediaDirector.Id PLATE;
        public static readonly PediaDirector.Id SLICED_BIRTHDAY_CAKE;
    }

    [EnumHolder]
    public static class CoinsType
    {
        public static readonly PlayerState.CoinsType BIRTHDAY;
    }
    
    public static bool IsSpecial(Identifiable.Id id) => SPECIAL_CLASS.Contains(id);
    
    public static bool IsCake(Identifiable.Id id) => CAKE_CLASS.Contains(id);
}

#pragma warning restore 0649