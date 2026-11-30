using UnityEngine;

public class Pause : MonoBehaviour
{
    private void OnEnable()
    {
        Time.timeScale = 0;
    }

    private void OnDisable()
    {
        Time.timeScale = 1;
    }

    public void Resume()
    {
        gameObject.SetActive(false);
    }

    public void Settings()
    {
        throw new System.NotImplementedException();
    }

    public void MainMenu()
    {
        GameManager.Instance.LoadMainMenuScene();
    }
}
