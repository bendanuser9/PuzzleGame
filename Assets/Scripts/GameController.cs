using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    
    public void OnBackToMenuClicked()
    {
        Debug.Log("Back to menu clicked. Loading Scene: " + mainMenuSceneName);
        SceneManager.LoadScene(mainMenuSceneName);
    }
}