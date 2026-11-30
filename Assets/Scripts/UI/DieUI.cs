using UnityEngine;

public class DieUI : MonoBehaviour
{
    public void ReturnToMainmenu()
    {
        GameManager.Instance.LoadMainMenuScene();
        gameObject.SetActive(false);
    }

    public void Retry()
    {
        Player.Instance.Respawn();
    }
}
