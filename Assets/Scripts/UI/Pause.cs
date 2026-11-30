using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject SettingsUI;

    private void OnEnable()
    {
        if (SettingsUI != null) SettingsUI.SetActive(false);
    }

    public void Resume()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.OnPause();
        }
    }

    public void Settings()
    {
        if (SettingsUI != null)
        {
            SettingsUI.SetActive(!SettingsUI.activeSelf);
        }
    }

    public void MainMenu()
    {
        gameObject.SetActive(false);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.BackToMainMenu();
        }
    }
}