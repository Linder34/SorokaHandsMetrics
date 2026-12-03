using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Read-only import check; never changes or saves the user's open scene.
[InitializeOnLoad]
public static class BalloonAssetValidation {
    static BalloonAssetValidation() { EditorApplication.delayCall += ValidateOnce; }
    private static void ValidateOnce() {
        if (SessionState.GetBool("SorokaBalloon.Validated.v1", false)) return;
        if (ValidateAssets()) SessionState.SetBool("SorokaBalloon.Validated.v1", true);
    }
    [MenuItem("Soroka/Balloon/Validate Assets")]
    public static void ValidateFromMenu() { ValidateAssets(); }
    private static bool ValidateAssets() {
        const string path = "Assets/SorokaBalloon/RealisticBalloon.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogError("SOROKA_BALLOON_VALIDATION_FAILED: prefab did not import."); return false; }
        try {
            if (prefab.GetComponent<BalloonPop>() == null || prefab.GetComponent<Stage1TouchDisappear>() == null)
                throw new Exception("Missing interaction component");
            var filters = prefab.GetComponentsInChildren<MeshFilter>(true);
            if (filters.Length != 15) throw new Exception("Expected 15 meshes");
            int intactTriangles = 0;
            foreach (var filter in filters) {
                var mesh = filter.sharedMesh;
                if (mesh == null || mesh.vertexCount == 0 || mesh.triangles.Length == 0)
                    throw new Exception("Empty mesh: " + filter.name);
                if (mesh.normals.Length != mesh.vertexCount || mesh.normals.Any(n => n.sqrMagnitude < .5f))
                    throw new Exception("Invalid normals: " + filter.name);
                if (filter.transform.parent.name == "Intact") intactTriangles += mesh.triangles.Length / 3;
                var material = filter.GetComponent<Renderer>().sharedMaterial;
                if (material == null || material.shader == null || material.shader.name != "Standard")
                    throw new Exception("Missing latex material: " + filter.name);
            }
            if (prefab.transform.Find("Fragments").gameObject.activeSelf)
                throw new Exception("Fragments must initially be hidden");
            if (Mathf.Abs(prefab.transform.Find("Intact/BalloonBody").GetComponent<MeshFilter>().sharedMesh.bounds.size.y - .375f) > .003f)
                throw new Exception("Unexpected balloon scale");
            Debug.Log("SOROKA_BALLOON_VALIDATION_OK: 15 meshes; " + intactTriangles + " intact triangles; material and prefab references valid.");
            return true;
        }
        catch (Exception e) { Debug.LogError("SOROKA_BALLOON_VALIDATION_FAILED: " + e.Message); return false; }
    }
}
