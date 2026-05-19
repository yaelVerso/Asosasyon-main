using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Play button - loads your game scene
    public void PlayGame()
    {
        GameData.SavedHealth = -1; // Reset to default
        GameData.SavedDoggos = 0;
        Time.timeScale = 1f; // Make sure game isn't paused
        SceneManager.LoadScene("SampleScene"); // Change to your gameplay scene name
    }

    // Options button - opens settings (you can add this later)
    public void OpenOptions()
    {
        // For now, just show a message or ignore
        Debug.Log("Options coming soon!");
        // Later: optionsPanel.SetActive(true);
    }

    // Quit button - exits the game
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}