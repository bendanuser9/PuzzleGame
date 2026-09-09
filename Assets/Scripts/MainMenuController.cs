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

    // Called by the Singleplayer button's OnClick event.
    // It must be public, or Unity's Inspector cannot see it.
    public void OnSingleplayerClicked()
    {
        Debug.Log("Singleplayer clicked. Loading scene: " + singleplayerSceneName);
        SceneManager.LoadScene(singleplayerSceneName);
    }

    public void OnDifficultyClicked(int targetPieces)
    {
        GameSettings.targetPieces = targetPieces;
        Debug.Log("Difficulty chosen: "  + targetPieces + " pieces: loading screen: " + singleplayerSceneName);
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
