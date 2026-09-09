using UnityEngine;
using UnityEngine.SceneManagement;

// This class controls the main menu.
// Because it inherits from MonoBehaviour, Unity can attach it to a GameObject
// in the scene and run it while the game is playing.
public class MainMenuController : MonoBehaviour
{
    // [SerializeField] lets Unity show this in the Inspector so you can change it
    // without editing code -- while keeping it private, so no other script can touch it.
    [SerializeField] private string singleplayerSceneName = "Game";

    // Called by the Easy, Medium and Hard buttons -- all three share this one method.
    // It must be public, or Unity's Inspector cannot see it.
    //
    // The piece count arrives as a parameter because Unity's OnClick can pass a
    // number typed into the Inspector: Easy 24, Medium 96, Hard 216. That is why
    // there is one method here and not three near-identical ones.
    public void OnDifficultyClicked(int targetPieces)
    {
        // Left side is the shared shelf every scene can reach.
        // Right side is the number this particular button just handed us.
        GameSettings.targetPieces = targetPieces;
        Debug.Log("Difficulty chosen: " + targetPieces + " pieces. Loading scene: " + singleplayerSceneName);
        SceneManager.LoadScene(singleplayerSceneName);
    }

    // Multiplayer is deliberately not built yet -- see IDEAS.md #1.
    public void OnMultiplayerClicked()
    {
        Debug.Log("Multiplayer clicked. Not built yet.");
    }

    // The shop comes after the core game works -- see IDEAS.md #2.
    public void OnShopClicked()
    {
        Debug.Log("Shop clicked. Not built yet.");
    }
}
