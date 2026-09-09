using UnityEngine;
using System.Collections.Generic;

public class PuzzleSetup : MonoBehaviour
{
    [SerializeField] private GameObject piecePrefab;
    [SerializeField] private Texture2D puzzleImage;
    [SerializeField] private GameObject winScreen;
    int rows = 4;
    int columns = 6;
    string puzzleName = "The Puzzle Game";
    private List<PuzzlePiece> pieces = new List<PuzzlePiece>();
    private int pieceWidth;
    private int pieceHeight;
    private float pieceWorldWidth;
    private float pieceWorldHeight;


    void Start()
    {
        BuildPuzzle("Puzzle Setup");
        Debug.Log($"Checked again: {GetTotalPieces()} pieces");
    }

    private int GetTotalPieces()
    {
        return rows * columns;
    }
    public bool IsPuzzleComplete()
    {
        foreach (PuzzlePiece p in pieces)
        {
            if(p.isPlaced == false)
            {
                return false;
            }
        }
        return true;
    }

    public void ShowWin()
    {
        winScreen.SetActive(true);
    }

    private void ChooseGrid(int targetPieces)
    {
        int scale = Mathf.RoundToInt(Mathf.Sqrt(targetPieces / 6f));

        if (scale < 1)
        {
            scale = 1;
        }

        int longSide = 3 * scale;
        int shortSide = 2 * scale;

        if (puzzleImage.height > puzzleImage.width)
        {
            rows = longSide;
            columns = shortSide;
        }
        else
        {
            rows = shortSide;
            columns = longSide;
        }

        Debug.Log($"Target {targetPieces} -> scale {scale} -> {rows} x {columns} = {rows * columns} pieces");
    }


    private void MeasurePieces()
    {
        pieceWidth = puzzleImage.width / columns;
        pieceHeight = puzzleImage.height / rows;
        float pixelsPerUnit = pieceWidth;
        pieceWorldWidth = pieceWidth / pixelsPerUnit;
        pieceWorldHeight = pieceHeight / pixelsPerUnit;
        Debug.Log($"Each piece is {pieceWorldWidth} x {pieceWorldHeight} world units");
        Debug.Log($"Each piece is {pieceWidth} x {pieceHeight} pixels");

    }
    private void CreatePiece(int row, int col)
    {
        float x = col * pieceWorldWidth;
        float y = row * pieceWorldHeight;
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
        CreateGhost(position, pieceSprite);
        PuzzlePiece piece = new PuzzlePiece(row, col);
        pieces.Add(piece);
        pieceObject.GetComponent<PieceInput>().piece = piece;
        pieceObject.GetComponent<PieceInput>().homePosition = position;
        pieceObject.GetComponent<PieceInput>().setup = this;
        pieceObject.transform.position = ScatterPosition();
    }

    private Vector3 ScatterPosition()
    {
        Camera cam = Camera.main;

        float halfWidth = cam.orthographicSize * cam.aspect - pieceWorldWidth / 2f;
        float halfHeight = cam.orthographicSize - pieceWorldHeight / 2f;

        float x = cam.transform.position.x + Random.Range(-halfWidth, halfWidth);
        float y = cam.transform.position.y + Random.Range(-halfHeight, halfHeight);

        return new Vector3(x, y, 0f);        
    }
    private void CreateGhost(Vector3 position, Sprite sprite)
    {
        GameObject ghost = new GameObject("Ghost");
        ghost.transform.position = position;
        SpriteRenderer ghostRenderer = ghost.AddComponent<SpriteRenderer>();
        ghostRenderer.sprite = sprite;
        ghostRenderer.color = new Color(1f, 1f, 1f, 0.25f);
        ghostRenderer.sortingOrder = -1;
    }

    private void CreateBorder()
    {
        float boardWidth = columns * pieceWorldWidth;
        float boardHeight = rows * pieceWorldHeight;
        float centerX = (columns - 1) * pieceWorldWidth / 2f;
        float centerY = (rows - 1) * pieceWorldHeight / 2f;

        float left = centerX - boardWidth / 2f;
        float right = centerX + boardWidth / 2f;
        float bottom = centerY - boardHeight / 2f;
        float top = centerY + boardHeight / 2f;

        Debug.Log($"Board is {boardWidth} x {boardHeight}, centered on ({centerX}, {centerY})");
        Debug.Log($"Edges: left {left}, right {right}, bottom {bottom}, top {top}");

        float thickness = pieceWorldWidth * 0.15f;
        Sprite barSprite = MakeSolidSprite();

        CreateBorderBar(
            "Border Bottom",
            new Vector3(centerX, bottom - thickness / 2f, 0f),
            boardWidth + thickness * 2f,
            thickness,
            barSprite
        );
        CreateBorderBar(
            "Border Top",
            new Vector3(centerX, top + thickness / 2f, 0f),
            boardWidth + thickness * 2f,
            thickness,
            barSprite
        );

        CreateBorderBar(
            "Border Left",
            new Vector3(left - thickness / 2f, centerY, 0f),
            thickness,
            boardHeight,
            barSprite
        );

        CreateBorderBar(
            "Border Right",
            new Vector3(right + thickness / 2f, centerY, 0f),
            thickness,
            boardHeight,
            barSprite
        );
    }

    private void PositionCamera()
    {
        float boardWidth = columns * pieceWorldWidth;
        float boardHeight = rows * pieceWorldHeight;
        float centerX = (columns - 1) * pieceWorldWidth / 2f;
        float centerY = (rows - 1) * pieceWorldHeight / 2f;

        Camera cam = Camera.main;
        cam.transform.position = new Vector3(centerX, centerY, -10f);

        float padding = 1.3f;
        float halfHeightNeeded = boardHeight / 2f * padding;
        float halfWidthNeeded = boardWidth / 2f * padding / cam.aspect;

        cam.orthographicSize = Mathf.Max(halfHeightNeeded, halfWidthNeeded);

        Debug.Log($"Camera moved to ({centerX}, {centerY}), size {cam.orthographicSize}");

    }

    private void BuildPuzzle(string header)
    {

        ChooseGrid(GameSettings.targetPieces);
        MeasurePieces();
        PositionCamera();
        Debug.Log(header);
        Debug.Log($"Puzzle:  {puzzleName} | {rows} x {columns}");
        Debug.Log($"That's {rows * columns} pieces total.");



        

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
                CreatePiece(row, col);
            }
        }
        Debug.Log($"Pieces in the list: {pieces.Count}");
        CreateBorder();
    }
    private Sprite MakeSolidSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }

    private void CreateBorderBar(string barName, Vector3 center, float width, float height, Sprite sprite)
    {
        GameObject bar = new GameObject(barName);
        bar.transform.position = center;
        bar.transform.localScale = new Vector3(width, height, 1f);
        SpriteRenderer barRenderer = bar.AddComponent<SpriteRenderer>();
        barRenderer.sprite = sprite;
        barRenderer.color = new Color(0.35f, 0.22f, 0.12f);
        barRenderer.sortingOrder = -2;
    }
}
