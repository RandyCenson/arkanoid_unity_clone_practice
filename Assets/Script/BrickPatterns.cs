using Unity.VisualScripting;
using UnityEngine;

public class BrickPatterns
{
    //0 = kosong, 1= brick 1, 2= brick 2, 3 bedrock (maybe)

    public static readonly int[,] lvl1_rectangle = new int[,]
    {
      //c = 10, r =6
        {0,0,0,0,0,1,0,0,0,0},
        {0,0,0,0,1,1,0,0,0,0},
        {0,0,0,0,0,1,0,0,0,0},
        {0,0,0,0,0,1,0,0,0,0},
        {0,0,0,0,0,1,0,0,0,0},
        {0,0,0,0,2,2,2,0,0,0},
    };
    public static readonly int[,] lvl2_frame = new int[,]
    {
        {1,1,1,1,1,1,1,1,1,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,1,1,1,1,1,1,1,1,1},
    };

    public static int Rows(int[,] p) => p.GetLength(0);
    public static int Cols(int[,] p) => p.GetLength(1);
}
