using UnityEngine;

public class SceneButton : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Debug.Log($"Button clicked: load {sceneName}");

        if (LevelManager.Instance == null)
        {
            Debug.LogError(
                "LevelManager was not found. Start Play from Splash-Persistent."
            );
            return;
        }

        LevelManager.Instance.LoadSceneByName(sceneName);
    }

    public void BackToMenu()
    {
        Debug.Log("Back button clicked");

        if (LevelManager.Instance == null)
        {
            Debug.LogError(
                "LevelManager was not found. Start Play from Splash-Persistent."
            );
            return;
        }

        LevelManager.Instance.BackToMenu();
    }
}