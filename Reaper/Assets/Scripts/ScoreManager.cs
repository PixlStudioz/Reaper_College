using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int score = 0;
    public static int lastScore = 0;

    public TextMeshProUGUI scoreText;

    public List<int> scoreHistory = new List<int>();

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        score += amount;

        scoreHistory.Add(amount);

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    public void SaveScoreOnDeath()
    {
        int total = 0;

        foreach (int points in scoreHistory)
        {
            total += points;
        }

        lastScore = score;
    }
}