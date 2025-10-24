using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class BakeAllMeshesInChildren
{
    [MenuItem("GameObject/Bake All Meshes In Children")]
    static void BakeAll()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            Debug.LogWarning("Lütfen sahnede bir obje seç.");
            return;
        }

        SkinnedMeshRenderer[] skinnedMeshes = selected.GetComponentsInChildren<SkinnedMeshRenderer>();
        if (skinnedMeshes.Length == 0)
        {
            Debug.LogWarning("Hiç SkinnedMeshRenderer bulunamadı.");
            return;
        }

        string rootName = selected.name + "_Baked";
        GameObject rootObj = new GameObject(rootName);
        rootObj.transform.position = selected.transform.position;
        rootObj.transform.rotation = selected.transform.rotation;
        rootObj.transform.localScale = selected.transform.lossyScale;

        string folderPath = "Assets/BakedMeshes";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets", "BakedMeshes");
        }

        int index = 0;
        foreach (SkinnedMeshRenderer smr in skinnedMeshes)
        {
            Mesh bakedMesh = new Mesh();
            smr.BakeMesh(bakedMesh);
            bakedMesh.RecalculateNormals();
            bakedMesh.RecalculateTangents();
            bakedMesh.RecalculateBounds();

            string meshPath = $"{folderPath}/{rootName}_Part{index}.asset";
            AssetDatabase.CreateAsset(bakedMesh, meshPath);

            GameObject partObj = new GameObject(smr.name + "_Baked");
            partObj.transform.parent = rootObj.transform;
            partObj.transform.position = smr.transform.position;
            partObj.transform.rotation = smr.transform.rotation;
            partObj.transform.localScale = smr.transform.lossyScale;

            var mf = partObj.AddComponent<MeshFilter>();
            var mr = partObj.AddComponent<MeshRenderer>();
            mf.sharedMesh = bakedMesh;
            mr.sharedMaterials = smr.sharedMaterials;

            index++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string prefabPath = $"{folderPath}/{rootName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(rootObj, prefabPath);
        GameObject.DestroyImmediate(rootObj);

        Debug.Log("Tüm meshler bake edildi ve prefab olarak kaydedildi: " + prefabPath);
    }
}

