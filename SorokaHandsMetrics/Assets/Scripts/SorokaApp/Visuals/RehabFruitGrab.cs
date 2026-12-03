using Oculus.Interaction;
using UnityEngine;

// Rebase the SDK's relative scale constraints to the selected trial size on each grab.
public sealed class RehabFruitGrab : MonoBehaviour, ITransformer {
    private IGrabbable target;
    private GrabFreeTransformer motion;
    public void Initialize(IGrabbable grabbable) {
        target=grabbable;
        if(motion==null)motion=gameObject.AddComponent<GrabFreeTransformer>();
    }
    public void BeginTransform() { motion.Initialize(target);motion.BeginTransform(); }
    public void UpdateTransform() { motion.UpdateTransform(); }
    public void EndTransform() { if(motion!=null)motion.EndTransform(); }
    public static void Install(GameObject fruit) {
        foreach(var grab in fruit.GetComponentsInChildren<Grabbable>(true)) {
            var adapter=grab.GetComponent<RehabFruitGrab>() ?? grab.gameObject.AddComponent<RehabFruitGrab>();
            adapter.Initialize(grab);
            grab.InjectOptionalOneGrabTransformer(adapter);
            grab.InjectOptionalTwoGrabTransformer(adapter);
        }
    }
}
