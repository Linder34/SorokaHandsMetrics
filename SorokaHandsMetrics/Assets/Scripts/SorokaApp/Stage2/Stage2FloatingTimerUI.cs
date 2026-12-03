using TMPro;
using UnityEngine;

public class Stage2FloatingTimerUI : MonoBehaviour {
    [Header("References")]
    [SerializeField] private TMP_Text timerText;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color expiredColor = Color.red;

    private RehabTimerView view;
    private void EnsureView() {
        if(view==null) { view=gameObject.AddComponent<RehabTimerView>();view.Initialize(timerText); }
        if(timerText!=null)timerText.enabled=false;
    }
    private void Awake() {
        Hide();
    }

    private void OnDisable() {
        if(view!=null)view.Hide();
        if (timerText != null)
            timerText.gameObject.SetActive(false);
    }

    public void SetFollowTarget(Transform target) {
        // Intentionally empty.
        // Timer stays where it is placed in the scene.
    }

    public void Show() {
        EnsureView();
        view.Show();
        gameObject.SetActive(true);

        if (timerText != null)
            timerText.gameObject.SetActive(true);
    }

    public void Hide() {
        if(view!=null)view.Hide();
        if (timerText != null)
            timerText.gameObject.SetActive(false);

        gameObject.SetActive(false);
    }

    public void SetTime(float seconds) {
        if (timerText == null) return;

        Show();
        view.SetTime(seconds);
        timerText.color = normalColor;
        timerText.text = $"Time Left: {Mathf.CeilToInt(seconds)}";
    }

    public void SetExpiredZero() {
        if (timerText == null) return;

        Show();
        view.SetTime(0);
        timerText.color = expiredColor;
        timerText.text = "Time Left: 0";
    }
}