using UnityEngine;

public class EngingUI : MonoBehaviour
{
    public void ReturnToMainMenu()
    {
        GameManager.Instance.LoadMainMenuScene();
    }
}
