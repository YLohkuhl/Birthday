using System.Reflection;

namespace Birthday.Assets.Bundles;

internal static class BirthdayBundle
{
    public static AssetBundle Models { get; } = AssetBundle.LoadFromStream(Assembly.GetExecutingAssembly()
        .GetManifestResourceStream(typeof(EntryPoint), "Assets.Bundles.birthday_models"));

    public static AssetBundle Textures { get; } = AssetBundle.LoadFromStream(Assembly.GetExecutingAssembly()
        .GetManifestResourceStream(typeof(EntryPoint), "Assets.Bundles.birthday_textures"));
    
    public static AssetBundle Icons { get; } = AssetBundle.LoadFromStream(Assembly.GetExecutingAssembly()
        .GetManifestResourceStream(typeof(EntryPoint), "Assets.Bundles.birthday_icons"));
}