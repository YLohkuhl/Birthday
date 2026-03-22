using System;
using System.Collections.Generic;
using ShortcutLib.SR;

namespace ShortcutLib.Utils.Classes;

/// <summary>
/// Represents a plort instance created through <see cref="ShortcutLib"/>.
/// Typically produced by calling <see cref="SlimeCut.CreateBasePlort"/>.
/// </summary>
/// <param name="id">A unique enum identifier for an <see cref="Identifiable"/>, typically typed as <see cref="Identifiable.Id"/>.</param>
/// <param name="name">The full name of the plort, this is automatically translated in-game.</param>
/// <param name="icon">A <see cref="Sprite"/> icon to visually represent the plort with in-game UI.</param>
/// <param name="baseValue">The overall base value of the plort, this doesn't change.</param>
/// <param name="fullSaturation">The full saturation of the plort, this does control how drastically your plort value changes in the market.</param>
/// <param name="prefab">The <see cref="GameObject"/> prefab of the -plort, automatically created along with the built-in method(s) for producing <see cref="BasePlort"/>.</param>
/// <param name="colorPalette">A basic <see cref="ColorPalette"/> for the plort, considered to be utility for having easy access to the colors.</param>
/// <param name="behaviours">Optional <see cref="MonoBehaviour"/> types to iterate through, and automatically add for custom-made behaviours.</param>
public class BasePlort(
    Identifiable.Id id,
    string name,
    Sprite icon,
    float baseValue,
    float fullSaturation,
    GameObject prefab,
    ColorPalette colorPalette,
    Type[] behaviours = null)
{
    public Identifiable.Id Id => id;

    public string Name => name;
    public Sprite Icon => icon;

    public float BaseValue => baseValue;
    public float FullSaturation => fullSaturation;
        
    public GameObject Prefab => prefab;
    public ColorPalette ColorPalette => colorPalette;
    
    public Type[] Behaviours => behaviours;
}

public class BaseStructure(
    Mesh mesh,
    GameObject prefab,
    SlimeAppearanceObject appearanceObject,
    bool ignoreLODIndex = true,
    Type[] behaviours = null)
{
    public class Bones(
        SlimeAppearance.SlimeBone root,
        SlimeAppearance.SlimeBone parent,
        SlimeAppearance.SlimeBone[] attached)
    {
        public SlimeAppearance.SlimeBone Root => root;
        public SlimeAppearance.SlimeBone Parent => parent;
        public SlimeAppearance.SlimeBone[] Attached => attached;
    }
    
    public Mesh Mesh => mesh;
        
    public GameObject Prefab => prefab;
    public SlimeAppearanceObject AppearanceObject => appearanceObject;
    public bool IgnoreLODIndex => ignoreLODIndex;
    
    public Type[] Behaviours => behaviours ?? [];
}

/// <summary>
/// Represents a slime instance created through <see cref="ShortcutLib"/>.
/// Typically produced by calling <see cref="SlimeCut.CreateBaseSlime"/>.
/// </summary>
/// <param name="id">A unique enum identifier for an <see cref="Identifiable"/>, typically typed as <see cref="Identifiable.Id"/>.</param>
/// <param name="name">The full name of the slime, this is automatically translated in-game.</param>
/// <param name="icon">A <see cref="Sprite"/> icon to visually represent the slime with in-game UI.</param>
/// <param name="definition">The <see cref="SlimeDefinition"/> of the slime, automatically created along with the built-in method(s) for producing <see cref="BaseSlime"/>.</param>
/// <param name="prefab">The <see cref="GameObject"/> prefab of the slime, automatically created along with the built-in method(s) for producing <see cref="BaseSlime"/>.</param>
/// <param name="appearance">The <see cref="SlimeAppearance"/> of the slime, automatically created along with the built-in method(s) for producing <see cref="BaseSlime"/>.</param>
/// <param name="colorPalette">A basic <see cref="ColorPalette"/> for the slime, considered to be utility for having easy access to the colors.</param>
/// <param name="behaviours">Optional <see cref="MonoBehaviour"/> types to iterate through, and automatically add for custom-made behaviours.</param>
/// <returns><see cref="BaseSlime"/></returns>
public class BaseSlime(
    Identifiable.Id id,
    string name,
    Sprite icon,
    SlimeDefinition definition,
    GameObject prefab,
    SlimeAppearance appearance,
    ColorPalette colorPalette,
    Type[] behaviours = null)
{
    /// <summary>
    /// General diet information for a <see cref="BaseSlime"/> created through <see cref="ShortcutLib"/>.
    /// </summary>
    /// <param name="foodGroups">An array of primary <see cref="SlimeEat.FoodGroup"/>s the slime will eat.</param>
    /// <param name="additionalFoods">An array of additional <see cref="Identifiable.Id"/>s the slime will eat, this could be nearly anything that is considered an identifiable.</param>
    /// <param name="favorites">An array of favorite <see cref="Identifiable.Id"/>s, eating a favorite food typically produces more than one plort.</param>
    /// <param name="produces">An array of produced <see cref="Identifiable.Id"/>s, typically set to their own plort, but can be anything else as well.</param>
    /// <param name="favoriteProductionCount">The amount that is produced after eating any of their favorites. Typically set to 2, however, largos have it set to 4.</param>
    /// <returns><see cref="BaseSlime.Diet"/></returns>
    public class Diet(
        SlimeEat.FoodGroup[] foodGroups,
        Identifiable.Id[] additionalFoods,
        Identifiable.Id[] favorites,
        Identifiable.Id[] produces,
        int favoriteProductionCount = 2)
    {
        public SlimeEat.FoodGroup[] FoodGroups => foodGroups;
        public Identifiable.Id[] AdditionalFoods => additionalFoods;
        public Identifiable.Id[] Favorites => favorites;
        public Identifiable.Id[] Produces => produces;

        public int FavoriteProductionCount => favoriteProductionCount;

        public static Diet CreateFromDiet(SlimeDiet diet) =>
            new(diet.MajorFoodGroups, diet.AdditionalFoods, diet.Favorites, diet.Produces);
    }
    
    public Identifiable.Id Id => id;

    public string Name => name;
    public Sprite Icon => icon;

    public SlimeDefinition Definition => definition;
    public GameObject Prefab => prefab;
    public SlimeAppearance Appearance => appearance;

    public ColorPalette ColorPalette => colorPalette;
    public Type[] Behaviours => behaviours ?? [];
}
