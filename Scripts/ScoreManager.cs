using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text multiplierText;

    [Header("Scoring Settings")]
    public int baseScorePerPlatform = 10;
    public float maxMultiplier = 10f;

    private int score;
    private float multiplier = 1f;
    private float multiplierTimer;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        score = 0;
        multiplier = 1f;
        UpdateUI();
    }

    private void Update()
    {
        if (multiplier > 1f)
        {
            multiplierTimer -= Time.deltaTime;
            if (multiplierTimer <= 0f)
            {
                multiplier = 1f;
                UpdateUI();
            }
        }
    }

    public void AddScore(int amount)
    {
        score += Mathf.RoundToInt(amount * multiplier);
        UpdateUI();
    }

    public void AddPlatformScore()
    {
        AddScore(baseScorePerPlatform);
    }

    public void ActivateMultiplier(float amount, float duration)
    {
        multiplier += amount;
        multiplier = Mathf.Min(multiplier, maxMultiplier);
        multiplierTimer = duration;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (multiplierText != null)
            multiplierText.text = "x" + multiplier.ToString("F1");
    }

    public int GetScore() => score;
    public float GetMultiplier() => multiplier;

    public void ResetScore()
    {
        score = 0;
        multiplier = 1f;
        UpdateUI();
    }
}