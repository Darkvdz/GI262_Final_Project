using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject SettingsUI;
    public void PlayButton()
    {
        GameManager.Instance.LoadGameplayScene();
    }
    public void Setting()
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

    public void Quit()
    {
        GameManager.Instance.Quit();
    }
}
