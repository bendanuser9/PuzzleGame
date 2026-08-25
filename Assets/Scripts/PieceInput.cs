using UnityEngine;

public class PieceInput : MonoBehaviour
{
    
    public PuzzlePiece piece;
    public Vector3 homePosition;
    private Vector3 grabOffset;
    private static int topSortingOrder = 0;
    void OnMouseDown()
    {

        topSortingOrder++;
        GetComponent<SpriteRenderer>().sortingOrder = topSortingOrder;
        grabOffset = transform.position - MouseWorldPosition();
        Debug.Log($"Clicked row{piece.row}, col {piece.col}");

    }
    void OnMouseDrag()
    {
        transform.position = MouseWorldPosition() + grabOffset;
    }
    
    private Vector3 MouseWorldPosition()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return new Vector3(mouseWorld.x, mouseWorld.y, transform.position.z);
    }

} 
