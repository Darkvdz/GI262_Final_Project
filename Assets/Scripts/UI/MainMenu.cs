using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void PlayButton()
    {
        GameManager.Instance.LoadGameplayScene();
    }
    public void Setting() {}
}
