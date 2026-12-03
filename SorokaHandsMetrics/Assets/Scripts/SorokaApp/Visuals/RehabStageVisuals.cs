using System;
using UnityEngine;

public static class RehabStageVisuals {
    private const string Folder="SorokaRealism/";
    public static void Environment(GameObject table,Transform basket) {
        if(table!=null)ApplySurface(table,Resources.Load<Material>(Folder+"TableWood"));
        if(basket!=null)ApplySurface(basket.gameObject,Resources.Load<Material>(Folder+"Rattan"));
    }
    private static void ApplySurface(GameObject root,Material material) {
        if(material==null)return;
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true)) {
            var renderer=filter.GetComponent<Renderer>();if(renderer==null || filter.sharedMesh==null)continue;
            var slots=renderer.sharedMaterials;
            for(int i=0;i<slots.Length;i++)slots[i]=material;
            renderer.sharedMaterials=slots;
            var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);
            block.SetVector("_Center",filter.sharedMesh.bounds.center);block.SetVector("_BoundsSize",filter.sharedMesh.bounds.size);
            renderer.SetPropertyBlock(block);
        }
    }
    public static void Fruit(GameObject target) {
        if(target==null || target.transform.Find("Soroka fruit visual")!=null)return;
        string kind=null;
        foreach(var name in new[]{"Apple","Pear","Orange","Banana"})
            if(target.name.IndexOf(name,StringComparison.OrdinalIgnoreCase)>=0){kind=name;break;}
        if(kind==null)return;
        var skin=Resources.Load<Mesh>(Folder+kind+"_Skin");var material=Resources.Load<Material>(Folder+kind);
        if(skin==null || material==null)return;
        MeshFilter old=null;Bounds oldBounds=new Bounds();float largest=0;
        foreach(var filter in target.GetComponentsInChildren<MeshFilter>(true)) {
            if(filter.sharedMesh==null || filter.GetComponent<Renderer>()==null)continue;
            Bounds world=WorldBounds(filter);
            if(world.size.sqrMagnitude>largest){largest=world.size.sqrMagnitude;old=filter;oldBounds=world;}
        }
        if(old==null)return;
        float scale=oldBounds.size.magnitude/Mathf.Max(.001f,skin.bounds.size.magnitude);
        var visual=new GameObject("Soroka fruit visual").transform;
        visual.SetParent(target.transform,false);visual.rotation=Quaternion.identity;
        var parentScale=target.transform.lossyScale;
        visual.localScale=new Vector3(scale/Mathf.Max(.0001f,Mathf.Abs(parentScale.x)),scale/Mathf.Max(.0001f,Mathf.Abs(parentScale.y)),scale/Mathf.Max(.0001f,Mathf.Abs(parentScale.z)));
        visual.position=oldBounds.center-skin.bounds.center*scale;
        // The authored grab shape and physics stay on the original object hierarchy.
        foreach(var renderer in target.GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
        MatchGrabSurfaces(target,visual,skin);
        Part(visual,kind+"_Skin",material);
        Part(visual,kind+"_Stem",Resources.Load<Material>(Folder+"Stem"));
        Part(visual,kind+"_StemTip",Resources.Load<Material>(Folder+"Stem"));
        Part(visual,kind+"_Leaf",Resources.Load<Material>(Folder+"Leaf"));
    }
    private static void MatchGrabSurfaces(GameObject target, Transform visual, Mesh skin) {
        var vertices=skin.vertices;
        foreach(var collider in target.GetComponentsInChildren<Collider>(true)) {
            var local=new Vector3[vertices.Length];
            var matrix=collider.transform.worldToLocalMatrix*visual.localToWorldMatrix;
            var bounds=new Bounds(matrix.MultiplyPoint3x4(vertices[0]),Vector3.zero);
            for(int i=0;i<vertices.Length;i++){local[i]=matrix.MultiplyPoint3x4(vertices[i]);bounds.Encapsulate(local[i]);}
            if(collider is MeshCollider meshCollider) {
                // Use a low resolution convex hull: PhysX supports at most 255 convex faces.
                var hull=new Mesh {name="Fruit grab hull"};
                var points=new System.Collections.Generic.List<Vector3>();
                for(int i=0;i<local.Length;i+=Mathf.Max(1,local.Length/100))points.Add(local[i]);
                hull.SetVertices(points);
                // Convex cooking accepts a triangle soup and computes its outer hull.
                var triangles=new int[(points.Count-2)*3];
                for(int i=0;i<points.Count-2;i++){triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=i+2;}
                hull.triangles=triangles;hull.RecalculateBounds();
                meshCollider.sharedMesh=null;meshCollider.convex=true;meshCollider.sharedMesh=hull;
                var owner=target.GetComponent<RehabFruitColliderMeshes>() ?? target.AddComponent<RehabFruitColliderMeshes>();
                owner.meshes.Add(hull);
            } else if(collider is BoxCollider box) {box.center=bounds.center;box.size=bounds.size;}
            else if(collider is SphereCollider sphere) {sphere.center=bounds.center;sphere.radius=Mathf.Max(bounds.extents.x,bounds.extents.y,bounds.extents.z);}
            else if(collider is CapsuleCollider capsule) {
                capsule.center=bounds.center;var b=bounds.size;
                capsule.direction=b.x>b.y && b.x>b.z?0:b.z>b.y?2:1;
                capsule.height=b[capsule.direction];capsule.radius=Mathf.Max(b[(capsule.direction+1)%3],b[(capsule.direction+2)%3])*.5f;
            }
        }
    }
    private static void Part(Transform parent,string name,Material material) {
        var mesh=Resources.Load<Mesh>(Folder+name);if(mesh==null || material==null)return;
        var go=new GameObject(name);go.transform.SetParent(parent,false);
        go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
        var block=new MaterialPropertyBlock();block.SetVector("_Center",mesh.bounds.center);block.SetVector("_BoundsSize",mesh.bounds.size);renderer.SetPropertyBlock(block);
    }
    private static Bounds WorldBounds(MeshFilter filter) {
        var b=filter.sharedMesh.bounds;var matrix=filter.transform.localToWorldMatrix;
        var bounds=new Bounds(matrix.MultiplyPoint3x4(b.center),Vector3.zero);
        for(int i=0;i<8;i++)bounds.Encapsulate(matrix.MultiplyPoint3x4(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1))));
        return bounds;
    }
}
