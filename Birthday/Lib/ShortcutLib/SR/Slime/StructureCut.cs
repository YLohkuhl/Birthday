using System;
using ShortcutLib.Utils.Classes;
// ReSharper disable InconsistentNaming

namespace ShortcutLib.SR;

public static partial class SlimeCut
{
    public static SlimeAppearanceStructure GetStructure(this SlimeDefinition slimeDefinition, int index,
        SlimeAppearance.AppearanceSaveSet saveSet = SlimeAppearance.AppearanceSaveSet.CLASSIC) =>
        new(slimeDefinition.GetAppearanceForSet(SlimeAppearance.AppearanceSaveSet.CLASSIC).Structures[index]);

    public static void CreateBaseStructure(Mesh mesh, string name, RubberBoneEffect.RubberType rubberType,
        BaseStructure.Bones bones, out BaseStructure baseStructure,
        bool skinnedMesh = true, Type[] behaviours = null)
    {
        GameObject prefab = skinnedMesh ? MeshCut.CreateSkinnedObject(mesh, name) : MeshCut.CreateObject(mesh, name);
        prefab.Prefabitize();

        SlimeAppearanceObject appearanceObject = prefab.AddComponent<SlimeAppearanceObject>();
        appearanceObject.RubberType = rubberType;
        appearanceObject.RootBone = bones.Root;
        appearanceObject.ParentBone = bones.Parent;
        appearanceObject.AttachedBones = bones.Attached;

        if (behaviours.IsNotNull())
            foreach (Type behaviour in behaviours)
                prefab.AddComponent(behaviour);

        baseStructure = new BaseStructure(mesh, prefab, appearanceObject, false, behaviours);
    }

    public static void CreateBaseStructure(Mesh mesh, string name, RubberBoneEffect.RubberType rubberType,
        BaseStructure.Bones bones, bool ignoreLODIndex, out BaseStructure baseStructure,
        bool skinnedMesh = true, Type[] behaviours = null)
    {
        CreateBaseStructure(mesh, name, rubberType, bones, out baseStructure, skinnedMesh, behaviours);
        baseStructure.AppearanceObject.IgnoreLODIndex = ignoreLODIndex;
    }

    public static void CreateBaseStructure(Mesh mesh, string name, RubberBoneEffect.RubberType rubberType,
        BaseStructure.Bones bones, bool ignoreLODIndex, bool attachRubberBoneEffect, out BaseStructure baseStructure,
        bool skinnedMesh = true, Type[] behaviours = null)
    {
        CreateBaseStructure(mesh, name, rubberType, bones, ignoreLODIndex, out baseStructure, skinnedMesh, behaviours);
        baseStructure.AppearanceObject.AttachRubberBoneEffect = attachRubberBoneEffect;
    }

    // public static SlimeAppearanceElement CreateStructureElement(string name, BaseStructure structure,
    //     SlimeAppearanceObject[] objectPrefabs, int structureNum, bool addToArray = true, bool supportFaces = false)
    // {
    //     if (addToArray)
    //     {
    //         slimeAppearance.Structures = slimeAppearance.Structures.AddToArray(slimeAppearance.Structures[0].Clone());
    //     }
    //
    //     SlimeAppearanceElement ObjectElement = ScriptableObject.CreateInstance<SlimeAppearanceElement>();
    //     slimeAppearance.Structures[structureNum].Element = ObjectElement;
    //     slimeAppearance.Structures[structureNum].Element.Name = elementName;
    //     slimeAppearance.Structures[structureNum].Element.Prefabs = objectPrefabs;
    //     slimeAppearance.Structures[structureNum].SupportsFaces = supportFaces;
    //
    //     return ObjectElement;
    // }
}