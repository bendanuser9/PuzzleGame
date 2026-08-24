using UnityEngine;

public class PieceInput : MonoBehaviour
{
    
    public PuzzlePiece piece;
    void OnMouseDown()
    {

        Debug.Log($"Clicked row{piece.row}, col {piece.col}");
    }
}
