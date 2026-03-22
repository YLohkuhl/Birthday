using UnityEngine.Rendering;

namespace Birthday.Mod.Behaviours;

using UnityEngine;

// this may not work with mesh filters / renderers idk

public class InvertedHullOutline : MonoBehaviour
{
    public Material outlineMaterial;
    
    public float outlineWidth = 0.01f;

    private GameObject _outline;

    private MeshFilter _meshFilter;
    private SkinnedMeshRenderer _skinnedMeshRenderer;
    private Renderer _renderer;

    private bool _outlined;
    
    private void Awake()
    {
        _meshFilter = GetComponent<MeshFilter>();
        _skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
        _renderer = GetComponent<Renderer>();
    }
    
    private void Start()
    {
        var msh = _meshFilter ? _meshFilter.mesh : _skinnedMeshRenderer.sharedMesh;
        var mesh = Instantiate(msh);

        for (int m = 0; m < mesh.subMeshCount; m++)
        {
            int[] tris = mesh.GetTriangles(m);
            for (int i = 0; i < tris.Length; i += 3)
            {
                (tris[i], tris[i + 1]) = (tris[i + 1], tris[i]);
            }
            mesh.SetTriangles(tris, m);
        }

        var vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] += mesh.normals[i] * outlineWidth;
        mesh.vertices = vertices;

        _outline = new GameObject("Outline");
        _outline.transform.SetParent(transform);

        if (_meshFilter)
        {
            _outline.AddComponent<MeshFilter>().mesh = mesh;
            
            var renderer = _outline.AddComponent<MeshRenderer>();
            renderer.material = outlineMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }
        else
        {
            var skinned = _outline.AddComponent<SkinnedMeshRenderer>();
            skinned.sharedMesh = mesh;
            skinned.material = outlineMaterial;

            skinned.localBounds = _skinnedMeshRenderer.localBounds;
            skinned.rootBone = _skinnedMeshRenderer.rootBone;
            skinned.bones = _skinnedMeshRenderer.bones;

            skinned.shadowCastingMode = ShadowCastingMode.Off;
        }
        
        _outlined = true;
    }

    private void Update()
    {
        if (_renderer.isVisible)
        {
            if (_outline.gameObject.activeSelf) return;
            
            _outline.gameObject.SetActive(true);
            _outlined = true;

            return;
        }
        
        _outlined = false;
        _outline.gameObject.SetActive(false);
    }

    public bool Outlined() => _outlined;
    
    public void Setup(Material material, float width = 0.01f)
    {
        outlineMaterial = material;
        outlineWidth = width;
    }
}