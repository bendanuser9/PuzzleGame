using UnityEngine;
using System.Collections.Generic;

public class PuzzleSetup : MonoBehaviour
{
    [SerializeField] private GameObject piecePrefab;
    [SerializeField] private Texture2D puzzleImage;
    int rows = 4;
    int columns = 6;
    float pieceSize = 1.5f;
    string puzzleName = "The Puzzle Game";
    private List<PuzzlePiece> pieces = new List<PuzzlePiece>();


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
        Sprite fullImage = Sprite.Create(
            puzzleImage,
            new Rect(0, 0, puzzleImage.width, puzzleImage.height),
            new Vector2(0.5f, 0.5f),
            puzzleImage.width

        );

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float x = col * pieceSize;
                float y = row * pieceSize;
                Vector3 position = new Vector3(x, y, 0f);
                GameObject pieceObject = Instantiate(piecePrefab, position, Quaternion.identity);
                pieceObject.GetComponent<SpriteRenderer>().sprite = fullImage;
                PuzzlePiece piece = new PuzzlePiece(row, col);
                pieces.Add(piece);
                Debug.Log($"Piece data - row {piece.row}, col {piece.col}, placed: {piece.isPlaced}");
                Debug.Log($"Pieces at row {row}, column {col}");
            }
        }
        Debug.Log($"Pieces in the list: {pieces.Count}");
        foreach (PuzzlePiece p in pieces)
        {
            Debug.Log($"Pieces row {p.row}, col {p.col}, placed: {p.isPlaced}");
        }
    }
}
