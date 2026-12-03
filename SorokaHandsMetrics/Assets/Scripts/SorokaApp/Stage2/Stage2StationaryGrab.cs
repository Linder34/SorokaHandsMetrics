using Oculus.Interaction;
using UnityEngine;

// Stage 2 trains grasp/hold at a fixed target, so selecting never transforms it.
public sealed class Stage2StationaryGrab : MonoBehaviour, ITransformer {
    public void Initialize(IGrabbable grabbable) { }
    public void BeginTransform() { }
    public void UpdateTransform() { }
    public void EndTransform() { }
    public static void Install(GameObject target) {
        foreach (var grab in target.GetComponentsInChildren<Grabbable>(true)) {
            var fixedGrab=grab.GetComponent<Stage2StationaryGrab>() ?? grab.gameObject.AddComponent<Stage2StationaryGrab>();
            grab.InjectOptionalOneGrabTransformer(fixedGrab);
            grab.InjectOptionalTwoGrabTransformer(fixedGrab);
        }
        foreach(var body in target.GetComponentsInChildren<Rigidbody>(true)) {
            body.useGravity=false;
            body.constraints=RigidbodyConstraints.FreezeAll;
            if(!body.isKinematic){body.velocity=Vector3.zero;body.angularVelocity=Vector3.zero;}
        }
    }
}
