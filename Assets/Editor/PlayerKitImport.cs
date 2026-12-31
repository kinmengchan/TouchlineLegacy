using UnityEditor;
using UnityEngine;

// Preserve the source FBXs and authored No. 7. Mark its two white decals
// in the unused UV space so custom kits can hide them during skinning.
sealed class PlayerKitImport : AssetPostprocessor
{
    void OnPostprocessModel(GameObject root)
    {
        const string folder="Assets/_Project/Art/Resources/Match/";
        if(assetPath!=folder+"Glasswater07.fbx" && assetPath!=folder+"Sleeves07.fbx") return;
        var skin=root.GetComponentInChildren<SkinnedMeshRenderer>(true);
        var mesh=skin.sharedMesh;
        var vertices=mesh.vertices;
        var colors=mesh.colors32;
        var uv=mesh.uv;
        int shirt=0,shorts=0;
        for(int i=0;i<vertices.Length;i++)
        {
            var c=colors[i];
            if(c.r<250 || c.g<225 || c.b<195 || c.a<250) continue;
            float y=skin.transform.TransformPoint(vertices[i]).y;
            if(y>=1.065f && y<1.359f) shirt++;
            else if(y>.697f && y<.773f) shorts++;
            else continue;
            uv[i]=new Vector2(-2,0);
        }
        if(shirt==0 || shorts==0)
            Debug.LogError($"Missing shirt number decals in {assetPath} ({shirt}/{shorts})");
        mesh.uv=uv;
    }
}
