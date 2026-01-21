using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BrickGridManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Brick[] brickPrefab;          // Prefab brick 
    [SerializeField] private Transform bricksParent;     // (Optional) parent
    [SerializeField] private GameManager gameManager;    // Untuk tambah score & trigger win
    [SerializeField] private BrickSettings brickSettings;
    [SerializeField] private BrickSpawnAnchor anchor;

    // [Header("Grid Layout")]
    // [SerializeField] private int columns = 1;           
    // [SerializeField] private int rows = 2;               
    // [SerializeField] private Vector2 startPosition = new Vector2(-7f, 4f); // kiri-atas (world)
    // [SerializeField] private Vector2 spacing = new Vector2(0.5f, 0.5f);    

    [Header("choose pattern")]
    [Tooltip("0-1")]
    // [SerializeField] public int patternIndex = 0;

    private readonly List<Brick> activeBricks = new List<Brick>(); // List brick yang masih hidup

    private void Start()
    {
        // SpawnFromSelectedPattern();
    }

    public void SpawnFromSelectedPattern(int idx)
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
        if (anchor == null)
        {
            Debug.LogError("achor tidak ditemukan");
        }
        int[,] pattern = GetPatternByIndex(idx);
        if (pattern == null)
        {
            Debug.LogError("tidak ada pattern ditemukan");
        }
        ClearLevel();

        int rowsLen = BrickPatterns.Rows(pattern);
        int colsLen = BrickPatterns.Cols(pattern);
        //agar giz preview mengikuti pattern otomatis
        anchor.SetPreviewSize(rowsLen, colsLen);

        for (int r = 0; r < rowsLen; r++)
        {
            for (int c = 0; c < colsLen; c++)
            {
                int cell = pattern[r, c];


                if (cell <= 0) continue;

                int prefabIndex = cell - 1;

                Vector3 spawnPos = anchor.GetCellWorldCenter(r, c);
                Brick b = Instantiate(brickPrefab[prefabIndex], spawnPos, Quaternion.identity, bricksParent);
                b.OnBrickDestroyed += HandleBrickDestroyed;
                activeBricks.Add(b);
            }
        }


    }

    private int[,] GetPatternByIndex(int idx)
    {
        switch (idx)
        {
            case 0: return BrickPatterns.lvl1_rectangle;
            case 1: return BrickPatterns.lvl2_frame;
            default: return null;
        }
    }

    // public void SpawnLevel()
    // {
    //     // Safety checks
    //     if (brickPrefab == null)
    //     {
    //         Debug.LogError("Brick Prefab belum di-assign di BrickGridManager.");
    //         return;
    //     }
    //     if (gameManager == null)
    //     {
    //         Debug.LogError("GameManager belum di-assign di BrickGridManager.");
    //         return;
    //     }

    //     // Bersihkan brick lama (kalau spawn ulang level)
    //     ClearLevel();

    //     // Spawn grid brick
    //     for (int r = 0; r < rows; r++)
    //     {
    //         for (int c = 0; c < columns; c++)
    //         {
    //             Vector2 pos = new Vector2(
    //                 startPosition.x + (c * spacing.x),
    //                 startPosition.y - (r * spacing.y)
    //             );

    //             Brick b = Instantiate(brickPrefab, pos, Quaternion.identity, bricksParent);
    //             b.OnBrickDestroyed += HandleBrickDestroyed;

    //             activeBricks.Add(b);
    //         }
    //     }
    // }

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
