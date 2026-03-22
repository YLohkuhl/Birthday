using System;
using ShortcutLib.Utils.Extensions;

namespace ShortcutLib.SR;

public static class MeshCut
{
    /// <summary>
    /// Creates a mesh <see cref="GameObject"/> using a <see cref="MeshFilter"/>.
    /// </summary>
    /// <param name="mesh"></param>
    /// <param name="name"></param>
    /// <returns><see cref="GameObject"/></returns>
    public static GameObject CreateObject(Mesh mesh, string name)
    {
        GameObject obj = new GameObject(name);
        obj.Prefabitize();
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        obj.AddComponent<MeshRenderer>();
        return obj;
    }

    public static GameObject CreateObject(Mesh mesh, string name, Type collider)
    {
        GameObject obj = CreateObject(mesh, name);
        obj.AddComponent(collider);
        return obj;
    }

    public static GameObject CreateObject(Mesh mesh, string name, Type collider, string layerName)
    {
        GameObject obj = CreateObject(mesh, name, collider);
        obj.SetLayerMask(layerName);
        return obj;
    }

    /// <summary>
    /// Creates a mesh <see cref="GameObject"/> using a <see cref="SkinnedMeshRenderer"/>.
    /// </summary>
    /// <param name="mesh"></param>
    /// <param name="name"></param>
    /// <returns><see cref="GameObject"/></returns>
    public static GameObject CreateSkinnedObject(Mesh mesh, string name)
    {
        GameObject obj = new GameObject(name);
        obj.Prefabitize();
        obj.AddComponent<SkinnedMeshRenderer>().sharedMesh = mesh;
        return obj;
    }
}