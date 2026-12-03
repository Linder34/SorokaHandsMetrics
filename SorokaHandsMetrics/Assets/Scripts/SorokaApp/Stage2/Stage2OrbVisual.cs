using System.Collections;
using UnityEngine;

/// <summary>Cosmetic only. Does not replace colliders, rigidbodies, or Meta grab components.</summary>
[DisallowMultipleComponent]
public sealed class Stage2OrbVisual : MonoBehaviour {
    private static readonly Color[] Palette = {
        new Color(.08f,.72f,1f), new Color(.62f,.22f,1f), new Color(.05f,1f,.59f),
        new Color(1f,.43f,.12f), new Color(.96f,.22f,.64f), new Color(.24f,.42f,1f)
    };
    private Renderer shell;
    private Material originalMaterial;
    private MaterialPropertyBlock block;
    private Transform energy;
    private LineRenderer orbitA, orbitB, halo, chargeRing;
    private Transform chargePlane;
    private float radius, phase, charge, grab, collect;
    private Color tint;
    private bool ready, collecting;
    private Camera viewCamera;
    private const int Segments=64;
    private readonly Vector3[] chargePoints=new Vector3[Segments+1];

    public bool IsReady => ready;

    public void Initialize(int paletteIndex) {
        if(ready)return;
        MeshFilter best=null;float largest=-1;
        foreach(var mesh in GetComponentsInChildren<MeshFilter>(true)) {
            if(mesh.sharedMesh==null || mesh.GetComponent<Renderer>()==null)continue;
            float size=Vector3.Scale(mesh.sharedMesh.bounds.size,mesh.transform.lossyScale).sqrMagnitude;
            if(size>largest){best=mesh;largest=size;}
        }
        if(best==null)return;
        var material=Resources.Load<Material>("SorokaOrb/OrbShell");
        var lightMaterial=Resources.Load<Material>("SorokaOrb/OrbLight");
        if(material==null || lightMaterial==null){Debug.LogWarning("Soroka orb materials are missing.",this);return;}
        shell=best.GetComponent<Renderer>();originalMaterial=shell.sharedMaterial;shell.sharedMaterial=material;
        block=new MaterialPropertyBlock();tint=Palette[Mathf.Abs(paletteIndex)%Palette.Length];phase=paletteIndex*1.7f;
        shell.GetPropertyBlock(block);block.SetColor("_Tint",tint);block.SetVector("_MeshCenter",best.sharedMesh.bounds.center);
        radius=Mathf.Max(best.sharedMesh.bounds.extents.x,best.sharedMesh.bounds.extents.y,best.sharedMesh.bounds.extents.z);
        energy=new GameObject("Orb energy (visual only)").transform;energy.SetParent(best.transform,false);
        energy.localPosition=best.sharedMesh.bounds.center;
        orbitA=Ring("Cyan current",energy,lightMaterial,.014f,tint,1.03f);
        orbitB=Ring("Gold current",energy,lightMaterial,.009f,new Color(1f,.78f,.3f),1.05f);
        chargePlane=new GameObject("Grip charge plane").transform;chargePlane.SetParent(energy,false);
        halo=Ring("Soft rim",chargePlane,lightMaterial,.075f,new Color(tint.r,tint.g,tint.b,.12f),1.06f);
        chargeRing=Ring("Hold progress",chargePlane,lightMaterial,.027f,new Color(.7f,1f,.9f),1.1f);
        chargeRing.loop=false;chargeRing.enabled=false;
        viewCamera=Camera.main;ready=true;ResetVisual();
    }
    private LineRenderer Ring(string name,Transform parent,Material material,float width,Color color,float scale) {
        var go=new GameObject(name);go.transform.SetParent(parent,false);
        var line=go.AddComponent<LineRenderer>();line.sharedMaterial=material;line.useWorldSpace=false;
        line.loop=true;line.positionCount=Segments;line.widthMultiplier=radius*width;
        line.startColor=line.endColor=color;line.numCornerVertices=2;line.numCapVertices=2;
        line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;
        for(int i=0;i<Segments;i++) {
            float a=2*Mathf.PI*i/Segments;
            line.SetPosition(i,new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*radius*scale);
        }
        return line;
    }
    public void SetInteraction(bool isGrabbed,float progress) { if(!collecting){grab=isGrabbed?1:0;charge=Mathf.Clamp01(progress);} }
    private void OnEnable() { if(ready)ResetVisual(); }
    private void OnDisable() { StopAllCoroutines();if(ready)ResetVisual(); }
    private void ResetVisual() {
        collecting=false;grab=charge=collect=0;
        energy.localScale=Vector3.one;chargeRing.enabled=false;ApplyProperties();
    }
    private void LateUpdate() {
        if(!ready)return;
        float t=Time.time+phase;
        orbitA.transform.localRotation=Quaternion.Euler(57,Mathf.Sin(t*.35f)*25,t*13);
        orbitB.transform.localRotation=Quaternion.Euler(-49,t*10,35);
        if(viewCamera!=null)chargePlane.rotation=Quaternion.LookRotation(viewCamera.transform.forward,viewCamera.transform.up);
        if(!collecting)energy.localScale=Vector3.one;
        halo.widthMultiplier=radius*(.075f+grab*.03f);
        chargeRing.enabled=charge>0;
        if(charge>0) {
            // Allocate once; reuse the same positions for every frame and every trial.
            for(int i=0;i<=Segments;i++) {
                float a=Mathf.PI*.5f-2*Mathf.PI*charge*i/Segments;
                chargePoints[i]=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*radius*1.1f;
            }
            chargeRing.positionCount=Segments+1;chargeRing.SetPositions(chargePoints);
        }
        ApplyProperties();
    }
    private void ApplyProperties() {
        block.SetFloat("_Grab",grab);block.SetFloat("_Charge",charge);block.SetFloat("_Collect",collect);
        shell.SetPropertyBlock(block);
    }
    public IEnumerator Collect() {
        if(!ready){gameObject.SetActive(false);yield break;}
        if(collecting)yield break;
        collecting=true;grab=charge=1;
        float elapsed=0;
        while(elapsed<.42f) {
            elapsed+=Time.deltaTime;float p=Mathf.Clamp01(elapsed/.42f);
            collect=Mathf.SmoothStep(0,1,p);
            energy.localScale=Vector3.one*(1+.16f*Mathf.Sin(p*Mathf.PI))*(1-collect);
            ApplyProperties();yield return null;
        }
        gameObject.SetActive(false);
    }
    private void OnDestroy() {
        if(shell!=null && originalMaterial!=null){shell.sharedMaterial=originalMaterial;shell.SetPropertyBlock(null);}
        if(energy!=null)Destroy(energy.gameObject);
    }
}
