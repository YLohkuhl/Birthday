using Birthday.Assets;
using HarmonyLib;

namespace Birthday.Harmony;

[HarmonyPatch(typeof(PopupElementsUI), nameof(PopupElementsUI.GetSprite))]
internal static class PatchPopupElementsUIGetSprite
{
    // ReSharper disable once InconsistentNaming
    public static bool Prefix(PlayerState.CoinsType coinsType, ref Sprite __result)
    {
        if (coinsType != Birthday.CoinsType.BIRTHDAY) return true;
        __result = ModAssets.IconBirthdayPartyHat;
        return false;
    }
}