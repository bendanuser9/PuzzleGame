using UnityEngine;

public class PuzzleSetup : MonoBehaviour
{
    // ─── YOUR TURN ───────────────────────────────────────────
    // Write four fields here. One of each type.
    // Follow the shape of the example line below, then delete it.
    //
    //   [SerializeField] private int rows = 4;
    //
    // Write these four:
    //   1. rows        — a whole number, how many rows of pieces      (try 4)
    //   2. columns     — a whole number, how many columns             (try 6)
    //   3. pieceSize   — a decimal, how big each piece is             (try 1.5)
    //   4. puzzleName  — text, the name of this puzzle                (anything)
    //
    // Remember: floats need an f on the end.
    // ─────────────────────────────────────────────────────────
    int rows = 4;
    int columns = 6;
    float pieceSize = 1.5f;
    string puzzleName = "The Puzzle Game";


    void Start()
    {
        // Start() runs once, automatically, the moment the game begins.
        // Nothing calls it — Unity does.

        // ─── YOUR TURN ───────────────────────────────────────
        // Print your values to the Console so you can see them.
        // One line to get you going:
        //
        //   Debug.Log("Puzzle: " + puzzleName);
        //
        // Then add lines for rows, columns, and pieceSize.
        // ─────────────────────────────────────────────────────
        Debug.Log($"Puzzle:  {puzzleName} | {rows} x {columns} | size {pieceSize}");
        Debug.Log($"That's {rows * columns} pieces total.");


    }
}
