using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    public Transform lastCheckPoint;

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

    private void Start()
    {
        AudioManager.Instance.PlayAudio("NightAm");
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
        Time.timeScale = 0f;
        loadingScene.SetActive(true);

        LoadingScreen loadingScene_ = loadingScene.GetComponent<LoadingScreen>();

        while (!loadingScene_.CanSent)
        {
            yield return null;
        }

        AsyncOperation async = SceneManager.LoadSceneAsync(index);
        while (!async.isDone)
        {
            // Debug.Log(async.progress);
            yield return null;
        }

        yield return StartCoroutine(loadingScene_.FadeOutCoroutine());

        while (loadingScene.activeSelf == true)
        {
            yield return null;
        }
        Time.timeScale = 1f;
        loadingCoroutine = null;
    }

    #endregion

    #region CheckPoint

    public void SaveCheckPoint(Transform checkPoint_)
    {
        lastCheckPoint = checkPoint_;

#if UNITY_EDITOR
        Debug.Log($"Save! (Last Check Point: {checkPoint_})");
#endif
    }

    #endregion

    #region Item Manager

    public StorageObject currentStorage;



    #endregion

    public void Quit()
    {
        Application.Quit();
    }

}
