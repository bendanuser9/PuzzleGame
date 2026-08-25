using UnityEngine;

public class PieceInput : MonoBehaviour
{
    
    public PuzzlePiece piece;
    public Vector3 homePosition;
    public PuzzleSetup setup;
    [SerializeField] private float snapDistance = 0.5f;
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

    void OnMouseUp()
    {
        float distance = Vector3.Distance(transform.position, homePosition);
        if(distance < snapDistance)
        {
            transform.position = homePosition;
            piece.isPlaced = true;
            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<SpriteRenderer>().sortingOrder = 0;
            Debug.Log($"Snapped row {piece.row}, col {piece.col}");

            if (setup.IsPuzzleComplete())
            {
                Debug.Log("Puzzle Complete");
                setup.ShowWin();
            }
        }
    }
    
    private Vector3 MouseWorldPosition()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return new Vector3(mouseWorld.x, mouseWorld.y, transform.position.z);
    }

} 
