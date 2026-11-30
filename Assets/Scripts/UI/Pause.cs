using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject SettingsUI;
    private void OnEnable()
    {
        SettingsUI.SetActive(false);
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
        if (SettingsUI.activeSelf)
        {
            SettingsUI.SetActive(false);
        }
        else
        {
            SettingsUI.SetActive(true);
        }
    }

    public void MainMenu()
    {
        GameManager.Instance.LoadMainMenuScene();
    }
}
