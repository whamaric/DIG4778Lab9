using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int Score { get; set; }
    public TextMeshProUGUI scoreText;

    void OnEnable()
    {
        Target.OnTargetHit += AddScore;
    }

    void OnDisable()
    {
        Target.OnTargetHit -= AddScore;
    }

    void Start()
    {
        UpdateScoreText();
    }

    void AddScore(int points)
    {
        Score += points;
        UpdateScoreText();
        Debug.Log("Score: " + Score);
    }

    public void SetScore(int value)
    {
        Score = value;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {Score}";
    }
}
