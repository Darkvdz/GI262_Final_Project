using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
        if (loadingScene == null)
        {
            Debug.LogError("Please Add LoadingScene To GameManager.");
        }
    }

    #region LoadScene

    [SerializeField] private GameObject loadingScene;
    private Coroutine loadingCoroutine;

    // LoadScene Command
    public void LoadScene(int index)
    {
        if (loadingCoroutine == null)
        {
            loadingCoroutine = StartCoroutine(LoadingSceneAsync(index));
        }
    }

    public void LoadMainMenuScene()
    {
        LoadScene(0);
    }

    public void LoadGameplayScene()
    {
        LoadScene(1);
    }

    // LoadScene Process

    private IEnumerator LoadingSceneAsync(int index)
    {
        loadingScene.SetActive(true);
        yield return null;
    }

    #endregion
}
