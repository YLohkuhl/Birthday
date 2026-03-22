using System.Collections.Generic;

namespace ShortcutLib.Utils.Classes;

/// <summary>
/// A basic <see cref="ColorPalette"/>.
/// You can utilize it to store, and organize colors easily. Extensions and/or methods may also make use of it.
/// </summary>
/// <param name="top">The <c>_TopColor</c> property of a material, it has a common usage.</param>
/// <param name="middle">The <c>_MiddleColor</c> property of a material, it has a common usage.</param>
/// <param name="bottom">The <c>_BottomColor</c> property of a material, it has a common usage.</param>
/// <param name="ammo">The color of the ammo slot for an <see cref="Identifiable"/> inside the VacPack.</param>
/// <param name="freeSpace">Optional <see cref="Dictionary{TKey,TValue}"/> of additional colors, findable by key.</param>
/// <returns><see cref="ColorPalette"/></returns>
public class ColorPalette(
    Color top = default,
    Color middle = default,
    Color bottom = default,
    Color ammo = default,
    Dictionary<string, Color> freeSpace = null)
{
    public Color Top { get; } = top;
    public Color Middle { get; } = middle;
    public Color Bottom { get; } = bottom;
    
    public Color Ammo { get; } = ammo;
    
    private Dictionary<string, Color> FreeSpace { get; } = freeSpace;
}