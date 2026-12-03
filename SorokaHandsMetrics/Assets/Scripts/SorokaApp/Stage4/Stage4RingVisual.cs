using UnityEngine;

[DisallowMultipleComponent]
public sealed class Stage4RingVisual : MonoBehaviour {
    private Renderer trim;
    private MaterialPropertyBlock block;
    private bool ready;
    public void Initialize(GameObject arrow) {
        if(ready)return;
        var mesh=Resources.Load<Mesh>("SorokaRealism/Ring_Frame");
        var metal=Resources.Load<Material>("SorokaRealism/RingMetal");
        var accent=Resources.Load<Material>("SorokaRealism/RingAccent");
        var trigger=GetComponent<BoxCollider>();
        if(mesh==null || metal==null || accent==null || trigger==null)return;
        foreach(var r in GetComponentsInChildren<Renderer>(true)) {
            if(arrow!=null && (r.transform==arrow.transform || r.transform.IsChildOf(arrow.transform)))continue;
            r.enabled=false;
        }
        // Torus inner radius is exactly the existing trigger's half-width.
        float radius=Mathf.Max(trigger.size.x,trigger.size.y)*.5f/.925f;
        var frame=new GameObject("Machined ring frame");frame.transform.SetParent(transform,false);
        frame.transform.localPosition=trigger.center;frame.transform.localScale=Vector3.one*radius;
        frame.AddComponent<MeshFilter>().sharedMesh=mesh;frame.AddComponent<MeshRenderer>().sharedMaterial=metal;
        var inset=new GameObject("Illuminated ring inlay");inset.transform.SetParent(frame.transform,false);
        inset.transform.localPosition=new Vector3(0,0,-.071f);inset.transform.localScale=new Vector3(1,1,.18f);
        inset.AddComponent<MeshFilter>().sharedMesh=mesh;trim=inset.AddComponent<MeshRenderer>();trim.sharedMaterial=accent;
        block=new MaterialPropertyBlock();ready=true;Highlight(false);
    }
    public void Highlight(bool active) {
        if(!ready)return;
        Color color=active?new Color(.12f,.9f,.76f):new Color(.12f,.23f,.29f);
        block.SetColor("_Color",color);block.SetColor("_EmissionColor",color*(active?1.6f:.15f));trim.SetPropertyBlock(block);
    }
}
