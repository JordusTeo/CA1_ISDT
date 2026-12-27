using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; //load between scenes

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Scenes")]
    [SerializeField] private string menuSceneName = "Menu";

    private string currentAdditiveSceneName;

    private void Awake()
    {
        // Singleton: survives scene changes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // loads menu scene on start. Loads menu scene by its scene name
    private void Start()
    {
        LoadMenu();
    }

    public void LoadMenu()
    {
        StartCoroutine(LoadSceneAdditively(menuSceneName));
    }

    // To load the different scenes in the Menu UI
    public void LoadSceneByName(string sceneName)
    {
        StartCoroutine(UnloadCurrentThenLoad(sceneName));
    }

    // For each scene's Back button. Unload the active scene and load back the menu scene
    public void BackToMenu()
    {
        StartCoroutine(UnloadCurrentThenLoad(menuSceneName));
    }

    private IEnumerator LoadSceneAdditively(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Additive
        );

        // Wait until the additive scene has finished loading.
        while (!operation.isDone)
            yield return null;

        Scene loadedScene = SceneManager.GetSceneByName(sceneName);

        if (loadedScene.IsValid())
        {
            // unload the active scene then make the newly loaded scene active.
            SceneManager.SetActiveScene(loadedScene);
            currentAdditiveSceneName = sceneName;
        }
    }

    private IEnumerator UnloadCurrentThenLoad(string nextSceneName)
    {
        // Unload the current additive scene, but never the Persistent scene.
        if (!string.IsNullOrEmpty(currentAdditiveSceneName) &&
            currentAdditiveSceneName != nextSceneName)
        {
            AsyncOperation unloadOperation =
                SceneManager.UnloadSceneAsync(currentAdditiveSceneName);

            while (!unloadOperation.isDone)
                yield return null;
        }

        yield return LoadSceneAdditively(nextSceneName);
    }
}

