using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayButton()
    {
        GameManager.Instance.LoadGameplayScene();
    }
    public void Setting() {}

    public void Quit()
    {
        GameManager.Instance.Quit();
    }
}
