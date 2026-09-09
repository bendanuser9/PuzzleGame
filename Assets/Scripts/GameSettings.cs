using UnityEngine;

// A shelf for settings that need to survive a scene change.
// Deliberately NOT a MonoBehaviour: it is never attached to a GameObject
// and never appears in a scene. It is just a place to put a number.
public static class GameSettings
{
    // static means "one copy, shared by the whole game, not one per object".
    // That is exactly why it survives SceneManager.LoadScene.
    public static int targetPieces = 24;
}
