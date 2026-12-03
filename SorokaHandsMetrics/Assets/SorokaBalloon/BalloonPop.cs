using System.Collections;
using UnityEngine;

/// <summary>Reusable latex balloon. Stage1TouchDisappear owns hand detection and scoring.</summary>
[DisallowMultipleComponent]
public sealed class BalloonPop : MonoBehaviour {
    [SerializeField] private Color balloonColor = new Color(0.8f, 0.025f, 0.06f, 1f);
    [SerializeField] private Transform intact;
    [SerializeField] private Transform fragments;
    [SerializeField, Min(0.1f)] private float burstDuration = 0.48f;
    private MaterialPropertyBlock colorBlock;
    private Renderer[] renderers;
    private Vector3 intactScale;
    private Collider hitCollider;
    private bool colliderWasEnabled;
    private bool cached;
    public bool IsPopping { get; private set; }
    public Color BalloonColor { get { return balloonColor; } }

    private void Awake() { Cache(); }
    private void OnEnable() { ResetBalloon(); }
    private void OnDisable() {
        StopAllCoroutines();
        if (cached) RestoreVisuals();
        IsPopping = false;
    }
    private void OnValidate() {
        if (colorBlock == null) colorBlock = new MaterialPropertyBlock();
        renderers = GetComponentsInChildren<Renderer>(true);
        ApplyColor();
    }
    private void Cache() {
        if (cached) return;
        if (intact == null) intact = transform.Find("Intact");
        if (fragments == null) fragments = transform.Find("Fragments");
        hitCollider = GetComponent<Collider>();
        colliderWasEnabled = hitCollider != null && hitCollider.enabled;
        intactScale = intact != null ? intact.localScale : Vector3.one;
        renderers = GetComponentsInChildren<Renderer>(true);
        colorBlock = new MaterialPropertyBlock();
        cached = true;
    }
    public void SetColor(Color color) {
        balloonColor = color;
        Cache();
        ApplyColor();
    }
    private void ApplyColor() {
        balloonColor.a = 1f;
        foreach (Renderer r in renderers) {
            if (r == null) continue;
            r.GetPropertyBlock(colorBlock);
            colorBlock.SetColor("_Color", balloonColor);
            r.SetPropertyBlock(colorBlock);
        }
    }
    public void ResetBalloon() {
        Cache();
        StopAllCoroutines();
        IsPopping = false;
        RestoreVisuals();
        ApplyColor();
    }
    private void RestoreVisuals() {
        if (intact != null) { intact.gameObject.SetActive(true); intact.localScale = intactScale; }
        if (fragments != null) {
            fragments.gameObject.SetActive(false);
            foreach (Transform piece in fragments) {
                piece.localPosition = Vector3.zero;
                piece.localRotation = Quaternion.identity;
                piece.localScale = Vector3.one;
            }
        }
        if (hitCollider != null) hitCollider.enabled = colliderWasEnabled;
    }
    // Callable from UnityEvents or a standalone interaction system.
    [ContextMenu("Preview Pop (Play Mode)")]
    public void Pop() {
        if (!Application.isPlaying || !isActiveAndEnabled || IsPopping) return;
        StartCoroutine(PlayPop());
    }
    // Stage 1 yields this routine after recording a successful instant/hold touch.
    public IEnumerator PlayPop() {
        Cache();
        if (IsPopping) yield break;
        IsPopping = true;
        if (hitCollider != null) hitCollider.enabled = false;
        if (intact != null) {
            float elapsed = 0f;
            while (elapsed < 0.045f) {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / 0.045f);
                intact.localScale = Vector3.Scale(intactScale, new Vector3(1f + .035f*p, 1f - .055f*p, 1f + .035f*p));
                yield return null;
            }
            intact.gameObject.SetActive(false);
        }
        if (fragments != null) {
            fragments.gameObject.SetActive(true);
            float elapsed = 0f;
            int count = fragments.childCount;
            while (elapsed < burstDuration) {
                elapsed += Time.deltaTime;
                float t = Mathf.Min(elapsed, burstDuration);
                float shrink = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.2f, burstDuration, t));
                for (int i = 0; i < count; i++) {
                    // Fibonacci distribution is repeatable and does not consume gameplay Random state.
                    float y = 1f - 2f * (i + .5f) / Mathf.Max(1, count);
                    float angle = i * 2.39996323f;
                    float radius = Mathf.Sqrt(1f-y*y);
                    Vector3 direction = new Vector3(Mathf.Cos(angle)*radius, y, Mathf.Sin(angle)*radius);
                    Transform piece = fragments.GetChild(i);
                    float travel = .09f + (.19f + .018f*(i%4)) * (1f-Mathf.Exp(-6f*t));
                    piece.localPosition = direction*travel + Vector3.down*(1.6f*t*t);
                    piece.localRotation = Quaternion.Euler(i*31f+t*530f, i*57f+t*370f, t*610f);
                    piece.localScale = Vector3.one*shrink;
                }
                yield return null;
            }
        }
        gameObject.SetActive(false);
    }
}
