using UnityEngine;
[CreateAssetMenu(
    fileName = "BrickGridSettings",
    menuName = "Arkanoid/Brick Grid Settings"
)]
public class BrickSettings : ScriptableObject
{
    [Header("grid size")]
    public int row = 2;
    public int col = 2;

    [Header("cell size")]
    public Vector2 cellSize = new Vector2(0.4f, 0.4f);

    [Header("anchor mode")]
    [Tooltip("Jika true: anchor dianggap TOP-LEFT grid. Jika false: CENTER grid.")]
    public bool anchorIsTopLeft = true;

}
