using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD Text")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text levelText;

    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
    public void UpdateLives(int lives)
    {
        livesText.text = $"Lives: {lives}";
    }
    public void UpdateLevel(int level)
    {
        levelText.text = $"Level: {level}";
    }











}
