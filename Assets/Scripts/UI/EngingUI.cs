using UnityEngine;

public class EngingUI : MonoBehaviour
{
    private void OnEnable()
    {
        Time.timeScale = 0f;
        GameManager.Instance.LoadMainMenuScene();
    }
}
