using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    private enum GameState //State internal game (hanya dipakai di GameManager)
    {
        Ready, Playing, GameOver
    }
    [Header("preference")]
    [SerializeField] private BallManager ballManager; //Referensi ke BallManager
    [SerializeField] private BrickGridManager brickManager;
    [SerializeField] private UIManager uiManager;

    [Header("Rules")]
    [SerializeField] private int startingLives = 3;

    private int lives; //curr lives
    private int score;
    private int currentIndexLevel = 0;
    private GameState state; //curr state

    private void Awake()
    {
        lives = startingLives;
        state = GameState.Ready;
    }

    private void OnEnable() //Dipanggil saat object aktif
    {
        ballManager.BallLost += OnBallLost; //Subscribe event bola jatuh
    }
    private void OnDisable()
    {
        ballManager.BallLost -= OnBallLost; //Unsubscribe agar tidak dobel / memory leak
    }
    private void Start()
    {
        currentIndexLevel = 0;
        brickManager.SpawnFromSelectedPattern(currentIndexLevel);
        ballManager.PrepareBall();
        uiManager.UpdateLevel(currentIndexLevel);
        uiManager.UpdateLives(lives);
        uiManager.UpdateScore(score);
    }

    private void Update()
    {
        if (state == GameState.Ready)
        {
            if (IsLaunchPressed())
            {
                state = GameState.Playing;
            }

        }
        if (state == GameState.Playing)
        {
            if (IsRestartPressed())
            {
                RestartGame();
            }
        }
        else if (state == GameState.GameOver)
        {
            if (IsRestartPressed())
            {
                RestartGame();
            }
        }
    }
    private bool IsLaunchPressed()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool spaceKey = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        return mouseClick || spaceKey;
    }

    private bool IsRestartPressed()
    {
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
    }

    private void OnBallLost()
    {
        if (state == GameState.GameOver)
        {
            // Debug.Log("game over state");
            return;
        }
        lives--;
        
        if (lives <= 0)
        {
            state = GameState.GameOver;
            return;
        }
        uiManager.UpdateLives(lives);
        state = GameState.Ready;
        ballManager.PrepareBall();
    }
    private void RestartGame()
    {
        lives = startingLives;
        state = GameState.Ready;
        ballManager.PrepareBall();
    }

    public void AddScore(int amount)
    {
        score += amount;
        uiManager.UpdateScore(score);
        // Debug.Log($"Score: {score}");
    }

    public void OnLevelCleared()
    {
        Debug.Log("level cleared (OnLevelCleared)");
        currentIndexLevel++;
        uiManager.UpdateLevel(currentIndexLevel);
        if (!HasLevel(currentIndexLevel))
        {
            Debug.Log("all level completed");
            return;
        }
        state = GameState.Ready;
        ballManager.PrepareBall();
        brickManager.SpawnFromSelectedPattern(currentIndexLevel);
    }

    private bool HasLevel(int idx)
    {
        return idx >= 0 && idx < 2;
    }
}