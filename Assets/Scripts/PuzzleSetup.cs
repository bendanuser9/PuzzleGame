using UnityEngine;

public class PuzzleSetup : MonoBehaviour
{

    int rows = 4;
    int columns = 6;
    float pieceSize = 1.5f;
    string puzzleName = "The Puzzle Game";


    void Start()
    {
        PrintPuzzleInfo("Puzzle Setup");
        Debug.Log($"Checked again: {GetTotalPieces()} pieces");
    }

    private int GetTotalPieces()
    {
        return rows * columns;
    }

    private void PrintPuzzleInfo(string header)
    {
        Debug.Log(header);
        Debug.Log($"Puzzle:  {puzzleName} | {rows} x {columns} | size {pieceSize}");
        Debug.Log($"That's {rows * columns} pieces total.");

        if (columns > rows)
        {
            Debug.Log("That's a wide puzzle!");
        }
        else
        {
            Debug.Log("That's a tall puzzle!");
        }
        for (int i = 0; i < rows; i++)
        {
            Debug.Log($"Rows: {i}");
        }
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Debug.Log($"Pieces at row {row}, column {col}");
            }
        }
    }
}
