using UnityEngine;

public class PieceInput : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log($"Clicked {gameObject.name}");
    }
}
