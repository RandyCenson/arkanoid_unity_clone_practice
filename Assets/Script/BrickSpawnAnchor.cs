using System;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;
[ExecuteAlways]
public class BrickSpawnAnchor : MonoBehaviour
{
    // posisi anchor
    // cell size
    // rows/cols grid
    // show hide grid
    // show label koordinat

    [Header(" gridgizmos")]
    [SerializeField] private bool showGrid = true;
    [SerializeField] private bool showOnlyWhenSelected = true;

    [Header("grid settings")]
    [SerializeField] private BrickSettings brickSettings;
    public Vector2 cellSize => brickSettings.cellSize;

    private bool anchorIsTopLeft => brickSettings.anchorIsTopLeft;

    public Vector3 GetCellWorldCenter(int row, int col)
    {
        Vector3 origin = transform.position;
        if (brickSettings == null)
        {
            Debug.LogError("belum ada bricksetting");
            return transform.position;
        }

        if (anchorIsTopLeft)
        {
            float x = origin.x + (col + 0.5f) * cellSize.x;
            float y = origin.y - (row - 0.5f) * cellSize.y;
            return new Vector3(x, y, 0f);
        }
        else
        {
            //center
            float totalW = brickSettings.col * cellSize.x;
            float totalH = brickSettings.row * cellSize.y;

            float left = origin.x - totalW * 0.5f;
            float top = origin.y + totalH * 0.5f;

            float x = left + (col + 0.5f) * cellSize.x;
            float y = top - (col - 0.5f) * cellSize.y;

            return new Vector3(x, y, 0f);
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGrid) return;
        if (showOnlyWhenSelected) return; //gambar saat selected di OnDrawGizmosSelected
        DrawGrid();
    }

    private void DrawGrid()
    {
        Gizmos.color = Color.white;
        Vector3 origin = transform.position;
        int rows = brickSettings.row;
        int cols = brickSettings.col;

        Vector3 topLeft;
        if (brickSettings == null)
        {
            Debug.LogError("belum ada bricksetting");
            return;
        }
        if (anchorIsTopLeft)
        {
<<<<<<< HEAD
            topLeft = new Vector3(origin.x - (cellSize.x * 0.5f), origin.y + (cellSize.y * 0.5f), 0f);
=======
            topLeft = new Vector3(origin.x, origin.y, 0f);
>>>>>>> origin/main
        }
        else
        {
            float totalH = rows * cellSize.y;
            float totalW = cols * cellSize.x;
            topLeft = new Vector3(origin.x - totalW * 0.5f, origin.y + totalH * 0.5f, 0f);
        }
        //vertical
        for (int c = 0; c <= cols; c++)
        {
            float x = topLeft.x + c * cellSize.x;
            Vector3 a = new Vector3(x, topLeft.y, 0f);
            Vector3 b = new Vector3(x, topLeft.y - rows * cellSize.y, 0f);
            Gizmos.DrawLine(a, b);
        }
        //horizontal
        for (int r = 0; r <= rows; r++)
        {
            float y = topLeft.y - r * cellSize.y;
            Vector3 a = new Vector3(topLeft.x, y, 0f);
            Vector3 b = new Vector3(topLeft.x + cols * cellSize.x, y, 0f);
            Gizmos.DrawLine(a, b);
        }
    }

    public void SetPreviewSize(int rows, int cols)
    {
        int previewCols = Mathf.Max(1, cols);
        int previewRows = Mathf.Max(1, rows);
    }














}
