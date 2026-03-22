using Birthday.Assets.Bundles;
using ShortcutLib.Utils.Extensions;

namespace Birthday.Assets;

public static class ModAssets
{
    public static Sprite IconSlimeBirthday { get; private set; }
    public static Sprite IconPlortWishful { get; private set; }
    public static Sprite IconBirthdayPartyHat { get; private set; }
    public static Sprite IconBirthdayCakeSlice { get; private set; }
    
    public static void LoadAssets()
    {
        // BirthdayBundle.Models.LoadAllAssets();
        // BirthdayBundle.Textures.LoadAllAssets();
        // BirthdayBundle.Icons.LoadAllAssets();

        IconSlimeBirthday = BirthdayBundle.Icons.LoadAsset<Texture2D>("iconSlimeBirthday").ToSprite();
        IconPlortWishful = BirthdayBundle.Icons.LoadAsset<Texture2D>("iconPlortWishful").ToSprite();
        IconBirthdayPartyHat = BirthdayBundle.Icons.LoadAsset<Texture2D>("iconBirthdayPartyHat").ToSprite();
        IconBirthdayCakeSlice = BirthdayBundle.Icons.LoadAsset<Texture2D>("iconBirthdayCakeSlice").ToSprite();
    }
}