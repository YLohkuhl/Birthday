using System;
using System.Collections.Generic;
using System.Linq;

namespace AssetsLib;

public static class MeshUtils
{
    public static void GenerateBoneData(
        SlimeAppearanceApplicator slimePrefab,
        SlimeAppearanceObject bodyApp,
        float jiggleAmount = 1f,
        float scale = 1f,
        params SlimeAppearanceObject[] appearanceObjects)
    {
        MeshUtils.GenerateBoneData(slimePrefab, bodyApp, jiggleAmount, scale, (Mesh[])null, appearanceObjects);
    }

    public static void GenerateBoneData(
        SlimeAppearanceApplicator slimePrefab,
        SlimeAppearanceObject bodyApp,
        float jiggleAmount = 1f,
        float scale = 1f,
        Mesh[] AdditionalMesh = null,
        params SlimeAppearanceObject[] appearanceObjects)
    {
        if (!(bool)(UnityEngine.Object)slimePrefab)
            throw new ArgumentNullException(nameof(slimePrefab));
        if (!(bool)(UnityEngine.Object)bodyApp)
            throw new ArgumentNullException(nameof(bodyApp));
        if (AdditionalMesh == null)
            AdditionalMesh = new Mesh[0];
        if (appearanceObjects == null)
            appearanceObjects = new SlimeAppearanceObject[0];
        Mesh sharedMesh = bodyApp.GetComponent<SkinnedMeshRenderer>().sharedMesh;
        bodyApp.AttachedBones = new SlimeAppearance.SlimeBone[7]
        {
            SlimeAppearance.SlimeBone.Slime,
            SlimeAppearance.SlimeBone.JiggleRight,
            SlimeAppearance.SlimeBone.JiggleLeft,
            SlimeAppearance.SlimeBone.JiggleTop,
            SlimeAppearance.SlimeBone.JiggleBottom,
            SlimeAppearance.SlimeBone.JiggleFront,
            SlimeAppearance.SlimeBone.JiggleBack
        };
        foreach (SlimeAppearanceObject appearanceObject in appearanceObjects)
        {
            if (!(bool)(UnityEngine.Object)appearanceObject)
                throw new NullReferenceException("One or more of the SlimeAppearanceObjects are null");
            appearanceObject.AttachedBones = bodyApp.AttachedBones;
        }

        Vector3[] vertices1 = sharedMesh.vertices;
        Vector3 vector3_1 = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
        Vector3 vector3_2 = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        Vector3 zero = Vector3.zero;
        for (int index = 0; index < vertices1.Length; ++index)
        {
            zero += vertices1[index];
            if ((double)vertices1[index].x > (double)vector3_1.x)
                vector3_1.x = vertices1[index].x;
            if ((double)vertices1[index].x < (double)vector3_2.x)
                vector3_2.x = vertices1[index].x;
            if ((double)vertices1[index].y > (double)vector3_1.y)
                vector3_1.y = vertices1[index].y;
            if ((double)vertices1[index].y < (double)vector3_2.y)
                vector3_2.y = vertices1[index].y;
            if ((double)vertices1[index].z > (double)vector3_1.z)
                vector3_1.z = vertices1[index].z;
            if ((double)vertices1[index].z < (double)vector3_2.z)
                vector3_2.z = vertices1[index].z;
        }

        Vector3 vector3_3 = zero / (float)vertices1.Length;
        float num1 = 0.0f;
        foreach (Vector3 vector3_4 in vertices1)
            num1 += (vector3_4 - vector3_3).magnitude;
        float num2 = num1 / (float)vertices1.Length;
        List<Mesh> meshList = new List<Mesh>() { sharedMesh };
        foreach (SlimeAppearanceObject appearanceObject in appearanceObjects)
        {
            if ((bool)(UnityEngine.Object)appearanceObject.GetComponent<SkinnedMeshRenderer>())
                meshList.Add(appearanceObject.GetComponent<SkinnedMeshRenderer>().sharedMesh);
            else
                Debug.LogWarning(
                    (object)
                    "One of the SlimeAppearanceObjects provided to AssetsLib.MeshUtils.GenerateBoneData does not use a SkinnedMeshRenderer");
        }

        meshList.AddRange((IEnumerable<Mesh>)AdditionalMesh);
        foreach (Mesh mesh in meshList)
        {
            if (!(bool)(UnityEngine.Object)mesh)
            {
                Debug.LogWarning((object)"One of the Meshes provided to AssetsLib.MeshUtils.GenerateBoneData is null");
            }
            else
            {
                Vector3[] vertices2 = mesh.vertices;
                BoneWeight[] boneWeightArray = new BoneWeight[vertices2.Length];
                for (int index = 0; index < vertices2.Length; ++index)
                {
                    Vector3 scale1 = vertices2[index] - vector3_3;
                    float num3 =
                        Mathf.Clamp01((float)(((double)scale1.magnitude - (double)num2 / 4.0) / ((double)num2 / 2.0)) *
                                      jiggleAmount);
                    boneWeightArray[index] = new BoneWeight();
                    if ((double)num3 == 0.0)
                    {
                        boneWeightArray[index].weight0 = 1f;
                    }
                    else
                    {
                        boneWeightArray[index].weight0 = 1f - num3;
                        boneWeightArray[index].boneIndex1 = (double)scale1.x >= 0.0 ? 1 : 2;
                        boneWeightArray[index].boneIndex2 = (double)scale1.y >= 0.0 ? 3 : 4;
                        boneWeightArray[index].boneIndex3 = (double)scale1.z >= 0.0 ? 5 : 6;
                        Vector3 vector3_5 = scale1.Multiply(scale1).Multiply(scale1).Abs();
                        float num4 = ((IEnumerable<float>)vector3_5.ToArray()).Sum();
                        boneWeightArray[index].weight1 = vector3_5.x / num4 * num3;
                        boneWeightArray[index].weight2 = vector3_5.y / num4 * num3;
                        boneWeightArray[index].weight3 = vector3_5.z / num4 * num3;
                    }

                    boneWeightArray[index].weight0 *= scale;
                    boneWeightArray[index].weight1 *= scale;
                    boneWeightArray[index].weight2 *= scale;
                    boneWeightArray[index].weight3 *= scale;
                }

                mesh.boneWeights = boneWeightArray;
                Matrix4x4[] matrix4x4Array = new Matrix4x4[bodyApp.AttachedBones.Length];
                for (int i = 0; i < bodyApp.AttachedBones.Length; i++)
                    matrix4x4Array[i] =
                        ((IEnumerable<SlimeAppearanceApplicator.BoneMapping>)slimePrefab.Bones)
                        .First<SlimeAppearanceApplicator.BoneMapping>(
                            (Func<SlimeAppearanceApplicator.BoneMapping, bool>)(x =>
                                x.Bone == bodyApp.AttachedBones[i])).BoneObject.transform.worldToLocalMatrix *
                        ((IEnumerable<SlimeAppearanceApplicator.BoneMapping>)slimePrefab.Bones)
                        .First<SlimeAppearanceApplicator.BoneMapping>(
                            (Func<SlimeAppearanceApplicator.BoneMapping, bool>)(x =>
                                x.Bone == SlimeAppearance.SlimeBone.Root)).BoneObject.transform.localToWorldMatrix;
                mesh.bindposes = matrix4x4Array;
            }
        }
    }
    
    public static Vector3 Multiply(this Vector3 value, float x, float y, float z)
    {
        return new Vector3(value.x * x, value.y * y, value.z * z);
    }
    
    public static Vector3 Multiply(this Vector3 value, Vector3 scale)
    {
        return value.Multiply(scale.x, scale.y, scale.z);
    }
    
    public static Vector3 Abs(this Vector3 value)
    {
        return new Vector3(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));
    }
    
    public static float[] ToArray(this Vector3 value)
    {
        return new float[3]{ value.x, value.y, value.z };
    }
}