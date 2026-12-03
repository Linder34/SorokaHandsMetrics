using TMPro;
using UnityEngine;

public class Stage1ScoreUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI scoreText;

    private RehabMenuSkin scoreSkin;
    private void EnsureSkin() {
        if (scoreSkin == null && scoreText != null)
            scoreSkin = RehabMenuSkin.CreateScore(gameObject, scoreText, 1);
    }

    public void SetScore(int score, int maxScore, bool endless) {
        if (scoreText == null) return;

        EnsureSkin();
        if (scoreSkin != null) scoreSkin.UpdateScore(score, maxScore, endless, false, 1);

        if (endless)
            scoreText.text = $"Score: {score}";
        else
            scoreText.text = $"Score: {score}/{maxScore}";
    }

    public void SetFinalScore(int score, int maxScore, bool endless) {
        if (scoreText == null) return;

        EnsureSkin();
        if (scoreSkin != null) scoreSkin.UpdateScore(score, maxScore, endless, true, 1);

        if (endless)
            scoreText.text = $"Final Score: {score}";
        else
            scoreText.text = $"Final Score: {score} out of {maxScore}";
    }

    public void Show() {
        EnsureSkin();
        if (scoreSkin != null) scoreSkin.SetScoreVisible(true);
        if (scoreText != null)
            scoreText.gameObject.SetActive(true);
    }

    public void Hide() {
        if (scoreSkin != null) scoreSkin.SetScoreVisible(false);
        if (scoreText != null)
            scoreText.gameObject.SetActive(false);
    }
}