using System.Collections.Generic;
using UnityEngine;

public class BrickGridManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Brick brickPrefab;          // Prefab brick 
    [SerializeField] private Transform bricksParent;     // (Optional) parent
    [SerializeField] private GameManager gameManager;    // Untuk tambah score & trigger win

    [Header("Grid Layout")]
    [SerializeField] private int columns = 1;           
    [SerializeField] private int rows = 2;               
    [SerializeField] private Vector2 startPosition = new Vector2(-7f, 4f); // kiri-atas (world)
    [SerializeField] private Vector2 spacing = new Vector2(0.5f, 0.5f);    

    private readonly List<Brick> activeBricks = new List<Brick>(); // List brick yang masih hidup

    private void Start()
    {
        SpawnLevel();
    }

    public void SpawnLevel()
    {
        // Safety checks
        if (brickPrefab == null)
        {
            Debug.LogError("Brick Prefab belum di-assign di BrickGridManager.");
            return;
        }
        if (gameManager == null)
        {
            Debug.LogError("GameManager belum di-assign di BrickGridManager.");
            return;
        }

        // Bersihkan brick lama (kalau spawn ulang level)
        ClearLevel();

        // Spawn grid brick
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector2 pos = new Vector2(
                    startPosition.x + (c * spacing.x),
                    startPosition.y - (r * spacing.y)
                );

                Brick b = Instantiate(brickPrefab, pos, Quaternion.identity, bricksParent);
                b.OnBrickDestroyed += HandleBrickDestroyed;

                activeBricks.Add(b);
            }
        }
    }

    private void ClearLevel()
    {
        // Hancurkan semua brick yang masih ada
        for (int i = activeBricks.Count - 1; i >= 0; i--)
        {
            Brick b = activeBricks[i];
            if (b != null)
            {
                b.OnBrickDestroyed -= HandleBrickDestroyed;
                Destroy(b.gameObject);
            }
        }
        activeBricks.Clear();
    }

    private void HandleBrickDestroyed(Brick brick)
    {
        // Tambah score
        gameManager.AddScore(brick.ScoreValue);

        // Remove dari list
        activeBricks.Remove(brick);

        // Kalau semua habis, level clear
        if (activeBricks.Count == 0)
        {
            gameManager.OnLevelCleared();
        }
    }
}
