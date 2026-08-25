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
        BuildPuzzle("Puzzle Setup");
        Debug.Log($"Checked again: {GetTotalPieces()} pieces");
    }

    private int GetTotalPieces()
    {
        return rows * columns;
    }

    private void BuildPuzzle(string header)
    {


        if (puzzleImage.height > puzzleImage.width)
        {
            rows = 6;
            columns = 4;
        }
        else
        {
            rows = 4;
            columns = 6;
        }
        Debug.Log(header);
        Debug.Log($"Puzzle:  {puzzleName} | {rows} x {columns} | size {pieceSize}");
        Debug.Log($"That's {rows * columns} pieces total.");


        
        int pieceWidth = puzzleImage.width / columns;
        int pieceHeight = puzzleImage.height / rows;
        Debug.Log($"Each piece is {pieceWidth} x {pieceHeight} pixels");

        if (columns > rows)
        {
            Debug.Log("That's a wide puzzle!");
        }
        else
        {
            Debug.Log("That's a tall puzzle!");
        }


        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float x = col * pieceSize;
                float y = row * pieceSize;
                Vector3 position = new Vector3(x, y, 0f);
                GameObject pieceObject = Instantiate(piecePrefab, position, Quaternion.identity);
                
                Sprite pieceSprite = Sprite.Create(
                puzzleImage,
                new Rect(col * pieceWidth, row * pieceHeight, pieceWidth, pieceHeight),
                new Vector2(0.5f, 0.5f),
                pieceWidth

        );
                pieceObject.GetComponent<SpriteRenderer>().sprite = pieceSprite;
                pieceObject.GetComponent<BoxCollider2D>().size = pieceSprite.bounds.size;
                PuzzlePiece piece = new PuzzlePiece(row, col);
                pieces.Add(piece);
                pieceObject.GetComponent<PieceInput>().piece = piece;
                pieceObject.GetComponent<PieceInput>().homePosition = position;
                pieceObject.transform.position = new Vector3(Random.Range(-2f, 6.5f), Random.Range(-0.5f, 8f), 0f);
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
